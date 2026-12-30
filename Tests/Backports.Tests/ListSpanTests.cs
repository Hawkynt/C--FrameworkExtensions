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

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using NUnit.Framework;

namespace Backports.Tests;

/// <summary>Lists filled from spans, and read-only lists written as collection expressions, on every target.</summary>
[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("ReadOnlyCollections")]
public class ListSpanTests {

  [Test]
  [Category("HappyPath")]
  public void AddRange_FromSpan_AppendsInOrder() {
    var list = new List<int> { 1 };
    ReadOnlySpan<int> more = new[] { 2, 3 };
    list.AddRange(more);
    Assert.That(list, Is.EqualTo(new[] { 1, 2, 3 }));
  }

  [Test]
  [Category("EdgeCase")]
  public void AddRange_FromEmptySpan_ChangesNothing() {
    var list = new List<int> { 1 };
    list.AddRange(ReadOnlySpan<int>.Empty);
    Assert.That(list, Is.EqualTo(new[] { 1 }));
  }

  [Test]
  [Category("HappyPath")]
  public void InsertRange_FromSpan_InsertsInOrder() {
    var list = new List<int> { 1, 4 };
    ReadOnlySpan<int> more = new[] { 2, 3 };
    list.InsertRange(1, more);
    Assert.That(list, Is.EqualTo(new[] { 1, 2, 3, 4 }));
  }

  [Test]
  [Category("HappyPath")]
  public void CopyTo_Span_CopiesEveryItem() {
    var target = new int[3];
    new List<int> { 1, 2 }.CopyTo(target.AsSpan());
    Assert.That(target, Is.EqualTo(new[] { 1, 2, 0 }));
  }

  [Test]
  [Category("HappyPath")]
  public void ReadOnlyList_FromCollectionExpression_HoldsTheItems() {
    var tail = new List<int> { 2, 3 };
    IReadOnlyList<int> list = [1, .. tail];
    Assert.That(list.Count, Is.EqualTo(3));
    Assert.That(list[0], Is.EqualTo(1));
    Assert.That(list[2], Is.EqualTo(3));
  }

  [Test]
  [Category("EdgeCase")]
  public void ReadOnlyCollections_FromEmptyCollectionExpression_AreEmpty() {
    IReadOnlyList<string> list = [];
    IReadOnlyCollection<string> collection = [];
    Assert.That(list.Count, Is.EqualTo(0));
    Assert.That(collection.Count, Is.EqualTo(0));
  }

}
