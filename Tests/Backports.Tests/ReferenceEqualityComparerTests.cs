using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
public class ReferenceEqualityComparerTests {

  /// <summary>Hashes itself through the comparer, as a type with some instances compared by reference does.</summary>
  private sealed class HashedByIdentity {
    public override bool Equals(object other) => ReferenceEquals(this, other);
    public override int GetHashCode() => ReferenceEqualityComparer.Instance.GetHashCode(this);
  }

  [Test]
  public void GetHashCode_DoesNotAskTheObject() {
    var item = new HashedByIdentity();

    Assert.That(item.GetHashCode(), Is.EqualTo(ReferenceEqualityComparer.Instance.GetHashCode(item)));
  }

  [Test]
  public void GetHashCode_OfNull_IsZero() => Assert.That(ReferenceEqualityComparer.Instance.GetHashCode(null), Is.Zero);

  [Test]
  public void EqualStrings_AreDifferentKeys() {
    var first = new string('x', 3);
    var second = new string('x', 3);
    var keys = new Dictionary<object, int>(ReferenceEqualityComparer.Instance) { [first] = 1, [second] = 2 };

    Assert.That(keys.Count, Is.EqualTo(2));
    Assert.That(keys[first], Is.EqualTo(1));
  }

}
