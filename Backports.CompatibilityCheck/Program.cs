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
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using NuGet.Frameworks;

// Checks that every asset of a multi-targeted assembly is a binary superset of each older asset NuGet
// may hand out alongside it: a library compiled against the older asset must still bind to the newer.
//
// usage: Backports.CompatibilityCheck <output dir with one folder per framework> <assembly file name> <exceptions file> <framework;framework;...> [<intermediate dir> [<legacy file>]]
//        Backports.CompatibilityCheck strip <assembly> <legacy file> <reference surface to write>
//        Backports.CompatibilityCheck switches <source dir> <definition file> [<definition file> ...]
// The intermediate dir holds one folder per framework with BackportsReferences.txt, the asset's compile
// references; without it forwarded types are taken on trust. Beside each asset, ref/<framework>/ may hold
// its reference surface, what a library compiles against.
//
// For every pair (older, newer) where the newer framework can consume the older asset:
//   - each public type of the older asset is defined or forwarded in the newer one;
//   - each public or protected method and field of a type both define exists in the newer one with the
//     very same signature - what the runtime binds a call to;
//   - when the newer asset forwards a type the older one defines, the type it forwards to - found in the
//     newer asset's compile references - has each of those members too: a polyfill whose signature
//     differs from the real type's breaks every library compiled against it.
// A member the real type lacks cannot be added to it. Such members form the legacy file: the runtime
// assembly keeps them for libraries built against an earlier release, while the reference surface -
// the runtime assembly with them stripped ("strip" mode) - leaves them out, so a library compiled now
// binds to what every newer asset still has (Backports.SourceGenerators adds a reachable twin as an
// extension member where it can). The check fails when the legacy file is out of date (and rewrites
// it) and when a reference surface still has such a member.
// Compiler-generated types (C# 14 extension block metadata) are not bound to by calls and are skipped.
// Entries listed in the exceptions file (one per line, '#' starts a comment) are accepted.
//
// "switches" mode checks the sources instead: every SUPPORTS_* and DEPRECATED_* switch an #if or #elif
// asks for has to be defined by a DefineConstants of a definition file. One that is defined nowhere
// compiles the polyfill beside the framework's own member, where a call may be ambiguous. An OFFICIAL_*
// switch may be undefined: Backports does without that package.

// Marks a legacy entry that is a twin (see Backports.SourceGenerators/BinaryCompatibilityGenerator.Twins.cs).
const string TwinTag = "\ttwin";

if (args.Length == 4 && args[0] == "strip")
  return Strip(args[1], args[2], args[3]);

if (args.Length >= 3 && args[0] == "switches")
  return CheckSwitches(args[1], args[2..]);

if (args.Length is not (4 or 5 or 6)) {
  Console.Error.WriteLine("usage: Backports.CompatibilityCheck <output dir> <assembly file> <exceptions file> <frameworks> [<intermediate dir> [<legacy file>]]");
  Console.Error.WriteLine("       Backports.CompatibilityCheck strip <assembly> <legacy file> <reference surface to write>");
  Console.Error.WriteLine("       Backports.CompatibilityCheck switches <source dir> <definition file> [<definition file> ...]");
  return 2;
}

var (outputDir, assemblyFile, exceptionsFile, frameworkList) = (args[0], args[1], args[2], args[3]);
var intermediateDir = args.Length >= 5 ? args[4] : null;
var legacyFile = args.Length == 6 ? args[5] : null;
var exceptions = ReadList(exceptionsFile);

var assets = new List<(NuGetFramework Framework, string Name, Surface Surface, Surface? Reference)>();
foreach (var name in frameworkList.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) {
  var path = Path.Combine(outputDir, name, assemblyFile);
  if (!File.Exists(path)) {
    Console.Error.WriteLine($"{assemblyFile}: error BCC0002: asset for {name} not found at {path}");
    return 1;
  }

  var references = intermediateDir is null ? null : Path.Combine(intermediateDir, name, "BackportsReferences.txt");
  var referenceSurface = Path.Combine(outputDir, "ref", name, assemblyFile);
  assets.Add((
    NuGetFramework.Parse(name),
    name,
    Surface.Read(path, references is not null && File.Exists(references) ? File.ReadAllLines(references) : null),
    File.Exists(referenceSurface) ? Surface.Read(referenceSurface) : null
  ));
}

