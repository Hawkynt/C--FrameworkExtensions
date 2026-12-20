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

using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using NuGet.Frameworks;

// Checks that every asset of a multi-targeted assembly is a binary superset of each older asset NuGet
// may hand out alongside it: a library compiled against the older asset must still bind to the newer.
//
// usage: Backports.CompatibilityCheck <output dir with one folder per framework> <assembly file name> <exceptions file> <framework;framework;...> [<intermediate dir>]
// The intermediate dir holds one folder per framework with BackportsReferences.txt, the asset's compile
// references; without it forwarded types are taken on trust.
//
// For every pair (older, newer) where the newer framework can consume the older asset:
//   - each public type of the older asset is defined or forwarded in the newer one;
//   - each public or protected method and field of a type both define exists in the newer one with the
//     very same signature - what the runtime binds a call to;
//   - when the newer asset forwards a type the older one defines, the type it forwards to - found in the
//     newer asset's compile references - has each of those members too: a polyfill whose signature
//     differs from the real type's breaks every library compiled against it.
// Compiler-generated types (C# 14 extension block metadata) are not bound to by calls and are skipped.
// Entries listed in the exceptions file (one per line, '#' starts a comment) are accepted.

if (args.Length is not (4 or 5)) {
  Console.Error.WriteLine("usage: Backports.CompatibilityCheck <output dir> <assembly file> <exceptions file> <frameworks> [<intermediate dir>]");
  return 2;
}

var (outputDir, assemblyFile, exceptionsFile, frameworkList) = (args[0], args[1], args[2], args[3]);
var intermediateDir = args.Length == 5 ? args[4] : null;
var exceptions = File.Exists(exceptionsFile)
  ? File.ReadAllLines(exceptionsFile).Select(static l => (l.IndexOf('#') is var i and >= 0 ? l[..i] : l).Trim()).Where(static l => l.Length > 0).ToHashSet(StringComparer.Ordinal)
  : [];

var assets = new List<(NuGetFramework Framework, string Name, Surface Surface)>();
foreach (var name in frameworkList.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) {
  var path = Path.Combine(outputDir, name, assemblyFile);
  if (!File.Exists(path)) {
    Console.Error.WriteLine($"{assemblyFile}: error BCC0002: asset for {name} not found at {path}");
    return 1;
  }

  var references = intermediateDir is null ? null : Path.Combine(intermediateDir, name, "BackportsReferences.txt");
  assets.Add((NuGetFramework.Parse(name), name, Surface.Read(path, references is not null && File.Exists(references) ? File.ReadAllLines(references) : null)));
}

var compatibility = DefaultCompatibilityProvider.Instance;
var failures = 0;
var used = new HashSet<string>(StringComparer.Ordinal);
var unreachable = new List<string>();
foreach (var newer in assets)
  foreach (var older in assets) {
    if (ReferenceEquals(older.Name, newer.Name) || !compatibility.IsCompatible(newer.Framework, older.Framework))
      continue;

    foreach (var entry in older.Surface.MissingIn(newer.Surface)) {
      if (exceptions.Contains(entry)) {
        used.Add(entry);
        continue;
      }

      // A member the framework's own type lacks cannot be added to it: a library calling it on the
      // older asset cannot run on the newer one, whatever Backports does. Reported, not failed.
      if (entry.EndsWith(Surface.NotOnRealType, StringComparison.Ordinal)) {
        unreachable.Add($"{older.Name} -> {newer.Name}: {entry[..^Surface.NotOnRealType.Length]}");
        continue;
      }

      Console.WriteLine($"{assemblyFile}: error BCC0001: {older.Name} -> {newer.Name}: {entry} is gone; a library built against {older.Name} fails on {newer.Name}");
      ++failures;
    }
  }

if (intermediateDir is not null) {
  var report = Path.Combine(intermediateDir, "BinaryCompatibility.Unreachable.txt");
  File.WriteAllLines(report, [
    "# Members a polyfill declares on a type that a newer asset forwards to the framework's (or an official",
    "# package's) own type, which lacks them. A library built against the older asset that calls one of",
    "# these fails on the newer asset; no polyfill can add a member to someone else's type.",
    .. unreachable.Order(StringComparer.Ordinal),
  ]);
  if (unreachable.Count > 0)
    Console.WriteLine($"{assemblyFile}: {unreachable.Select(static u => u[(u.IndexOf(": ", StringComparison.Ordinal) + 2)..]).Distinct().Count()} polyfill member(s) are missing on the real type they forward to ({unreachable.Count} asset pairs); listed in {report}");
}

foreach (var stale in exceptions.Where(e => !used.Contains(e)).OrderBy(static e => e, StringComparer.Ordinal))
  Console.WriteLine($"{assemblyFile}: warning BCC0003: exception no longer needed: {stale}");

Console.WriteLine($"{assemblyFile}: {assets.Count} assets checked, {failures} break(s), {used.Count} accepted exception(s).");
return failures == 0 ? 0 : 1;

