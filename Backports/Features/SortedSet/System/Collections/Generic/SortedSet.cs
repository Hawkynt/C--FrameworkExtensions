#region (c)2010-2042 Hawkynt

// This file is part of Hawkynt's .NET Framework extensions.
//
// Hawkynt's .NET Framework extensions are free software:
// you can redistribute and/or modify it under the terms
// given in the LICENSE file.
//
// Hawkynt's .NET Framework extensions is distributed in the hope that
// it will be useful, but WITHOUT ANY WARRANTY without even the implied
// warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See the LICENSE file for more details.
//
// You should have received a copy of the License along with Hawkynt's
// .NET Framework extensions. If not, see
// <https://github.com/Hawkynt/C--FrameworkExtensions/blob/master/LICENSE>.

#endregion

// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Port of System.Collections of .NET 10. .NET Framework 4.0 brought the class together with ISet<T>; it does not implement
// IReadOnlyCollection<T> or IReadOnlySet<T> there, and TryGetValue came later.
#if !SUPPORTS_ISET

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Guard;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Collections.Generic;

/// <summary>
/// Represents a collection of objects that is maintained in sorted order.
/// </summary>
/// <typeparam name="T">The type of elements in the set.</typeparam>
/// <example>
/// <code>
/// var numbers = new SortedSet&lt;int&gt; { 5, 1, 3 }; // 1, 3, 5
/// var view = numbers.GetViewBetween(2, 9);       // 3, 5
/// numbers.Add(4);                                // the view now has 3, 4, 5
/// </code>
/// </example>
[Serializable]
[DebuggerDisplay("Count = {Count}")]
public class SortedSet<T> : ISet<T>, ICollection, ISerializable, IDeserializationCallback {

  #region nested types

  /// <summary>
  /// A node of the red-black tree: the root is black, a red node has only black children, and each way from a node down to a leaf
  /// passes the same number of black nodes. A black node with its red children stands for a 2-, 3- or 4-node of a 2-3-4 tree.
  /// </summary>
  internal sealed class Node(T item, bool isRed) {
    public readonly T item = item;
    public bool isRed = isRed;
    public Node? left;
    public Node? right;

    public static bool IsRed(Node? node) => node is { isRed: true };

    public bool Is2Node => !this.isRed && !IsRed(this.left) && !IsRed(this.right);

    public bool Is4Node => IsRed(this.left) && IsRed(this.right);

    public Node DeepClone() => new(this.item, this.isRed) { left = this.left?.DeepClone(), right = this.right?.DeepClone() };

    public int CountNodes() {
      var result = 0;
      for (var node = this; node != null; node = node.right)
        result += 1 + (node.left?.CountNodes() ?? 0);

      return result;
    }

    public void Split4Node() {
      this.isRed = true;
      this.left!.isRed = false;
      this.right!.isRed = false;
    }

    /// <summary>Combines this red node and its two 2-nodes into a 4-node.</summary>
    public void Merge2Nodes() {
      this.isRed = false;
      this.left!.isRed = true;
      this.right!.isRed = true;
    }

    public void ReplaceChild(Node child, Node? newChild) {
      if (this.left == child)
        this.left = newChild;
      else
        this.right = newChild;
    }

    /// <summary>Rotates a red node from the sibling of a 2-node over to it, as a removal needs it.</summary>
    /// <returns>The node that takes the place of this one.</returns>
    public Node RotateForRemoval(Node current, Node sibling) {
      var isLeftChild = this.left == current;
      if (IsRed(sibling.left)) {
        if (isLeftChild)
          return this.RotateRightLeft();

        sibling.left!.isRed = false;
        return this.RotateRight();
      }

      if (!isLeftChild)
        return this.RotateLeftRight();

      sibling.right!.isRed = false;
      return this.RotateLeft();
    }

    public Node RotateLeft() {
      var child = this.right!;
      this.right = child.left;
      child.left = this;
      return child;
    }

    public Node RotateRight() {
      var child = this.left!;
      this.left = child.right;
      child.right = this;
      return child;
    }

    public Node RotateLeftRight() {
      var child = this.left!;
      var grandChild = child.right!;
      this.left = grandChild.right;
      grandChild.right = this;
      child.right = grandChild.left;
      grandChild.left = child;
      return grandChild;
    }

    public Node RotateRightLeft() {
      var child = this.right!;
      var grandChild = child.left!;
      this.right = grandChild.left;
      grandChild.left = this;
      child.left = grandChild.right;
      grandChild.right = child;
      return grandChild;
    }
  }

  /// <summary>Enumerates the elements of a <see cref="SortedSet{T}"/> in sort order.</summary>
  public struct Enumerator : IEnumerator<T> {
    private readonly SortedSet<T> _tree;
    private readonly int _version;
    private readonly bool _isReverse;

    /// <summary>The nodes whose element and far side are still to come, the next one on top.</summary>
    private readonly Stack<Node> _stack;
    private Node? _current;

    internal Enumerator(SortedSet<T> tree, bool isReverse = false) {
      this._tree = tree;
      tree.Refresh();
      this._version = tree._version;
      this._isReverse = isReverse;
      this._stack = new(2 * BitOperations.Log2((uint)tree.TotalCount + 1));
      this._current = null;
      this._PushWithNearSide(tree._root);
    }

    /// <summary>Gets the element at the current position of the enumerator.</summary>
    public T Current => this._current == null ? default! : this._current.item;