var compatibility = DefaultCompatibilityProvider.Instance;
var failures = 0;
var used = new HashSet<string>(StringComparer.Ordinal);
var unreachable = new List<string>();
var legacy = new SortedSet<string>(StringComparer.Ordinal);
foreach (var newer in assets)
  foreach (var older in assets) {
    if (ReferenceEquals(older.Name, newer.Name) || !compatibility.IsCompatible(newer.Framework, older.Framework))
      continue;

    foreach (var entry in older.Surface.MissingIn(newer.Surface)) {
      var bare = entry.EndsWith(Surface.NotOnRealType, StringComparison.Ordinal) ? entry[..^Surface.NotOnRealType.Length] : entry;
      if (exceptions.Contains(entry) || exceptions.Contains(bare)) {
        used.Add(exceptions.Contains(entry) ? entry : bare);
        continue;
      }

      // A member the framework's own type lacks cannot be added to it. A library compiled against the
      // older asset's reference surface must not be able to call one; the runtime assembly may keep
      // one for libraries built against an earlier release, which is reported, not failed.
      if (entry.EndsWith(Surface.NotOnRealType, StringComparison.Ordinal)) {
        var member = entry[..^Surface.NotOnRealType.Length];
        if (older.Surface.IsAbstract(member)) {
          Console.WriteLine($"{assemblyFile}: error BCC0006: {older.Name} -> {newer.Name}: {member} is abstract and not on the type {newer.Name} forwards to; a type derived from it cannot load on {newer.Name}");
          ++failures;
          continue;
        }

        legacy.Add(member);
        unreachable.Add($"{older.Name} -> {newer.Name}: {member}");
        if (older.Reference is { } reference && reference.Has(member)) {
          Console.WriteLine($"{assemblyFile}: error BCC0004: {older.Name} -> {newer.Name}: {member} is in the reference surface of {older.Name} but not on the type {newer.Name} forwards to; a library compiled against {older.Name} fails on {newer.Name}");
          ++failures;
        }

        continue;
      }

      // A twin no earlier release had: one a newer asset cannot keep leaves the reference surface, so no
      // library compiled now binds to it.
      var twins = entry.StartsWith("T:", StringComparison.Ordinal) ? older.Surface.TwinsOnly(entry[2..]) : older.Surface.IsTwin(entry) ? [entry] : null;
      if (twins is not null) {
        foreach (var twin in twins) {
          legacy.Add(twin + TwinTag);
          unreachable.Add($"{older.Name} -> {newer.Name}: {twin} (twin)");
          if (older.Reference is { } surface && surface.Has(twin)) {
            Console.WriteLine($"{assemblyFile}: error BCC0004: {older.Name} -> {newer.Name}: {twin} is in the reference surface of {older.Name} but {newer.Name} cannot keep it; a library compiled against {older.Name} fails on {newer.Name}");
            ++failures;
          }
        }

        continue;
      }

      Console.WriteLine($"{assemblyFile}: error BCC0001: {older.Name} -> {newer.Name}: {entry} is gone; a library built against {older.Name} fails on {newer.Name}");
      ++failures;
    }
  }

if (intermediateDir is not null) {
  var report = Path.Combine(intermediateDir, "BinaryCompatibility.Unreachable.txt");
  File.WriteAllLines(report, [
    "# Members an older asset keeps, outside its reference surface, on a type that a newer asset forwards",
    "# to the framework's (or an official package's) own type, which lacks them. Only libraries built",
    "# against an earlier release call these; one that does fails on the newer asset, as it always did.",
    "# Without a reference surface every such member is listed here.",
    .. unreachable.Order(StringComparer.Ordinal),
  ]);
  if (unreachable.Count > 0)
    Console.WriteLine($"{assemblyFile}: {unreachable.Select(static u => u[(u.IndexOf(": ", StringComparison.Ordinal) + 2)..]).Distinct().Count()} polyfill member(s) are missing on the real type they forward to ({unreachable.Count} asset pairs); listed in {report}");
}

