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
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
public class MarshalUtf8Tests {

  [TestCase("")]
  [TestCase("plain")]
  [TestCase("\u00e4\u00f6\u00fc \u20ac \U0001F600")]
  [Category("HappyPath")]
  public void StringToCoTaskMemUTF8_ThenPtrToStringUTF8_RoundTrips(string text) {
    var native = Marshal.StringToCoTaskMemUTF8(text);
    try {
      Assert.That(Marshal.PtrToStringUTF8(native), Is.EqualTo(text));
    } finally {
      Marshal.FreeCoTaskMem(native);
    }
  }

  [Test]
  [Category("HappyPath")]
  public void PtrToStringUTF8_WithLength_DecodesOnlyThatMany() {
    var native = Marshal.StringToCoTaskMemUTF8("abcdef");
    try {
      Assert.That(Marshal.PtrToStringUTF8(native, 3), Is.EqualTo("abc"));
    } finally {
      Marshal.FreeCoTaskMem(native);
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void Null_MapsToZeroAndBack() {
    Assert.That(Marshal.StringToCoTaskMemUTF8(null), Is.EqualTo(IntPtr.Zero));
    Assert.That(Marshal.PtrToStringUTF8(IntPtr.Zero), Is.Null);
  }

}