    object? IEnumerator.Current {
      get {
        if (this._current == null)
          AlwaysThrow.InvalidOperationException("Enumeration has either not started or has already finished.");

        return this._current!.item;
      }
    }

    /// <summary>Advances the enumerator to the next element of the set.</summary>
    /// <returns><see langword="true"/> if there is a next element; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidOperationException">The set was modified since the enumerator was created.</exception>
    public bool MoveNext() {
      this._tree.Refresh();
      this._CheckVersion();

      if (this._stack.Count == 0) {
        this._current = null;
        return false;
      }

      var current = this._stack.Pop();
      this._current = current;
      this._PushWithNearSide(this._isReverse ? current.left : current.right);
      return true;
    }

    void IEnumerator.Reset() {
      this._CheckVersion();
      this._stack.Clear();
      this._current = null;
      this._PushWithNearSide(this._tree._root);
    }

    /// <summary>Releases all resources used by the enumerator.</summary>
    public void Dispose() { }

    private void _CheckVersion() {
      if (this._version != this._tree._version)
        AlwaysThrow.InvalidOperationException("Collection was modified; enumeration operation may not execute.");
    }

    /// <summary>Pushes the way down to the first element of a subtree, without the nodes outside of a view.</summary>
    private void _PushWithNearSide(Node? node) {
      while (node != null) {
        var near = this._isReverse ? node.right : node.left;
        var far = this._isReverse ? node.left : node.right;
        if (this._tree.IsWithinRange(node.item)) {
          this._stack.Push(node);
          node = near;
        } else

          // Only one side of a node outside of a view can have elements of it
          node = this._tree.IsBeyond(node.item, this._isReverse) ? near : far;
      }
    }
  }

  /// <summary>The live view <see cref="GetViewBetween"/> returns; it shares the nodes of the set it was made from.</summary>
  [Serializable]
  private sealed class View : SortedSet<T> {
    private readonly SortedSet<T> _underlying;
    private readonly T? _min;
    private readonly T? _max;

    /// <summary>The version of the underlying set for which the count is right.</summary>
    private int _countVersion = -1;

    public View(SortedSet<T> underlying, T? min, T? max) : base(underlying.Comparer) {
      this._underlying = underlying;
      this._min = min;
      this._max = max;
      this._version = -1;
      this.Refresh();
    }

    internal override int TotalCount => this._underlying.Count;

    internal override void Refresh(bool isCountNeeded = false) {
      var version = this._underlying._version;
      if (this._version != version) {
        this._root = this._FindRoot();
        this._version = version;
      }

      if (!isCountNeeded || this._countVersion == version)
        return;

      this._count = this._root == null ? 0 : 1 + this._CountLeft(this._root.left) + this._CountRight(this._root.right);
      this._countVersion = version;
    }

    internal override bool IsWithinRange(T item) => this._comparer.Compare(this._min!, item) <= 0 && this._comparer.Compare(this._max!, item) >= 0;

    internal override bool IsBeyond(T item, bool isReverse) => isReverse
      ? this._comparer.Compare(this._min!, item) > 0
      : this._comparer.Compare(this._max!, item) < 0
      ;

    internal override T? GetMin() {
      this.Refresh();
      T? result = default;
      var current = this._root;
      while (current != null) {
        var order = this._comparer.Compare(this._min!, current.item);
        if (order > 0) {
          current = current.right;
          continue;
        }

        result = current.item;
        if (order == 0)
          break;

        current = current.left;
      }

      return result;
    }

    internal override T? GetMax() {
      this.Refresh();
      T? result = default;
      var current = this._root;
      while (current != null) {
        var order = this._comparer.Compare(this._max!, current.item);
        if (order < 0) {
          current = current.left;
          continue;
        }

        result = current.item;
        if (order == 0)
          break;

        current = current.right;
      }

      return result;
    }

    internal override Node? FindNode(T item) {
      if (!this.IsWithinRange(item))
        return null;

      this.Refresh();
      return base.FindNode(item);
    }

    internal override bool AddIfNotPresent(T item) {
      if (!this.IsWithinRange(item))
        AlwaysThrow.ArgumentOutOfRangeException(nameof(item));

      var result = this._underlying.AddIfNotPresent(item);
      this.Refresh();
      return result;
    }

    internal override bool RemoveIfPresent(T item) {
      if (!this.IsWithinRange(item))
        return false;

      var result = this._underlying.RemoveIfPresent(item);
      this.Refresh();
      return result;
    }

    public override void Clear() {
      var items = this._FindAllByLevel(static _ => true);
      for (var i = items.Count - 1; i >= 0; --i)
        this._underlying.RemoveIfPresent(items[i]);

      this.Refresh();
    }

    public override SortedSet<T> GetViewBetween(T? lowerValue, T? upperValue) {
      if (this._comparer.Compare(this._min!, lowerValue!) > 0)
        AlwaysThrow.ArgumentOutOfRangeException(nameof(lowerValue));
      if (this._comparer.Compare(this._max!, upperValue!) < 0)
        AlwaysThrow.ArgumentOutOfRangeException(nameof(upperValue));

      return this._underlying.GetViewBetween(lowerValue, upperValue);
    }

    protected override void GetObjectData(SerializationInfo info, StreamingContext context) => throw new PlatformNotSupportedException();

