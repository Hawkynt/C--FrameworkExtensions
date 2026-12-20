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
using System.IO;
using System.Text;
using System.Text.Json;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
public class Utf8JsonTests {

  [Test]
  [Category("HappyPath")]
  public void Reader_ObjectKeys_ArePropertyNames() {
    var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes("{\"a\": \"b\", \"n\": 1.5}"));
    Assert.That(reader.Read() && reader.TokenType == JsonTokenType.StartObject);
    Assert.That(reader.Read() && reader.TokenType == JsonTokenType.PropertyName && reader.GetString() == "a");
    Assert.That(reader.Read() && reader.TokenType == JsonTokenType.String && reader.GetString() == "b");
    Assert.That(reader.Read() && reader.TokenType == JsonTokenType.PropertyName && reader.GetString() == "n");
    Assert.That(reader.Read() && reader.TokenType == JsonTokenType.Number);
    Assert.That(reader.GetSingle(), Is.EqualTo(1.5f));
    Assert.That(reader.TryGetSingle(out var value) && value == 1.5f);
  }

  [Test]
  [Category("HappyPath")]
  public void Reader_FromSpan_WithCommentsSkipped_ReadsTheValues() {
    ReadOnlySpan<byte> json = Encoding.UTF8.GetBytes("// head\n{ /* inner */ \"x\": 2 }");
    var reader = new Utf8JsonReader(json, new JsonReaderOptions { CommentHandling = JsonCommentHandling.Skip });
    Assert.That(reader.Read() && reader.TokenType == JsonTokenType.StartObject);
    Assert.That(reader.Read() && reader.TokenType == JsonTokenType.PropertyName);
    Assert.That(reader.Read() && reader.GetInt32() == 2);
    Assert.That(reader.Read() && reader.TokenType == JsonTokenType.EndObject);
  }

  [Test]
  [Category("HappyPath")]
  public void Writer_NamedObjectAndSingle_WritesTheirJson() {
    using var stream = new MemoryStream();
    using (var writer = new Utf8JsonWriter(stream)) {
      writer.WriteStartObject();
      writer.WriteStartObject("font");
      // A value a float holds exactly: the official package on .NET Framework writes floats with nine
      // significant digits ("G9"), so 9.1f would read 9.10000038 there.
      writer.WriteNumber("size", 9.5f);
      writer.WriteEndObject();
      writer.WriteStartArray("list");
      writer.WriteNumberValue(1.25f);
      writer.WriteEndArray();
      writer.WriteEndObject();
    }

    Assert.That(Encoding.UTF8.GetString(stream.ToArray()), Is.EqualTo("{\"font\":{\"size\":9.5},\"list\":[1.25]}"));
  }

}