if (legacyFile is not null) {
  string[] expected = [
    "# Members the runtime assembly keeps for libraries built against an earlier release, while the",
    "# reference surface (ref/<framework>) leaves them out: a newer asset forwards their type to the",
    "# framework's (or an official package's) own type, which lacks them. Written by",
    "# Backports.CompatibilityCheck; Backports.SourceGenerators adds a reachable twin of each where it can.",
    "# An entry ending in a tab and \"twin\" is such a twin a newer asset cannot keep: it stays, lowered and",
    "# hidden, in the runtime assembly of the frameworks that have it and leaves their reference surface.",
    .. legacy,
  ];
  if (!File.Exists(legacyFile) || !File.ReadAllLines(legacyFile).SequenceEqual(expected, StringComparer.Ordinal)) {
    File.WriteAllLines(legacyFile, expected);
    Console.WriteLine($"{assemblyFile}: error BCC0005: {legacyFile} was out of date and is rewritten ({legacy.Count} member(s)); build again");
    ++failures;
  }
}

foreach (var stale in exceptions.Where(e => !used.Contains(e)).OrderBy(static e => e, StringComparer.Ordinal))
  Console.WriteLine($"{assemblyFile}: warning BCC0003: exception no longer needed: {stale}");

Console.WriteLine($"{assemblyFile}: {assets.Count} assets checked, {failures} break(s), {used.Count} accepted exception(s).");
return failures == 0 ? 0 : 1;

static HashSet<string> ReadList(string file)
  => File.Exists(file)
    ? File.ReadAllLines(file).Select(static l => (l.IndexOf('#') is var i and >= 0 ? l[..i] : l).Trim()).Where(static l => l.Length > 0).ToHashSet(StringComparer.Ordinal)
    : [];

// The switches the sources ask for have to be defined somewhere.
static int CheckSwitches(string sourceDir, string[] definitionFiles) {
  var name = new Regex(@"\b(?:SUPPORTS|DEPRECATED)_\w+", RegexOptions.CultureInvariant);
  var condition = new Regex(@"^\s*#\s*(?:el)?if\b(?<expression>.*?)(?://.*)?$", RegexOptions.CultureInvariant);
  var defined = definitionFiles
    .SelectMany(static f => XDocument.Load(f).Descendants().Where(static e => e.Name.LocalName == "DefineConstants"))
    .SelectMany(e => name.Matches(e.Value))
    .Select(static m => m.Value)
    .ToHashSet(StringComparer.Ordinal);

  var (asked, failures) = (new HashSet<string>(StringComparer.Ordinal), 0);
  foreach (var file in Sources(new DirectoryInfo(sourceDir)).OrderBy(static f => f.FullName, StringComparer.Ordinal)) {
    var lineNumber = 0;
    foreach (var line in File.ReadLines(file.FullName)) {
      ++lineNumber;
      foreach (Match match in name.Matches(condition.Match(line).Groups["expression"].Value)) {
        asked.Add(match.Value);
        if (defined.Contains(match.Value))
          continue;

        Console.WriteLine($"{file.FullName}({lineNumber}): error BCC0007: {match.Value} is defined nowhere; define it in {Path.GetFileName(definitionFiles[0])} for the frameworks that have the feature");
        ++failures;
      }
    }
  }

  // No switch at all means the wrong directory, not clean sources.
  if (asked.Count == 0) {
    Console.Error.WriteLine($"error BCC0008: no switch is asked for below {sourceDir}");
    return 1;
  }

  Console.WriteLine($"{asked.Count} switches checked, {failures} use(s) of undefined ones.");
  return failures == 0 ? 0 : 1;

  static IEnumerable<FileInfo> Sources(DirectoryInfo directory)
    => directory.EnumerateFiles().Where(static f => f.Extension is ".cs" or ".tt" or ".ttinclude")
      .Concat(directory.EnumerateDirectories().Where(static d => d.Name is not ("bin" or "obj")).SelectMany(Sources));
}