    protected override void OnDeserialization(object? sender) => throw new PlatformNotSupportedException();

    /// <summary>Finds the topmost node within the range: all others within it are below.</summary>
    private Node? _FindRoot() {
      var current = this._underlying._root;
      while (current != null)
        if (this._comparer.Compare(this._min!, current.item) > 0)
          current = current.right;
        else if (this._comparer.Compare(this._max!, current.item) < 0)
          current = current.left;
        else
          break;

      return current;
    }

    /// <summary>Counts the nodes of the range in a subtree that lies below the upper bound; only the edge has to be compared.</summary>
    private int _CountLeft(Node? node) {
      var result = 0;
      while (node != null)
        if (this._comparer.Compare(this._min!, node.item) > 0)
          node = node.right;
        else {
          result += 1 + (node.right?.CountNodes() ?? 0);
          node = node.left;
        }

      return result;
    }

    /// <summary>Counts the nodes of the range in a subtree that lies above the lower bound; only the edge has to be compared.</summary>
    private int _CountRight(Node? node) {
      var result = 0;
      while (node != null)
        if (this._comparer.Compare(this._max!, node.item) < 0)
          node = node.left;
        else {
          result += 1 + (node.left?.CountNodes() ?? 0);
          node = node.right;
        }

      return result;
    }
  }

  /// <summary>Compares whole sets by their elements.</summary>
  private sealed class SetComparer(IEqualityComparer<T>? memberEqualityComparer) : IEqualityComparer<SortedSet<T>> {
    private readonly IComparer<T> _comparer = Comparer<T>.Default;
    private readonly IEqualityComparer<T> _memberEqualityComparer = memberEqualityComparer ?? EqualityComparer<T>.Default;

    public bool Equals(SortedSet<T>? x, SortedSet<T>? y) {
      if (x == null || y == null)
        return ReferenceEquals(x, y);

      if (x._HasEqualComparer(y))
        return x.Count == y.Count && x.SetEquals(y);

      // Like .NET: with different comparers each element of x is searched in y with the default comparer
      foreach (var wanted in x) {
        var isFound = false;
        foreach (var item in y) {
          if (this._comparer.Compare(wanted, item) != 0)
            continue;

          isFound = true;
          break;
        }

        if (!isFound)
          return false;
      }

      return true;
    }

    public int GetHashCode(SortedSet<T>? obj) {
      var result = 0;
      if (obj == null)
        return result;

      foreach (var item in obj)
        if (item != null)
          result ^= this._memberEqualityComparer.GetHashCode(item) & int.MaxValue;

      return result;
    }

    public override bool Equals(object? obj) => obj is SetComparer other && this._comparer == other._comparer;

    public override int GetHashCode() => this._comparer.GetHashCode();
  }

  #endregion

  // names of the binary serialization, the same in every framework
  private const string _COMPARER_NAME = "Comparer";
  private const string _COUNT_NAME = "Count";
  private const string _ITEMS_NAME = "Items";
  private const string _VERSION_NAME = "Version";

  private Node? _root;
  private int _count;
  private int _version;

  /// <summary>Only <see langword="null"/> between the constructor of a deserialization and <see cref="OnDeserialization"/>.</summary>
  private IComparer<T> _comparer = null!;
  private SerializationInfo? _serializationInfo;

  #region Constructors

  /// <summary>Initializes a new, empty set that uses the default comparer of the element type.</summary>
  public SortedSet() : this((IComparer<T>?)null) { }

  /// <summary>Initializes a new, empty set.</summary>
  /// <param name="comparer">Orders the elements; <see langword="null"/> for the default comparer of the element type.</param>
  public SortedSet(IComparer<T>? comparer) => this._comparer = comparer ?? Comparer<T>.Default;

  /// <summary>Initializes a new set with the elements of a collection.</summary>
  /// <param name="collection">The collection whose elements are copied.</param>
  public SortedSet(IEnumerable<T> collection) : this(collection, null) { }

  /// <summary>Initializes a new set with the elements of a collection.</summary>
  /// <param name="collection">The collection whose elements are copied.</param>
  /// <param name="comparer">Orders the elements; <see langword="null"/> for the default comparer of the element type.</param>
  /// <exception cref="ArgumentNullException"><paramref name="collection"/> is <see langword="null"/>.</exception>
  public SortedSet(IEnumerable<T> collection, IComparer<T>? comparer) : this(comparer) {
    if (collection == null)
      AlwaysThrow.ArgumentNullException(nameof(collection));

    if (collection is SortedSet<T> sortedSet and not View && this._HasEqualComparer(sortedSet)) {
      if (sortedSet._count > 0) {
        this._root = sortedSet._root!.DeepClone();
        this._count = sortedSet._count;
      }

      return;
    }

    var elements = collection.ToArray();
    if (elements.Length == 0)
      return;

    Array.Sort(elements, 0, elements.Length, this._comparer);

    var count = 1;
    for (var i = 1; i < elements.Length; ++i)
      if (this._comparer.Compare(elements[i], elements[i - 1]) != 0)
        elements[count++] = elements[i];

    this._root = _BuildTree(elements, 0, count - 1, null);
    this._count = count;
  }

  /// <summary>Initializes a new set from a serialization.</summary>
  /// <param name="info">The serialized data.</param>
  /// <param name="context">The source of the data.</param>
  protected SortedSet(SerializationInfo info, StreamingContext context) => this._serializationInfo = info;

