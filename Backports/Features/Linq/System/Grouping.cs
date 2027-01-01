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

#if !SUPPORTS_LINQ
using Guard;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq;

/// <summary>
/// The elements of one key; a read-only list, as in the framework, so that counting and copying need no walk.
/// </summary>
/// <remarks>Follows Grouping of https://github.com/dotnet/runtime (MIT, .NET Foundation and Contributors).</remarks>
internal sealed class Grouping<TKey, TElement>(TKey key, int hashCode) : IGrouping<TKey, TElement>, IList<TElement> {

  private TElement[] _elements = new TElement[1];
  private int _count;

  internal readonly int HashCode = hashCode;
  internal Grouping<TKey, TElement> Next;
  internal Grouping<TKey, TElement> NextInBucket;

  public TKey Key { get; } = key;

  internal void Add(TElement element) {
    if (this._elements.Length == this._count)
      Array.Resize(ref this._elements, checked(this._count * 2));

    this._elements[this._count++] = element;
  }

  internal TElement[] ToTrimmedArray() {
    if (this._elements.Length != this._count)
      Array.Resize(ref this._elements, this._count);

    return this._elements;
  }

  public IEnumerator<TElement> GetEnumerator() {
    for (var i = 0; i < this._count; ++i)
      yield return this._elements[i];
  }

  IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

  int ICollection<TElement>.Count => this._count;
  bool ICollection<TElement>.IsReadOnly => true;
  bool ICollection<TElement>.Contains(TElement item) => Array.IndexOf(this._elements, item, 0, this._count) >= 0;
  void ICollection<TElement>.CopyTo(TElement[] array, int arrayIndex) => Array.Copy(this._elements, 0, array, arrayIndex, this._count);
  int IList<TElement>.IndexOf(TElement item) => Array.IndexOf(this._elements, item, 0, this._count);

  TElement IList<TElement>.this[int index] {
    get {
      if ((uint)index >= (uint)this._count)
        AlwaysThrow.ArgumentOutOfRangeException(nameof(index));

      return this._elements[index];
    }
    set => throw new NotSupportedException();
  }

  void ICollection<TElement>.Add(TElement item) => throw new NotSupportedException();
  void ICollection<TElement>.Clear() => throw new NotSupportedException();
  bool ICollection<TElement>.Remove(TElement item) => throw new NotSupportedException();
  void IList<TElement>.Insert(int index, TElement item) => throw new NotSupportedException();
  void IList<TElement>.RemoveAt(int index) => throw new NotSupportedException();

}

#endif