// The reference surface: the assembly without the members of the legacy file.
static int Strip(string assembly, string legacyFile, string output) {
  // A twin entry names a twin some newer asset cannot keep: it leaves only where it is that twin, not a
  // hand-written polyfill of the same signature on another framework.
  var entries = ReadList(legacyFile);
  var legacy = entries.Where(static e => !e.EndsWith(TwinTag, StringComparison.Ordinal)).ToHashSet(StringComparer.Ordinal);
  var twins = entries.Where(static e => e.EndsWith(TwinTag, StringComparison.Ordinal)).Select(static e => e[..^TwinTag.Length]).ToHashSet(StringComparer.Ordinal);
  var tokens = new HashSet<int>();
  using (var stream = File.OpenRead(assembly))
  using (var pe = new PEReader(stream))
    foreach (var (handle, id, isTwin) in Surface.Members(pe.GetMetadataReader()))
      if (legacy.Contains(id) || (isTwin && twins.Contains(id)))
        tokens.Add(MetadataTokens.GetToken(handle));

  using var module = Mono.Cecil.ModuleDefinition.ReadModule(assembly, new Mono.Cecil.ReaderParameters { InMemory = true });
  var removed = 0;
  foreach (var type in module.GetTypes()) {
    foreach (var method in type.Methods.Where(m => tokens.Contains(m.MetadataToken.ToInt32())).ToList()) {
      foreach (var property in type.Properties.ToList()) {
        if (property.GetMethod == method)
          property.GetMethod = null;
        if (property.SetMethod == method)
          property.SetMethod = null;
        if (property.GetMethod is null && property.SetMethod is null)
          type.Properties.Remove(property);
      }

      foreach (var @event in type.Events.ToList())
        if (@event.AddMethod == method || @event.RemoveMethod == method || @event.InvokeMethod == method)
          type.Events.Remove(@event);

      type.Methods.Remove(method);
      ++removed;
    }

    foreach (var field in type.Fields.Where(f => tokens.Contains(f.MetadataToken.ToInt32())).ToList()) {
      type.Fields.Remove(field);
      ++removed;
    }
  }

  // A reference surface carries no code: a body could call what was just taken out.
  foreach (var type in module.GetTypes())
    foreach (var method in type.Methods.Where(static m => m.HasBody)) {
      var body = method.Body = new Mono.Cecil.Cil.MethodBody(method);
      var il = body.GetILProcessor();
      il.Emit(Mono.Cecil.Cil.OpCodes.Ldnull);
      il.Emit(Mono.Cecil.Cil.OpCodes.Throw);
    }

  Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
  module.Write(output);
  Console.WriteLine($"{Path.GetFileName(assembly)}: reference surface {output}: {removed} legacy member(s) left out");
  return 0;
}

sealed class Surface {
  public const string NotOnRealType = " (forwarded: not on the real type)";

  private readonly HashSet<string> _types = new(StringComparer.Ordinal);
  private readonly HashSet<string> _forwards = new(StringComparer.Ordinal);
  private readonly Dictionary<string, HashSet<string>> _members = new(StringComparer.Ordinal);
  private readonly Dictionary<string, string> _bases = new(StringComparer.Ordinal);
  private readonly HashSet<string> _abstract = new(StringComparer.Ordinal);
  private readonly HashSet<string> _twins = new(StringComparer.Ordinal);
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