  #endregion

  /// <summary>Gets the <see cref="IComparer{T}"/> that orders the elements of the set.</summary>
  public IComparer<T> Comparer => this._comparer;

  /// <summary>Gets the number of elements in the set.</summary>
  public int Count {
    get {
      this.Refresh(true);
      return this._count;
    }
  }

  /// <summary>Gets the smallest element, or the default value of <typeparamref name="T"/> if the set is empty.</summary>
  public T? Min => this.GetMin();

  /// <summary>Gets the largest element, or the default value of <typeparamref name="T"/> if the set is empty.</summary>
  public T? Max => this.GetMax();

  bool ICollection<T>.IsReadOnly => false;

  bool ICollection.IsSynchronized => false;

  object ICollection.SyncRoot => this;

  /// <summary>Returns a comparer that takes two sets for equal when they have the same elements.</summary>
  /// <returns>The comparer.</returns>
  public static IEqualityComparer<SortedSet<T>> CreateSetComparer() => CreateSetComparer(null);

  /// <summary>Returns a comparer that takes two sets for equal when they have the same elements.</summary>
  /// <param name="memberEqualityComparer">Gives the hash codes of the elements; <see langword="null"/> for the default comparer.</param>
  /// <returns>The comparer.</returns>
  public static IEqualityComparer<SortedSet<T>> CreateSetComparer(IEqualityComparer<T>? memberEqualityComparer) => new SetComparer(memberEqualityComparer);

  #region what a view does differently

  /// <summary>The number of elements of the whole tree.</summary>
  internal virtual int TotalCount => this._count;

  /// <summary>Takes over what was changed in the underlying set.</summary>
  internal virtual void Refresh(bool isCountNeeded = false) { }

  internal virtual bool IsWithinRange(T item) => true;

  /// <summary>Whether an element lies behind the end an enumeration runs to.</summary>
  internal virtual bool IsBeyond(T item, bool isReverse) => false;

  internal virtual T? GetMin() {
    var current = this._root;
    if (current == null)
      return default;

    while (current.left != null)
      current = current.left;

    return current.item;
  }

  internal virtual T? GetMax() {
    var current = this._root;
    if (current == null)
      return default;

    while (current.right != null)
      current = current.right;

    return current.item;
  }

  internal virtual Node? FindNode(T item) {
    var current = this._root;
    while (current != null) {
      var order = this._comparer.Compare(item, current.item);
      if (order == 0)
        break;

      current = order < 0 ? current.left : current.right;
    }

    return current;
  }

  internal virtual bool AddIfNotPresent(T item) {
    ++this._version;
    if (this._root == null) {
      this._root = new(item, false);
      this._count = 1;
      return true;
    }

    // 4-nodes are split on the way down, so there is always room for the new node at the bottom. This changes the tree even when the
    // element turns out to be present, hence the new version in any case.
    var current = this._root;
    Node? parent = null;
    Node? grandParent = null;
    Node? greatGrandParent = null;
    var order = 0;
    while (current != null) {
      order = this._comparer.Compare(item, current.item);
      if (order == 0) {
        this._root.isRed = false;
        return false;
      }

      if (current.Is4Node) {
        current.Split4Node();
        if (Node.IsRed(parent))
          this._BalanceInsertion(current, ref parent!, grandParent!, greatGrandParent);
      }

      greatGrandParent = grandParent;
      grandParent = parent;
      parent = current;
      current = order < 0 ? current.left : current.right;
    }

    Node node = new(item, true);
    if (order > 0)
      parent!.right = node;
    else
      parent!.left = node;

    if (parent.isRed)
      this._BalanceInsertion(node, ref parent, grandParent!, greatGrandParent);

    this._root.isRed = false;
    ++this._count;
    return true;
  }

  internal virtual bool RemoveIfPresent(T item) {
    if (this._root == null)
      return false;

    // Each 2-node on the way down is made larger, so the node to be unlinked at the bottom is never one. This changes the tree even
    // when the element turns out to be missing, hence the new version in any case.
    ++this._version;

    var current = this._root;
    Node? parent = null;
    Node? grandParent = null;
    Node? match = null;
    Node? parentOfMatch = null;
    while (current != null) {
      if (current.Is2Node) {
        if (parent == null)
          current.isRed = true;
        else {
          var sibling = parent.left == current ? parent.right! : parent.left!;
          if (sibling.isRed) {

            // The parent is a 3-node: turn its red link to the other side
            if (parent.right == sibling)
              parent.RotateLeft();
            else
              parent.RotateRight();

            parent.isRed = true;
            sibling.isRed = false;
            this._ReplaceChildOrRoot(grandParent, parent, sibling);
            grandParent = sibling;
            if (parent == match)
              parentOfMatch = sibling;

            sibling = parent.left == current ? parent.right! : parent.left!;
          }

          if (sibling.Is2Node)
            parent.Merge2Nodes();
          else {
            var newGrandParent = parent.RotateForRemoval(current, sibling);
            newGrandParent.isRed = parent.isRed;
            parent.isRed = false;
            current.isRed = true;
            this._ReplaceChildOrRoot(grandParent, parent, newGrandParent);
            if (parent == match)
              parentOfMatch = newGrandParent;
          }
        }
      }

      // After the match the way leads to its successor: the smallest node on its right
      var order = match != null ? -1 : this._comparer.Compare(item, current.item);
      if (order == 0) {
        match = current;
        parentOfMatch = parent;
      }

      grandParent = parent;
      parent = current;
      current = order < 0 ? current.left : current.right;
    }

    if (match != null) {
      this._ReplaceNode(match, parentOfMatch, parent!, grandParent!);
      --this._count;
    }

    if (this._root != null)
      this._root.isRed = false;

    return match != null;
  }