sealed class Surface {
  public const string NotOnRealType = " (forwarded: not on the real type)";

  private readonly HashSet<string> _types = new(StringComparer.Ordinal);
  private readonly HashSet<string> _forwards = new(StringComparer.Ordinal);
  private readonly Dictionary<string, HashSet<string>> _members = new(StringComparer.Ordinal);
  private readonly Dictionary<string, string> _bases = new(StringComparer.Ordinal);
  private string[]? _references;
  private Surface? _referenced;

  public static Surface Read(string path, string[]? references = null) {
    var surface = new Surface { _references = references };
    surface.Add(path, onlyTypes: null);
    foreach (var handle in ReadForwards(path))
      surface._forwards.Add(handle);

    return surface;
  }

  private static List<string> ReadForwards(string path) {
    using var stream = File.OpenRead(path);
    using var pe = new PEReader(stream);
    var md = pe.GetMetadataReader();
    var result = new List<string>();
    foreach (var handle in md.ExportedTypes) {
      var exported = md.GetExportedType(handle);
      var ns = md.GetString(exported.Namespace);
      result.Add((ns.Length > 0 ? ns + "." : "") + md.GetString(exported.Name));
    }

    return result;
  }

  /// <summary>The public surface the compile references define, read once, for the types forwarded to them.</summary>
  private Surface? Referenced {
    get {
      if (this._referenced is not null || this._references is null)
        return this._referenced;

      var referenced = new Surface();
      foreach (var reference in this._references)
        if (File.Exists(reference))
          referenced.Add(reference, onlyTypes: null);

      return this._referenced = referenced;
    }
  }