      foreach (var (_, id, isAbstract, isTwin) in Members(md, handle, name, signatures)) {
        members.Add(id);
        if (isAbstract)
          this._abstract.Add(id);
        if (isTwin)
          this._twins.Add(id);
      }
    }

  }

  /// <summary>The public (or, in an unsealed type, protected) methods and non-constant fields of a type, as this check names them.</summary>
  public static IEnumerable<(EntityHandle Handle, string Id, bool IsAbstract, bool IsTwin)> Members(MetadataReader md, TypeDefinitionHandle handle, string name, SignatureFormatter signatures) {
    var type = md.GetTypeDefinition(handle);
    var sealedType = (type.Attributes & TypeAttributes.Sealed) != 0;

    // An interface member is implemented implicitly by a public member of the same signature, which
    // binds whether or not the implementing type saw the member: only an abstract class member forces
    // a derived type to override it.
    var isInterface = (type.Attributes & TypeAttributes.Interface) != 0;
    foreach (var methodHandle in type.GetMethods()) {
      var method = md.GetMethodDefinition(methodHandle);
      if (!IsVisible(method.Attributes & MethodAttributes.MemberAccessMask, sealedType))
        continue;

      var signature = method.DecodeSignature(signatures, null);
      yield return (
        methodHandle,
        $"M:{name}::{md.GetString(method.Name)}{(signature.GenericParameterCount > 0 ? "`" + signature.GenericParameterCount : "")}({string.Join(",", signature.ParameterTypes)}):{signature.ReturnType}",
        !isInterface && (method.Attributes & MethodAttributes.Abstract) != 0,
        IsTwin(md, method.GetCustomAttributes())
      );
    }

    foreach (var fieldHandle in type.GetFields()) {
      var field = md.GetFieldDefinition(fieldHandle);
      if ((field.Attributes & FieldAttributes.Literal) == 0 && IsVisible((MethodAttributes)(int)(field.Attributes & FieldAttributes.FieldAccessMask), sealedType))
        yield return (fieldHandle, $"F:{name}::{md.GetString(field.Name)}:{field.DecodeSignature(signatures, null)}", false, false);
    }
  }

  /// <summary>The members of visible types, as this check names them, and whether each is a twin.</summary>
  public static IEnumerable<(EntityHandle Handle, string Id, bool IsTwin)> Members(MetadataReader md) {
    var signatures = new SignatureFormatter();
    foreach (var handle in md.TypeDefinitions)
      if (IsVisible(md, md.GetTypeDefinition(handle)))
        foreach (var (member, id, _, isTwin) in Members(md, handle, SignatureFormatter.TypeName(md, handle), signatures))
          yield return (member, id, isTwin);
  }

  /// <summary>
  /// Whether a member carries <c>BackportsTwinAttribute</c>: a reachable twin Backports.SourceGenerators
  /// added for a member only the runtime assembly keeps. No earlier release has one.
  /// </summary>
  private static bool IsTwin(MetadataReader md, CustomAttributeHandleCollection attributes) {
    foreach (var handle in attributes) {
      var constructor = md.GetCustomAttribute(handle).Constructor;
      var type = constructor.Kind switch {
        HandleKind.MethodDefinition => md.GetTypeDefinition(md.GetMethodDefinition((MethodDefinitionHandle)constructor).GetDeclaringType()).Name,
        HandleKind.MemberReference when md.GetMemberReference((MemberReferenceHandle)constructor).Parent.Kind == HandleKind.TypeReference
          => md.GetTypeReference((TypeReferenceHandle)md.GetMemberReference((MemberReferenceHandle)constructor).Parent).Name,
        _ => default
      };
      if (!type.IsNil && md.GetString(type) == "BackportsTwinAttribute")
        return true;
    }

    return false;
  }

  public bool IsTwin(string member) => this._twins.Contains(member);

  /// <summary>The members of <paramref name="type"/> when every one is a twin, else <see langword="null"/>.</summary>
  public IReadOnlyCollection<string>? TwinsOnly(string type)
    => this._members.TryGetValue(type, out var members) && members.Count > 0 && members.All(this._twins.Contains) ? members : null;

  /// <summary>Whether <paramref name="member"/> is an abstract class member here: one a derived type must override.</summary>
  public bool IsAbstract(string member) => this._abstract.Contains(member);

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

  /// <summary>Whether this surface has <paramref name="member"/>, as <see cref="MissingIn"/> names it.</summary>
  public bool Has(string member) {
    var separator = member.IndexOf("::", StringComparison.Ordinal);
    return separator > 2 && this._members.TryGetValue(member[2..separator], out var members) && members.Contains(member);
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

  public static bool IsVisible(MetadataReader md, TypeDefinition type) {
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