  #endregion

  #region elements

  /// <summary>Adds an element to the set.</summary>
  /// <param name="item">The element to add.</param>
  /// <returns><see langword="true"/> if the element was added; <see langword="false"/> if it was already present.</returns>
  /// <exception cref="ArgumentOutOfRangeException">The set is a view and <paramref name="item"/> lies outside of its range.</exception>
  public bool Add(T item) => this.AddIfNotPresent(item);

  void ICollection<T>.Add(T item) => this.AddIfNotPresent(item);

  /// <summary>Removes an element.</summary>
  /// <param name="item">The element to remove.</param>
  /// <returns><see langword="true"/> if the element was found and removed; otherwise, <see langword="false"/>.</returns>
  public bool Remove(T item) => this.RemoveIfPresent(item);

  /// <summary>Removes all elements.</summary>
  public virtual void Clear() {
    this._root = null;
    this._count = 0;
    ++this._version;
  }

  /// <summary>Determines whether the set contains an element.</summary>
  /// <param name="item">The element to search.</param>
  /// <returns><see langword="true"/> if the set contains the element; otherwise, <see langword="false"/>.</returns>
  public virtual bool Contains(T item) => this.FindNode(item) != null;

  /// <summary>Removes all elements that match a condition.</summary>
  /// <param name="match">The condition.</param>
  /// <returns>The number of removed elements.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="match"/> is <see langword="null"/>.</exception>
  public int RemoveWhere(Predicate<T> match) {
    if (match == null)
      AlwaysThrow.ArgumentNullException(nameof(match));

    var matches = this._FindAllByLevel(match);
    var result = 0;
    for (var i = matches.Count - 1; i >= 0; --i)
      if (this.RemoveIfPresent(matches[i]))
        ++result;

    return result;
  }

  /// <summary>Returns a live view of the elements between two bounds: a change of the set shows in the view and the other way round.</summary>
  /// <param name="lowerValue">The smallest value in the view.</param>
  /// <param name="upperValue">The largest value in the view.</param>
  /// <returns>The view.</returns>
  /// <exception cref="ArgumentException"><paramref name="lowerValue"/> is more than <paramref name="upperValue"/>.</exception>
  /// <exception cref="ArgumentOutOfRangeException">The set is a view itself and a bound lies outside of its range.</exception>
  public virtual SortedSet<T> GetViewBetween(T? lowerValue, T? upperValue) {
    if (this._comparer.Compare(lowerValue!, upperValue!) > 0)
      AlwaysThrow.ArgumentException(nameof(lowerValue), "Must be less than or equal to upperValue.");

    return new View(this, lowerValue, upperValue);
  }

  /// <summary>Copies all elements into an array.</summary>
  /// <param name="array">The destination.</param>
  public void CopyTo(T[] array) => this.CopyTo(array, 0, this.Count);

  /// <summary>Copies all elements into an array.</summary>
  /// <param name="array">The destination.</param>
  /// <param name="index">The index in the array at which copying begins.</param>
  public void CopyTo(T[] array, int index) => this.CopyTo(array, index, this.Count);

  /// <summary>Copies the first elements into an array.</summary>
  /// <param name="array">The destination.</param>
  /// <param name="index">The index in the array at which copying begins.</param>
  /// <param name="count">The largest number of elements to copy.</param>
  /// <exception cref="ArgumentNullException"><paramref name="array"/> is <see langword="null"/>.</exception>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> or <paramref name="count"/> is negative.</exception>
  /// <exception cref="ArgumentException">The array is too small.</exception>
  public void CopyTo(T[] array, int index, int count) {
    if (array == null)
      AlwaysThrow.ArgumentNullException(nameof(array));
    if (index < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(index));
    if (count < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(count));
    if (count > array.Length - index)
      _ThrowArrayTooSmall();

    if (count == 0)
      return;

    foreach (var item in this) {
      array[index++] = item;
      if (--count == 0)
        break;
    }
  }

  void ICollection.CopyTo(Array array, int index) {
    if (array == null)
      AlwaysThrow.ArgumentNullException(nameof(array));
    if (array.Rank != 1)
      AlwaysThrow.ArgumentException(nameof(array), "Only single dimensional arrays are supported for the requested action.");
    if (array.GetLowerBound(0) != 0)
      AlwaysThrow.ArgumentException(nameof(array), "The lower bound of target array must be zero.");
    if (index < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(index));
    if (array.Length - index < this.Count)
      _ThrowArrayTooSmall();

    if (array is T[] typed) {
      this.CopyTo(typed, index);
      return;
    }

    if (array is not object?[] objects) {
      AlwaysThrow.ArgumentException(nameof(array), _INCOMPATIBLE_ARRAY);
      return;
    }

    try {
      foreach (var item in this)
        objects[index++] = item;
    } catch (ArrayTypeMismatchException) {
      AlwaysThrow.ArgumentException(nameof(array), _INCOMPATIBLE_ARRAY);
    }
  }