  private void Add(string path, HashSet<string>? onlyTypes) {
    using var stream = File.OpenRead(path);
    using var pe = new PEReader(stream);
    if (!pe.HasMetadata)
      return;

    var md = pe.GetMetadataReader();
    var signatures = new SignatureFormatter();

    foreach (var handle in md.TypeDefinitions) {
      var type = md.GetTypeDefinition(handle);
      if (!IsVisible(md, type))
        continue;

      var name = SignatureFormatter.TypeName(md, handle);
      if (onlyTypes is not null && !onlyTypes.Contains(name.IndexOf('/') is var nestedAt and > 0 ? name[..nestedAt] : name))
        continue;

      if (!this._types.Add(name))
        continue;

      var members = this._members[name] = new(StringComparer.Ordinal);
      if (!type.BaseType.IsNil) {
        var baseName = type.BaseType.Kind switch {
          HandleKind.TypeDefinition => SignatureFormatter.TypeName(md, (TypeDefinitionHandle)type.BaseType),
          HandleKind.TypeReference => signatures.GetTypeFromReference(md, (TypeReferenceHandle)type.BaseType, 0),
          _ => signatures.GetTypeFromSpecification(md, null, (TypeSpecificationHandle)type.BaseType, 0),
        };
        this._bases[name] = baseName.IndexOf('<') is var open and > 0 ? baseName[..open] : baseName;
      }

      var sealedType = (type.Attributes & TypeAttributes.Sealed) != 0;

      foreach (var methodHandle in type.GetMethods()) {
        var method = md.GetMethodDefinition(methodHandle);
        if (!IsVisible(method.Attributes & MethodAttributes.MemberAccessMask, sealedType))
          continue;

        var signature = method.DecodeSignature(signatures, null);
        members.Add($"M:{name}::{md.GetString(method.Name)}{(signature.GenericParameterCount > 0 ? "`" + signature.GenericParameterCount : "")}({string.Join(",", signature.ParameterTypes)}):{signature.ReturnType}");
      }

      foreach (var fieldHandle in type.GetFields()) {
        var field = md.GetFieldDefinition(fieldHandle);
        if ((field.Attributes & FieldAttributes.Literal) == 0 && IsVisible((MethodAttributes)(int)(field.Attributes & FieldAttributes.FieldAccessMask), sealedType))
          members.Add($"F:{name}::{md.GetString(field.Name)}:{field.DecodeSignature(signatures, null)}");
      }
    }

  }

  public IEnumerable<string> MissingIn(Surface newer) {
    foreach (var type in this._types.OrderBy(static t => t, StringComparer.Ordinal)) {
      if (newer._forwards.Contains(type) || (type.IndexOf('/') is var nested and > 0 && newer._forwards.Contains(type[..nested]))) {
        // Forwarded: the member a library bound to must exist on the type it now resolves to.
        if (newer.Referenced is not { } target || !target._members.ContainsKey(type))
          continue;

        foreach (var member in this._members[type].OrderBy(static m => m, StringComparer.Ordinal))
          if (!target.Declares(type, member))
            yield return member + (target.DeclaresWithOtherReturnType(type, member) ? " (forwarded: return type differs)" : NotOnRealType);

        continue;
      }

      if (!newer._types.Contains(type)) {
        yield return "T:" + type;
        continue;
      }

      var kept = newer._members[type];
      foreach (var member in this._members[type].OrderBy(static m => m, StringComparer.Ordinal))
        if (!kept.Contains(member))
          yield return member;
    }
  }

  /// <summary>Whether <paramref name="type"/> or a base type declares <paramref name="member"/>; a call binds up the hierarchy.</summary>
  private bool Declares(string type, string member) {
    var separator = member.IndexOf("::", StringComparison.Ordinal);
    var tail = member[separator..];
    for (string? current = type; current is not null && this._members.TryGetValue(current, out var members); this._bases.TryGetValue(current, out current))
      if (members.Contains(member[..2] + current + tail))
        return true;

    return false;
  }

  /// <summary>Whether the hierarchy has the member with these very parameters but another return type.</summary>
  private bool DeclaresWithOtherReturnType(string type, string member) {
    var separator = member.IndexOf("::", StringComparison.Ordinal);
    var close = member.LastIndexOf("):", StringComparison.Ordinal);
    if (!member.StartsWith("M:", StringComparison.Ordinal) || close < separator)
      return false;

    var parameters = member[(separator + 2)..close];
    for (string? current = type; current is not null && this._members.TryGetValue(current, out var members); this._bases.TryGetValue(current, out current))
      foreach (var candidate in members) {
        var at = candidate.IndexOf("::", StringComparison.Ordinal) + 2;
        var end = candidate.LastIndexOf("):", StringComparison.Ordinal);
        if (end > at && candidate.AsSpan(at, end - at).SequenceEqual(parameters))
          return true;
      }

    return false;
  }

  private static bool IsVisible(MetadataReader md, TypeDefinition type) {
    if (md.GetString(type.Name).StartsWith('<'))
      return false;

    var visibility = type.Attributes & TypeAttributes.VisibilityMask;
    if (visibility == TypeAttributes.Public)
      return true;

    if (visibility is not (TypeAttributes.NestedPublic or TypeAttributes.NestedFamily or TypeAttributes.NestedFamORAssem))
      return false;

    var declaring = md.GetTypeDefinition(type.GetDeclaringType());
    return IsVisible(md, declaring) && (visibility == TypeAttributes.NestedPublic || (declaring.Attributes & TypeAttributes.Sealed) == 0);
  }

  private static bool IsVisible(MethodAttributes access, bool sealedType)
    => access == MethodAttributes.Public || (!sealedType && access is MethodAttributes.Family or MethodAttributes.FamORAssem);
}

/// <summary>Spells signatures without assembly names: a type keeps its name when it is forwarded elsewhere.</summary>
sealed class SignatureFormatter : ISignatureTypeProvider<string, object?> {
  public static string TypeName(MetadataReader md, TypeDefinitionHandle handle) {
    var type = md.GetTypeDefinition(handle);
    var declaring = type.GetDeclaringType();
    if (!declaring.IsNil)
      return TypeName(md, declaring) + "/" + md.GetString(type.Name);

    var ns = md.GetString(type.Namespace);
    return (ns.Length > 0 ? ns + "." : "") + md.GetString(type.Name);
  }

  private static string ReferenceName(MetadataReader md, TypeReferenceHandle handle) {
    var type = md.GetTypeReference(handle);
    if (type.ResolutionScope.Kind == HandleKind.TypeReference)
      return ReferenceName(md, (TypeReferenceHandle)type.ResolutionScope) + "/" + md.GetString(type.Name);

    var ns = md.GetString(type.Namespace);
    return (ns.Length > 0 ? ns + "." : "") + md.GetString(type.Name);
  }

  public string GetArrayType(string elementType, ArrayShape shape) => elementType + "[" + new string(',', shape.Rank - 1) + "]";
  public string GetByReferenceType(string elementType) => elementType + "&";
  public string GetFunctionPointerType(MethodSignature<string> signature) => "method " + signature.ReturnType + "*(" + string.Join(",", signature.ParameterTypes) + ")";
  public string GetGenericInstantiation(string genericType, ImmutableArray<string> typeArguments) => genericType + "<" + string.Join(",", typeArguments) + ">";
  public string GetGenericMethodParameter(object? genericContext, int index) => "!!" + index;
  public string GetGenericTypeParameter(object? genericContext, int index) => "!" + index;
  public string GetModifiedType(string modifier, string unmodifiedType, bool isRequired) => unmodifiedType + (isRequired ? " modreq(" : " modopt(") + modifier + ")";
  public string GetPinnedType(string elementType) => elementType + " pinned";
  public string GetPointerType(string elementType) => elementType + "*";
  public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode.ToString();
  public string GetSZArrayType(string elementType) => elementType + "[]";
  public string GetTypeFromDefinition(MetadataReader md, TypeDefinitionHandle handle, byte rawTypeKind) => TypeName(md, handle);
  public string GetTypeFromReference(MetadataReader md, TypeReferenceHandle handle, byte rawTypeKind) => ReferenceName(md, handle);
  public string GetTypeFromSpecification(MetadataReader md, object? genericContext, TypeSpecificationHandle handle, byte rawTypeKind) => md.GetTypeSpecification(handle).DecodeSignature(this, genericContext);
}