  private const string _INCOMPATIBLE_ARRAY = "Target array type is not compatible with the type of items in the collection.";

  /// <summary>Returns an enumerator over the elements in sort order.</summary>
  /// <returns>The enumerator.</returns>
  public Enumerator GetEnumerator() => new(this);

  IEnumerator<T> IEnumerable<T>.GetEnumerator() => this.GetEnumerator();

  IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

  /// <summary>Returns the elements in reverse order.</summary>
  /// <returns>The elements, read from the set while they are enumerated.</returns>
  public IEnumerable<T> Reverse() {
    var enumerator = new Enumerator(this, true);
    while (enumerator.MoveNext())
      yield return enumerator.Current;
  }

  #endregion

  #region set operations

  /// <summary>Adds all elements of a collection.</summary>
  /// <param name="other">The collection.</param>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public void UnionWith(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (other is SortedSet<T> sortedSet && this is not View) {
      if (this._count == 0) {
        SortedSet<T> copy = new(sortedSet, this._comparer);
        this._root = copy._root;
        this._count = copy._count;
        ++this._version;
        return;
      }

      // Merging costs as much as both sets together, so it is not worth it for a few elements
      if (this._HasEqualComparer(sortedSet) && sortedSet.Count > this._count / 2) {
        this._MergeWith(sortedSet);
        return;
      }
    }

    foreach (var item in other)
      if (!this.Contains(item))
        this.AddIfNotPresent(item);
  }

  /// <summary>Removes all elements that a collection does not have.</summary>
  /// <param name="other">The collection.</param>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public virtual void IntersectWith(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0 || ReferenceEquals(other, this))
      return;

    if (other is SortedSet<T> sortedSet && this is not View && this._HasEqualComparer(sortedSet)) {
      this._IntersectWithSorted(sortedSet);
      return;
    }

    List<T> common = new(this.Count);
    foreach (var item in other)
      if (this.Contains(item))
        common.Add(item);

    this.Clear();
    foreach (var item in common)
      this.AddIfNotPresent(item);
  }

  /// <summary>Removes all elements of a collection.</summary>
  /// <param name="other">The collection.</param>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public void ExceptWith(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    // .NET reads the field here, which is 0 in a new view: there nothing is removed from it
    if (this.Count == 0)
      return;

    if (ReferenceEquals(other, this)) {
      this.Clear();
      return;
    }

    var min = this.Min!;
    var max = this.Max!;
    if (other is SortedSet<T> sortedSet && this._HasEqualComparer(sortedSet)) {
      if (this._comparer.Compare(sortedSet.Max!, min) < 0 || this._comparer.Compare(sortedSet.Min!, max) > 0)
        return;

      foreach (var item in sortedSet) {
        if (this._comparer.Compare(item, min) < 0)
          continue;
        if (this._comparer.Compare(item, max) > 0)
          break;

        this.RemoveIfPresent(item);
      }

      return;
    }

    foreach (var item in other)
      if (this._comparer.Compare(item, min) >= 0 && this._comparer.Compare(item, max) <= 0 && this.Contains(item))
        this.RemoveIfPresent(item);
  }

  /// <summary>Keeps the elements that are either in the set or in a collection, but not in both.</summary>
  /// <param name="other">The collection; repeated elements count once.</param>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public void SymmetricExceptWith(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0) {
      this.UnionWith(other);
      return;
    }

    if (ReferenceEquals(other, this)) {
      this.Clear();
      return;
    }

    if (other is SortedSet<T> sortedSet && this._HasEqualComparer(sortedSet)) {
      foreach (var item in sortedSet)
        this._Toggle(item);

      return;
    }

    var elements = other.ToArray();
    Array.Sort(elements, 0, elements.Length, this._comparer);
    for (var i = 0; i < elements.Length; ++i)
      if (i == 0 || this._comparer.Compare(elements[i], elements[i - 1]) != 0)
        this._Toggle(elements[i]);
  }

  /// <summary>Determines whether all elements of the set are in a collection.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if the set is a subset; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool IsSubsetOf(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0)
      return true;

    if (other is SortedSet<T> sortedSet && this._HasEqualComparer(sortedSet))
      return this.Count <= sortedSet.Count && sortedSet._ContainsAll(this);

    this._CountFoundAndUnfound(other!, false, out var uniqueFound, out _);
    return uniqueFound == this.Count;
  }

  /// <summary>Determines whether all elements of the set are in a collection that has more than these.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if the set is a proper subset; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool IsProperSubsetOf(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (other is SortedSet<T> sortedSet && this._HasEqualComparer(sortedSet))
      return this.Count < sortedSet.Count && sortedSet._ContainsAll(this);

    this._CountFoundAndUnfound(other!, false, out var uniqueFound, out var unfound);
    return uniqueFound == this.Count && unfound > 0;
  }

  /// <summary>Determines whether the set has all elements of a collection.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if the set is a superset; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool IsSupersetOf(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    return (other is not SortedSet<T> sortedSet || !this._HasEqualComparer(sortedSet) || this.Count >= sortedSet.Count) && this._ContainsAll(other);
  }

  /// <summary>Determines whether the set has all elements of a collection and more than these.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if the set is a proper superset; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool IsProperSupersetOf(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0)
      return false;

    if (other is SortedSet<T> sortedSet && this._HasEqualComparer(sortedSet))
      return this.Count > sortedSet.Count && this._ContainsAll(sortedSet);

    this._CountFoundAndUnfound(other!, true, out var uniqueFound, out var unfound);
    return uniqueFound < this.Count && unfound == 0;
  }

  /// <summary>Determines whether the set and a collection have an element in common.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if there is a common element; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool Overlaps(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0 || other is ICollection<T> { Count: 0 })
      return false;

    if (
      other is SortedSet<T> sortedSet
      && this._HasEqualComparer(sortedSet)
      && (this._comparer.Compare(this.Min!, sortedSet.Max!) > 0 || this._comparer.Compare(this.Max!, sortedSet.Min!) < 0)
    )
      return false;

    foreach (var item in other)
      if (this.Contains(item))
        return true;

    return false;
  }

  /// <summary>Determines whether the set and a collection have the same elements.</summary>
  /// <param name="other">The collection; order and repeated elements do not matter.</param>
  /// <returns><see langword="true"/> if the elements are the same; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool SetEquals(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (other is SortedSet<T> sortedSet && this._HasEqualComparer(sortedSet)) {
      var mine = this.GetEnumerator();
      var theirs = sortedSet.GetEnumerator();
      for (;;) {
        var hasMine = mine.MoveNext();
        if (hasMine != theirs.MoveNext())
          return false;
        if (!hasMine)
          return true;
        if (this._comparer.Compare(mine.Current, theirs.Current) != 0)
          return false;
      }
    }

    this._CountFoundAndUnfound(other!, true, out var uniqueFound, out var unfound);
    return uniqueFound == this.Count && unfound == 0;
  }

  #endregion

  #region serialization

  void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) => this.GetObjectData(info, context);

  /// <summary>Stores the data needed to serialize the set.</summary>
  /// <param name="info">Takes the data.</param>
  /// <param name="context">The destination of the serialization.</param>
  /// <exception cref="ArgumentNullException"><paramref name="info"/> is <see langword="null"/>.</exception>
  protected virtual void GetObjectData(SerializationInfo info, StreamingContext context) {
    if (info == null)
      AlwaysThrow.ArgumentNullException(nameof(info));

    info.AddValue(_COUNT_NAME, this._count);
    info.AddValue(_COMPARER_NAME, this._comparer, typeof(IComparer<T>));
    info.AddValue(_VERSION_NAME, this._version);
    if (this._root == null)
      return;

    var items = new T[this._count];
    this.CopyTo(items);
    info.AddValue(_ITEMS_NAME, items, typeof(T[]));
  }

  void IDeserializationCallback.OnDeserialization(object? sender) => this.OnDeserialization(sender);

  /// <summary>Fills the set when the whole object graph has been deserialized.</summary>
  /// <param name="sender">Not used.</param>
  /// <exception cref="SerializationException">The data are missing or wrong.</exception>
  protected virtual void OnDeserialization(object? sender) {

    // A container may call this a second time
    if (this._comparer != null)
      return;

    var info = this._serializationInfo ?? throw new SerializationException("OnDeserialization method was called while the object was not being deserialized.");
    this._comparer = (IComparer<T>)info.GetValue(_COMPARER_NAME, typeof(IComparer<T>))!;
    var count = info.GetInt32(_COUNT_NAME);
    if (count != 0) {
      var items = (T[]?)info.GetValue(_ITEMS_NAME, typeof(T[])) ?? throw new SerializationException("The values for this dictionary are missing.");
      foreach (var item in items)
        this.AddIfNotPresent(item);
    }

    this._version = info.GetInt32(_VERSION_NAME);
    if (this._count != count)
      throw new SerializationException("The serialized Count information doesn't match the number of items.");

    this._serializationInfo = null;
  }

  #endregion

  #region helpers

  private bool _HasEqualComparer(SortedSet<T> other) => ReferenceEquals(this._comparer, other._comparer) || this._comparer.Equals(other._comparer);

  private void _Toggle(T item) {
    if (this.Contains(item))
      this.RemoveIfPresent(item);
    else
      this.AddIfNotPresent(item);
  }

  private bool _ContainsAll(IEnumerable<T> collection) {
    foreach (var item in collection)
      if (!this.Contains(item))
        return false;

    return true;
  }

  /// <summary>Finds the elements that match a condition, asked from the root downwards: the order .NET asks a predicate in.</summary>
  private List<T> _FindAllByLevel(Predicate<T> match) {
    this.Refresh();
    List<T> result = [];
    if (this._root == null)
      return result;

    Queue<Node> nodes = new();
    nodes.Enqueue(this._root);
    while (nodes.Count > 0) {
      var node = nodes.Dequeue();
      var isBelow = this.IsBeyond(node.item, true);
      var isAbove = this.IsBeyond(node.item, false);
      if (!isBelow && !isAbove && match(node.item))
        result.Add(node.item);

      if (node.left != null && !isBelow)
        nodes.Enqueue(node.left);
      if (node.right != null && !isAbove)
        nodes.Enqueue(node.right);
    }

    return result;
  }

  /// <summary>Counts which elements of a collection are in the set, each once, and which are not.</summary>
  /// <remarks>
  /// .NET marks the places of the nodes in a bit array with room for <see cref="Count"/> places. A tree that is not full has places
  /// beyond, and there repeated elements count again: {1..14} then equals a sequence of 2 to 14 with 14 twice.
  /// </remarks>
  private void _CountFoundAndUnfound(IEnumerable<T> other, bool stopAtUnfound, out int uniqueFound, out int unfound) {
    uniqueFound = 0;
    unfound = 0;
    if (this.Count == 0) {
      unfound = other.Any() ? 1 : 0;
      return;
    }

    HashSet<Node> found = [];
    foreach (var item in other) {
      var node = this.FindNode(item);
      if (node != null) {
        if (found.Add(node))
          ++uniqueFound;

        continue;
      }

      ++unfound;
      if (stopAtUnfound)
        return;
    }
  }

  private void _MergeWith(SortedSet<T> other) {
    var merged = new T[this._count + other.Count];
    var count = 0;
    var mine = this.GetEnumerator();
    var theirs = other.GetEnumerator();
    var hasMine = mine.MoveNext();
    var hasTheirs = theirs.MoveNext();
    while (hasMine || hasTheirs) {
      var order = !hasTheirs ? -1 : !hasMine ? 1 : this._comparer.Compare(mine.Current, theirs.Current);
      merged[count++] = order < 0 ? mine.Current : theirs.Current;
      if (order <= 0)
        hasMine = mine.MoveNext();
      if (order >= 0)
        hasTheirs = theirs.MoveNext();
    }

    this._SetSorted(merged, count);
  }

  private void _IntersectWithSorted(SortedSet<T> other) {
    var common = new T[Math.Min(this._count, other.Count)];
    var count = 0;
    var mine = this.GetEnumerator();
    var theirs = other.GetEnumerator();
    var hasBoth = mine.MoveNext() && theirs.MoveNext();
    while (hasBoth) {
      var order = this._comparer.Compare(mine.Current, theirs.Current);
      if (order == 0)
        common[count++] = theirs.Current;

      hasBoth = (order > 0 || mine.MoveNext()) && (order < 0 || theirs.MoveNext());
    }

    this._SetSorted(common, count);
  }

  private void _SetSorted(T[] elements, int count) {
    this._root = _BuildTree(elements, 0, count - 1, null);
    this._count = count;
    ++this._version;
  }

  /// <summary>Builds a balanced tree from a part of a sorted array.</summary>
  /// <param name="elements">The sorted array.</param>
  /// <param name="first">The index of the first element.</param>
  /// <param name="last">The index of the last element.</param>
  /// <param name="redNode">A red node that goes below the first element, or <see langword="null"/>.</param>
  /// <returns>The root, or <see langword="null"/> if there is no element.</returns>
  /// <remarks>
  /// The middle element becomes the root. Of an even number the one behind the middle is left over; it goes as a red node to the
  /// bottom of the right side, so both sides keep the same number of black nodes.
  /// </remarks>
  private static Node? _BuildTree(T[] elements, int first, int last, Node? redNode) {
    switch (last - first + 1) {
      case 0:
        return null;
      case 1:
        return new(elements[first], false) { left = redNode };
      case 2:
        return new(elements[first], false) { left = redNode, right = new(elements[last], true) };
      case 3:
        return new(elements[first + 1], false) {
          left = new(elements[first], false) { left = redNode },
          right = new(elements[last], false)
        };
      default: {
        var middle = first + ((last - first) >> 1);
        var isEven = ((last - first) & 1) != 0;
        return new(elements[middle], false) {
          left = _BuildTree(elements, first, middle - 1, redNode),
          right = isEven
            ? _BuildTree(elements, middle + 2, last, new(elements[middle + 1], true))
            : _BuildTree(elements, middle + 1, last, null)
        };
      }
    }
  }

  /// <summary>Resolves two red nodes in a row; <paramref name="parent"/> is right afterwards, the nodes above it need not be.</summary>
  private void _BalanceInsertion(Node current, ref Node parent, Node grandParent, Node? greatGrandParent) {
    var isParentRight = grandParent.right == parent;
    var isCurrentRight = parent.right == current;
    Node top;
    if (isParentRight == isCurrentRight)
      top = isCurrentRight ? grandParent.RotateLeft() : grandParent.RotateRight();
    else {
      top = isCurrentRight ? grandParent.RotateLeftRight() : grandParent.RotateRightLeft();
      parent = greatGrandParent!;
    }

    grandParent.isRed = true;
    top.isRed = false;
    this._ReplaceChildOrRoot(greatGrandParent, grandParent, top);
  }

  private void _ReplaceChildOrRoot(Node? parent, Node child, Node? newChild) {
    if (parent == null)
      this._root = newChild;
    else
      parent.ReplaceChild(child, newChild);
  }

  /// <summary>Takes a node out of the tree and puts its successor in its place.</summary>
  private void _ReplaceNode(Node match, Node? parentOfMatch, Node successor, Node parentOfSuccessor) {
    if (successor == match)

      // Without a right side there is no successor
      successor = match.left!;
    else {
      if (successor.right != null)
        successor.right.isRed = false;

      if (parentOfSuccessor != match) {
        parentOfSuccessor.left = successor.right;
        successor.right = match.right;
      }

      successor.left = match.left;
    }

    if (successor != null)
      successor.isRed = match.isRed;

    this._ReplaceChildOrRoot(parentOfMatch, match, successor);
  }

  [DoesNotReturn]
  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowArrayTooSmall()
    => throw new ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.")
    ;

  #endregion

}

#endif
