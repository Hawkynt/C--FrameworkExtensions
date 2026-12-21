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
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Backports.SourceGenerators;

/// <summary>
/// Reachable twins of the members only the runtime assembly keeps.
/// </summary>
/// <remarks>
/// <para>
/// A polyfill may declare a member the framework's own type lacks on a framework where a newer asset
/// forwards the polyfilled type to it. Backports.CompatibilityCheck lists such members in
/// <c>BinaryCompatibility.Legacy.txt</c> and leaves them out of the reference surface, so a library
/// compiled now cannot bind to them; the runtime assembly keeps them for libraries built against an
/// earlier release.
/// </para>
/// <para>
/// Where this build defines the polyfilled type, each of those members gets a twin: a C# 14 extension
/// member of the same name and shape in <c>&lt;Type&gt;Polyfills</c> (instance and static methods,
/// properties, indexers, operators, and a property for a field) that calls the member. Code written
/// against the type compiles unchanged and binds to the twin - a class of Backports' own, which every
/// newer asset keeps. Where a referenced type defines the member, the twin is kept as the hidden static
/// method the compiler lowers it to, calling the framework's member. A constructor or a conversion
/// operator cannot have a twin; leaving it out of the reference surface turns the runtime failure into
/// a compile error.
/// </para>
/// </remarks>
public sealed partial class BinaryCompatibilityGenerator {

  private const string _LEGACY_FILE = "BinaryCompatibility.Legacy.txt";

  private static IEnumerable<string> _ParseLegacy(string text) {
    foreach (var raw in text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)) {
      var hash = raw.IndexOf('#');
      var line = (hash < 0 ? raw : raw.Substring(0, hash)).Trim();
      if (line.Length > 0)
        yield return line;
    }
  }

  /// <summary>One compilation unit per type that has legacy members: its twins, and whether they are what libraries compile against.</summary>
  private static IEnumerable<(CompilationUnitSyntax Unit, bool IsReachable)> _Twins(CSharpCompilation compilation, HashSet<string> legacy, _ExtensionHosts hosts, ISet<string> notes, CSharpParseOptions parseOptions) {
    // Twin entries name twins a newer asset cannot keep: those stay lowered and hidden, out of reach.
    var stripped = new HashSet<string>(legacy.Where(static e => e.EndsWith(_TWIN_TAG, StringComparison.Ordinal)).Select(static e => e.Substring(0, e.Length - _TWIN_TAG.Length)), StringComparer.Ordinal);
    legacy = new HashSet<string>(legacy.Where(static e => !e.EndsWith(_TWIN_TAG, StringComparison.Ordinal)), StringComparer.Ordinal);

    var types = new SortedSet<string>(StringComparer.Ordinal);
    foreach (var id in legacy) {
      var separator = id.IndexOf("::", StringComparison.Ordinal);
      if (separator > 2)
        types.Add(id.Substring(2, separator - 2));
    }

    var extended = _ExtensionShapes(compilation);

    foreach (var typeName in types) {
      var metadataName = typeName.Replace('/', '+');
      var type = compilation.Assembly.GetTypeByMetadataName(metadataName);
      var isReachable = type != null;
      type ??= _FindReferencedType(compilation, metadataName);
      if (type == null || type.TypeKind == TypeKind.Error)
        continue;

      var host = _HostName(type);
      var ns = type.ContainingNamespace is { IsGlobalNamespace: false } containing ? containing.ToDisplayString() : null;

      // A twin is public API: a protected member keeps none.
      var definitions = new HashSet<ISymbol>(type.GetMembers().Where(m => m.DeclaredAccessibility == Accessibility.Public && legacy.Contains(_Id(m))), SymbolEqualityComparer.Default);
      if (isReachable && definitions.Count == 0)
        continue;

      // Blocks of one class that extend the same type alike must name their type parameters alike and
      // share the nullable annotation context (CS9329): the twins follow an existing block of the class.
      var view = type;
      IReadOnlyList<ITypeParameterSymbol> typeParameters = type.TypeParameters;
      bool? annotations = null;
      var declared = new HashSet<string>(StringComparer.Ordinal);
      var matched = false;
      if (type.ContainingType == null && compilation.GetTypeByMetadataName((ns == null ? string.Empty : ns + ".") + host) is { } existing)
        foreach (var other in existing.GetTypeMembers()) {
          if (!other.IsExtension || other.ExtensionParameter?.Type is not INamedTypeSymbol receiver || !SymbolEqualityComparer.Default.Equals(receiver.OriginalDefinition, type))
            continue;

          if (matched)
            continue;

          matched = true;
          if (other.DeclaringSyntaxReferences.FirstOrDefault() is { } reference)
            annotations = (compilation.GetSemanticModel(reference.SyntaxTree).GetNullableContext(reference.Span.Start) & NullableContext.AnnotationsEnabled) != 0;

          if (other.TypeParameters.Length > 0 && other.TypeParameters.Length == type.TypeParameters.Length && Enumerable.SequenceEqual<ISymbol>(receiver.TypeArguments, other.TypeParameters, SymbolEqualityComparer.Default)) {
            view = type.Construct(other.TypeParameters.Cast<ITypeSymbol>().ToArray());
            typeParameters = other.TypeParameters;
          }
        }

      // What an extension member of any class already declares for the type is its own (hand-written) twin.
      if (extended.TryGetValue(type, out var shapes))
        declared.UnionWith(shapes);

      var nullable = annotations == false ? "#nullable disable\n" : annotations == true ? "#nullable enable\n" : string.Empty;
      var hostName = (ns == null ? string.Empty : ns + ".") + host;
      ClassDeclarationSyntax? declaration;
      if (isReachable) {
        var members = view.GetMembers().Where(m => definitions.Contains(m.OriginalDefinition) && !declared.Contains(_Shape(m))).ToList();
        var kept = members.Where(m => !stripped.Contains(_TwinId(_Id(m.OriginalDefinition), m.IsStatic, hostName))).ToList();
        var lowered = members.Except(kept, SymbolEqualityComparer.Default).Select(static m => _Id(m.OriginalDefinition)).ToList();
        var text = _TwinBlock(view, typeParameters, kept, notes) + _HiddenTwins(type, lowered, declared, notes);
        declaration = _TwinClass(host, nullable, text.Length == 0 ? null : text, parseOptions);
      } else
        declaration = _TwinClass(host, nullable, _HiddenTwins(type, legacy.Where(id => id.StartsWith("M:" + typeName + "::", StringComparison.Ordinal) || id.StartsWith("F:" + typeName + "::", StringComparison.Ordinal)), declared, notes), parseOptions);

      if (declaration == null)
        continue;

      var unit = SyntaxFactory.CompilationUnit().WithMembers(SyntaxFactory.SingletonList<MemberDeclarationSyntax>(
        ns == null ? declaration : SyntaxFactory.NamespaceDeclaration(SyntaxFactory.ParseName(ns)).WithMembers(SyntaxFactory.SingletonList<MemberDeclarationSyntax>(declaration))
      ));

      yield return (unit.NormalizeWhitespace(), isReachable);
    }
  }

  private const string _TWIN_TAG = "\ttwin";

  private static ClassDeclarationSyntax? _TwinClass(string host, string nullable, string? members, CSharpParseOptions parseOptions)
    => members == null
      ? null
      : (ClassDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration("public static unsafe partial class " + host + " {\n" + nullable + members + "}\n", options: parseOptions)!;

  /// <summary>The shapes of the extension members each type has in this compilation, by the type extended.</summary>
  private static Dictionary<INamedTypeSymbol, HashSet<string>> _ExtensionShapes(CSharpCompilation compilation) {
    var result = new Dictionary<INamedTypeSymbol, HashSet<string>>(SymbolEqualityComparer.Default);
    var pending = new Stack<INamespaceOrTypeSymbol>();
    pending.Push(compilation.Assembly.GlobalNamespace);
    while (pending.Count > 0) {
      var current = pending.Pop();
      if (current is INamespaceSymbol ns)
        foreach (var inner in ns.GetNamespaceMembers())
          pending.Push(inner);

      foreach (var type in current.GetTypeMembers()) {
        if (!type.IsStatic)
          continue;

        foreach (var block in type.GetTypeMembers())
          if (block.IsExtension && block.ExtensionParameter?.Type is INamedTypeSymbol receiver) {
            if (!result.TryGetValue(receiver.OriginalDefinition, out var shapes))
              result[receiver.OriginalDefinition] = shapes = new HashSet<string>(StringComparer.Ordinal);

            foreach (var member in block.GetMembers())
              shapes.Add(_Shape(member));
          }
      }
    }

    return result;
  }

  /// <summary>
  /// The name Backports.CompatibilityCheck gives the twin of a legacy member, as the compiler lowers it:
  /// in <paramref name="host"/>, the extended type's type parameters ahead of the member's own, the
  /// receiver first for an instance member, <c>get_</c> for a field.
  /// </summary>
  private static string _TwinId(string id, bool isStatic, string host) {
    if (!_TryParseId(id, out var parsed))
      return string.Empty;

    var separator = id.IndexOf("::", StringComparison.Ordinal);
    var typeName = id.Substring(2, separator - 2);
    var arity = 0;
    foreach (var part in typeName.Split('/'))
      if (part.IndexOf('`') is var tick and >= 0)
        arity += int.Parse(part.Substring(tick + 1), System.Globalization.CultureInfo.InvariantCulture);

    string Shift(string type) {
      var methodShifted = System.Text.RegularExpressions.Regex.Replace(type, @"!!(\d+)", m => "\u0001" + (arity + int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture)));
      return System.Text.RegularExpressions.Regex.Replace(methodShifted, @"!(\d+)", "!!$1").Replace("\u0001", "!!");
    }

    var parameters = parsed.Parameters.Select(Shift).ToList();
    if (!isStatic)
      parameters.Insert(0, typeName + (arity == 0 ? string.Empty : "<" + string.Join(",", Enumerable.Range(0, arity).Select(static i => "!!" + i)) + ">"));

    var total = arity + parsed.Arity;
    var name = id.StartsWith("F:", StringComparison.Ordinal) ? "get_" + parsed.Name : parsed.Name;
    return "M:" + host + "::" + name + (total > 0 ? "`" + total : string.Empty) + "(" + string.Join(",", parameters) + "):" + Shift(parsed.ReturnType);
  }

  /// <summary>
  /// Name, staticness and parameter count of a member as its twin declares it - what makes a hand-written
  /// extension member and a twin the same member.
  /// </summary>
  private static string _Shape(ISymbol member) => member switch {
    IMethodSymbol { AssociatedSymbol: IPropertySymbol property } => _Shape(property),
    IMethodSymbol method => (method.IsStatic ? "static " : string.Empty) + method.Name + "/" + method.Parameters.Length,
    IPropertySymbol property => (property.IsStatic ? "static " : string.Empty) + (property.IsIndexer ? "this[]/" + property.Parameters.Length : property.Name),
    IFieldSymbol field => (field.IsStatic ? "static " : string.Empty) + field.Name,
    _ => member.Name
  };

  /// <summary>The class the twins of <paramref name="type"/>'s members live in: <c>&lt;Type&gt;Polyfills</c>, outer type names first for a nested type.</summary>
  private static string _HostName(INamedTypeSymbol type) {
    var name = new StringBuilder();
    for (var current = type; current != null; current = current.ContainingType)
      name.Insert(0, current.Name);

    return name.Append("Polyfills").ToString();
  }

  private static readonly SymbolDisplayFormat _typeFormat = SymbolDisplayFormat.FullyQualifiedFormat
    .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier)
    .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.UseSpecialTypes);

  private static string _Display(ITypeSymbol type) => type.ToDisplayString(_typeFormat);

  private const string _INLINE = "[global::System.Runtime.CompilerServices.MethodImpl((global::System.Runtime.CompilerServices.MethodImplOptions)256)]\n" + _TWIN;

  /// <summary>Marks a twin, for Backports.CompatibilityCheck: one a newer asset cannot keep leaves the reference surface.</summary>
  private const string _TWIN = "[global::System.Runtime.CompilerServices.BackportsTwin]\n";

  private const string _TWIN_ATTRIBUTE = """
    namespace System.Runtime.CompilerServices {
      [global::System.AttributeUsage(global::System.AttributeTargets.Method)]
      internal sealed class BackportsTwinAttribute : global::System.Attribute { }
    }
    """;

  /// <summary>The extension blocks holding the twins of <paramref name="members"/>, or <see langword="null"/> when none can have one.</summary>
  private static string? _TwinBlock(INamedTypeSymbol type, IReadOnlyList<ITypeParameterSymbol> ownTypeParameters, List<ISymbol> members, ISet<string> notes) {
    var typeParameters = new List<ITypeParameterSymbol>(ownTypeParameters);
    for (var current = type.ContainingType; current != null; current = current.ContainingType)
      typeParameters.InsertRange(0, current.TypeParameters);

    var receiverType = _Display(type);
    var generics = typeParameters.Count == 0 ? string.Empty : "<" + string.Join(", ", typeParameters.Select(static t => t.Name)) + ">";
    var constraints = _Constraints(typeParameters);
    var isStruct = type.IsValueType;

    var instance = new StringBuilder();
    var statics = new StringBuilder();
    var properties = new HashSet<IPropertySymbol>(SymbolEqualityComparer.Default);

    foreach (var member in members)
      switch (member) {
        case IMethodSymbol { MethodKind: MethodKind.PropertyGet or MethodKind.PropertySet, AssociatedSymbol: IPropertySymbol property }: {
          if (!properties.Add(property))
            break;

          var getter = property.GetMethod is { } get && members.Contains(get, SymbolEqualityComparer.Default);
          var setter = property.SetMethod is { } set && members.Contains(set, SymbolEqualityComparer.Default) && !set.IsInitOnly && (property.IsStatic || !isStruct);
          if (!getter && !setter) {
            notes.Add($"twin {type.ToDisplayString()}.{property.Name}: a setter of a struct has no twin");
            break;
          }

          var target = property.IsStatic ? receiverType : "@this";
          var access = property.IsIndexer
            ? target + "[" + string.Join(", ", property.Parameters.Select(_Argument)) + "]"
            : target + "." + property.Name;
          var signature = property.IsIndexer ? "this[" + string.Join(", ", property.Parameters.Select(_Parameter)) + "]" : property.Name;
          var text = "public " + (property.IsStatic ? "static " : string.Empty) + _RefPrefix(property.RefKind) + _Display(property.Type) + " " + signature + " { "
                     + (getter ? _TWIN + "get => " + _RefBody(property.RefKind) + access + "; " : string.Empty)
                     + (setter ? _TWIN + "set => " + access + " = value; " : string.Empty)
                     + "}\n";
          (property.IsStatic ? statics : instance).Append(text);
          break;
        }

        case IMethodSymbol { MethodKind: MethodKind.Ordinary } method: {
          var target = method.IsStatic ? receiverType : "@this";
          var methodGenerics = method.TypeParameters.Length == 0 ? string.Empty : "<" + string.Join(", ", method.TypeParameters.Select(static t => t.Name)) + ">";
          var call = target + "." + method.Name + methodGenerics + "(" + string.Join(", ", method.Parameters.Select(_Argument)) + ")";
          var text = _INLINE + "public " + (method.IsStatic ? "static " : string.Empty) + _RefPrefix(method.RefKind) + (method.ReturnsVoid ? "void" : _Display(method.ReturnType)) + " "
                     + method.Name + methodGenerics + "(" + string.Join(", ", method.Parameters.Select(_Parameter)) + ")"
                     + _Constraints(method.TypeParameters)
                     + " => " + _RefBody(method.RefKind) + call + ";\n";
          (method.IsStatic ? statics : instance).Append(text);
          break;
        }

        case IMethodSymbol { MethodKind: MethodKind.UserDefinedOperator } op when _OperatorToken(op.Name) is { } token: {
          var operands = op.Parameters.Select(static p => "@" + p.Name).ToList();
          var expression = operands.Count == 2 ? operands[0] + " " + token + " " + operands[1] : token + operands[0];
          if (op.Name.StartsWith("op_Checked", StringComparison.Ordinal))
            expression = "checked(" + expression + ")";

          statics.Append(_INLINE + "public static " + _Display(op.ReturnType) + " operator "
                         + (op.Name.StartsWith("op_Checked", StringComparison.Ordinal) ? "checked " : string.Empty) + token
                         + "(" + string.Join(", ", op.Parameters.Select(_Parameter)) + ") => " + expression + ";\n");
          break;
        }

        case IFieldSymbol field: {
          var target = field.IsStatic ? receiverType : "@this";
          // Read-only: a newer asset's twin reads whatever the framework's type has in its place.
          var text = "public " + (field.IsStatic ? "static " : string.Empty) + _Display(field.Type) + " " + field.Name + " { " + _TWIN + "get => " + target + "." + field.Name + "; }\n";
          (field.IsStatic ? statics : instance).Append(text);
          break;
        }

        default:
          notes.Add($"twin {member.ToDisplayString()}: a {(member as IMethodSymbol)?.MethodKind.ToString() ?? member.Kind.ToString()} has no extension form");
          break;
      }

    if (instance.Length == 0 && statics.Length == 0)
      return null;

    var result = new StringBuilder();
    if (statics.Length > 0)
      result.Append("extension").Append(generics).Append('(').Append(receiverType).Append(')').Append(constraints).Append(" {\n").Append(statics).Append("}\n");

    if (instance.Length > 0)
      result.Append("extension").Append(generics).Append('(').Append(receiverType).Append(" @this)").Append(constraints).Append(" {\n").Append(instance).Append("}\n");

    return result.ToString();
  }

  private static string _RefPrefix(RefKind kind) => kind switch {
    RefKind.Ref => "ref ",
    RefKind.RefReadOnly => "ref readonly ",
    _ => string.Empty
  };

  private static string _RefBody(RefKind kind) => kind is RefKind.Ref or RefKind.RefReadOnly ? "ref " : string.Empty;

  private static string? _OperatorToken(string name) => name switch {
    "op_Addition" or "op_CheckedAddition" or "op_UnaryPlus" => "+",
    "op_Subtraction" or "op_CheckedSubtraction" or "op_UnaryNegation" or "op_CheckedUnaryNegation" => "-",
    "op_Multiply" or "op_CheckedMultiply" => "*",
    "op_Division" or "op_CheckedDivision" => "/",
    "op_Modulus" => "%",
    "op_BitwiseAnd" => "&",
    "op_BitwiseOr" => "|",
    "op_ExclusiveOr" => "^",
    "op_LeftShift" => "<<",
    "op_RightShift" => ">>",
    "op_UnsignedRightShift" => ">>>",
    "op_Equality" => "==",
    "op_Inequality" => "!=",
    "op_LessThan" => "<",
    "op_GreaterThan" => ">",
    "op_LessThanOrEqual" => "<=",
    "op_GreaterThanOrEqual" => ">=",
    "op_LogicalNot" => "!",
    "op_OnesComplement" => "~",
    "op_Increment" or "op_CheckedIncrement" => "++",
    "op_Decrement" or "op_CheckedDecrement" => "--",
    _ => null
  };

  private static string _Parameter(IParameterSymbol parameter) {
    var text = new StringBuilder();
    foreach (var attribute in parameter.GetAttributes())
      if (attribute.AttributeClass is { } attributeClass && attributeClass.Name.StartsWith("Caller", StringComparison.Ordinal))
        text.Append('[').Append(attributeClass.ToDisplayString(_typeFormat))
          .Append(attribute.ConstructorArguments.Length == 0 ? string.Empty : "(" + string.Join(", ", attribute.ConstructorArguments.Select(static a => a.ToCSharpString())) + ")")
          .Append("] ");

    // Only what was spelled out: out parameters and params spans are scoped anyway.
    if (parameter.ScopedKind != ScopedKind.None && parameter.RefKind != RefKind.Out && !parameter.IsParams && (parameter.Type.IsRefLikeType || parameter.RefKind != RefKind.None))
      text.Append("scoped ");

    if (parameter.IsParams)
      text.Append("params ");

    text.Append(parameter.RefKind switch {
      RefKind.Ref => "ref ",
      RefKind.Out => "out ",
      RefKind.In => "in ",
      RefKind.RefReadOnlyParameter => "ref readonly ",
      _ => string.Empty
    });

    text.Append(_Display(parameter.Type)).Append(" @").Append(parameter.Name);
    if (parameter.HasExplicitDefaultValue)
      text.Append(" = ").Append(_Default(parameter.Type, parameter.ExplicitDefaultValue));

    return text.ToString();
  }

  private static string _Default(ITypeSymbol type, object? value) => value switch {
    null => "default",
    string s => SymbolDisplay.FormatLiteral(s, quote: true),
    char c => SymbolDisplay.FormatLiteral(c, quote: true),
    bool b => b ? "true" : "false",
    _ => "(" + _Display(type) + ")(" + SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false) + ")"
  };

  private static string _Argument(IParameterSymbol parameter) => parameter.RefKind switch {
    RefKind.Ref => "ref @",
    RefKind.Out => "out @",
    RefKind.In or RefKind.RefReadOnlyParameter => "in @",
    _ => "@"
  } + parameter.Name;

  private static string _Constraints(IEnumerable<ITypeParameterSymbol> typeParameters) {
    var text = new StringBuilder();
    foreach (var parameter in typeParameters) {
      var parts = new List<string>();
      if (parameter.HasUnmanagedTypeConstraint)
        parts.Add("unmanaged");
      else if (parameter.HasValueTypeConstraint)
        parts.Add("struct");
      else if (parameter.HasReferenceTypeConstraint)
        parts.Add(parameter.ReferenceTypeConstraintNullableAnnotation == NullableAnnotation.Annotated ? "class?" : "class");
      else if (parameter.HasNotNullConstraint)
        parts.Add("notnull");

      parts.AddRange(parameter.ConstraintTypes.Select(_Display));
      if (parameter.HasConstructorConstraint && !parameter.HasValueTypeConstraint && !parameter.HasUnmanagedTypeConstraint)
        parts.Add("new()");

      if (parameter.AllowsRefLikeType)
        parts.Add("allows ref struct");

      if (parts.Count > 0)
        text.Append(" where ").Append(parameter.Name).Append(" : ").Append(string.Join(", ", parts));
    }

    return text.ToString();
  }

  #region Hidden twins where the framework's own type has the member

  /// <summary>
  /// On a framework whose own type stands in for the polyfill, the twins an older asset has - as the
  /// hidden static methods the compiler lowers them to - calling what the framework's type has in place
  /// of each member. Built from the legacy entries themselves, so they match what the older asset
  /// declared even where the framework spells the member differently (a property for a field).
  /// </summary>
  private static string? _HiddenTwins(INamedTypeSymbol type, IEnumerable<string> ids, HashSet<string> declared, ISet<string> notes) {
    var typeParameters = new List<ITypeParameterSymbol>();
    for (var current = type; current != null; current = current.ContainingType)
      typeParameters.InsertRange(0, current.TypeParameters);

    var receiver = _Display(type);
    var result = new StringBuilder();
    foreach (var id in ids) {
      if (!_TryParseId(id, out var parsed))
        continue;

      var (name, arity, parameters, returnType) = parsed;
      if (name is ".ctor" or ".cctor" or "op_Implicit" or "op_Explicit" or "op_True" or "op_False")
        continue;

      // What the framework's type has in place of the member, and whether that is static.
      ISymbol? target;
      var isField = id.StartsWith("F:", StringComparison.Ordinal);
      var accessor = !isField && (name.StartsWith("get_", StringComparison.Ordinal) || name.StartsWith("set_", StringComparison.Ordinal));
      var isSetter = accessor && name.StartsWith("set_", StringComparison.Ordinal);
      var propertyName = isField ? name : accessor ? name.Substring(4) : null;
      var isOperator = name.StartsWith("op_", StringComparison.Ordinal);
      var indexArguments = accessor ? parameters.Count - (isSetter ? 1 : 0) : 0;
      // The very member where this type is the polyfill; otherwise what stands in its place.
      var exact = type.GetMembers().FirstOrDefault(m => _Id(m) == id);
      if (exact is IMethodSymbol { AssociatedSymbol: IPropertySymbol owner })
        target = owner;
      else if (exact != null)
        target = exact;
      else if (propertyName is "Item" && indexArguments > 0)
        target = type.GetMembers().OfType<IPropertySymbol>().FirstOrDefault(p => p.IsIndexer && p.Parameters.Length == indexArguments);
      else if (propertyName != null)
        target = type.GetMembers(propertyName).FirstOrDefault(m => m is IPropertySymbol { IsIndexer: false } or IFieldSymbol);
      else if (isOperator)
        target = type.GetMembers(name).OfType<IMethodSymbol>().FirstOrDefault(m => m.Parameters.Length == parameters.Count);
      else
        target = type.GetMembers(name).OfType<IMethodSymbol>().FirstOrDefault(m => m.Parameters.Length == parameters.Count && m.Arity == arity);

      if (target == null && !isOperator) {
        notes.Add($"twin {id}: the framework's {type.ToDisplayString()} has nothing in its place");
        continue;
      }

      var isStatic = isOperator || target!.IsStatic;
      var targetMethod = target as IMethodSymbol;
      var methodTypeParameters = Enumerable.Range(0, arity).Select(i => targetMethod != null && i < targetMethod.TypeParameters.Length ? targetMethod.TypeParameters[i].Name : "TTwin" + i).ToList();
      var names = typeParameters.Select(static t => t.Name).ToList();
      string? Map(string idType) => _CSharpType(idType, names, methodTypeParameters);

      var shape = (isStatic ? "static " : string.Empty) + (propertyName is "Item" && indexArguments > 0 ? "this[]/" + indexArguments : propertyName ?? name + "/" + parameters.Count);
      if (declared.Contains(shape))
        continue;

      var csReturn = Map(returnType);
      if (csReturn != null && csReturn.StartsWith("ref ", StringComparison.Ordinal) && ((target as IMethodSymbol)?.RefKind == RefKind.RefReadOnly || (target as IPropertySymbol)?.RefKind == RefKind.RefReadOnly))
        csReturn = "ref readonly " + csReturn.Substring(4);

      // The keyword of a by-reference parameter comes from the member it calls.
      var csParameters = parameters.Select(p => Map(p) is { } c && c.StartsWith("ref ", StringComparison.Ordinal) ? c.Substring(4) : Map(p)).ToList();
      if (csReturn == null || csParameters.Any(static p => p == null)) {
        notes.Add($"twin {id}: a type it names cannot be spelled here");
        continue;
      }

      var declarations = new List<string>();
      var arguments = new List<string>();
      for (var i = 0; i < parameters.Count; ++i) {
        var refKind = parameters[i].EndsWith("&", StringComparison.Ordinal) || parameters[i].Contains("& mod")
          ? targetMethod != null && i < targetMethod.Parameters.Length ? targetMethod.Parameters[i].RefKind : RefKind.Ref
          : RefKind.None;
        var keyword = refKind switch { RefKind.Out => "out ", RefKind.In or RefKind.RefReadOnlyParameter => "in ", RefKind.None => string.Empty, _ => "ref " };
        var parameterName = isSetter && i == parameters.Count - 1 ? "value" : "p" + i;
        declarations.Add(keyword + csParameters[i] + " " + parameterName);
        arguments.Add(keyword + parameterName);
      }

      var on = isStatic ? receiver : "@this";
      var refReturn = csReturn.StartsWith("ref ", StringComparison.Ordinal) ? "ref " : string.Empty;
      string body;
      if (isOperator) {
        var token = _OperatorToken(name);
        if (token == null)
          continue;

        body = arguments.Count == 2 ? arguments[0] + " " + token + " " + arguments[1] : token + arguments[0];
        if (name.StartsWith("op_Checked", StringComparison.Ordinal))
          body = "checked(" + body + ")";
      } else if (propertyName != null) {
        var access = propertyName is "Item" && indexArguments > 0 ? on + "[" + string.Join(", ", arguments.Take(indexArguments)) + "]" : on + "." + propertyName;
        body = isSetter ? access + " = value" : refReturn + access;
      } else
        body = refReturn + on + "." + name + (arity > 0 ? "<" + string.Join(", ", methodTypeParameters) + ">" : string.Empty) + "(" + string.Join(", ", arguments) + ")";

      if (!isStatic)
        declarations.Insert(0, receiver + " @this");

      var allTypeParameters = names.Concat(methodTypeParameters).ToList();
      var constraints = _Constraints(typeParameters) + (targetMethod != null && targetMethod.Arity == arity ? _Constraints(targetMethod.TypeParameters) : string.Empty);
      result.Append("[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]\n").Append(_TWIN)
        .Append("public static ").Append(csReturn).Append(' ').Append(isField ? "get_" + name : name)
        .Append(allTypeParameters.Count == 0 ? string.Empty : "<" + string.Join(", ", allTypeParameters) + ">")
        .Append('(').Append(string.Join(", ", declarations)).Append(')').Append(constraints)
        .Append(" => ").Append(body).Append(";\n");
    }

    return result.Length == 0 ? null : result.ToString();
  }

  /// <summary>A legacy entry taken apart: member name, generic arity, parameter and return types as the check spells them.</summary>
  private static bool _TryParseId(string id, out (string Name, int Arity, List<string> Parameters, string ReturnType) parsed) {
    parsed = default;
    var separator = id.IndexOf("::", StringComparison.Ordinal);
    if (separator < 0)
      return false;

    var rest = id.Substring(separator + 2);
    if (id.StartsWith("F:", StringComparison.Ordinal)) {
      var colon = rest.IndexOf(':');
      if (colon < 0)
        return false;

      parsed = (rest.Substring(0, colon), 0, [], rest.Substring(colon + 1));
      return true;
    }

    var open = rest.IndexOf('(');
    var close = rest.LastIndexOf("):", StringComparison.Ordinal);
    if (open < 0 || close < open)
      return false;

    var head = rest.Substring(0, open);
    var arity = 0;
    var tick = head.IndexOf('`');
    if (tick >= 0) {
      arity = int.Parse(head.Substring(tick + 1), System.Globalization.CultureInfo.InvariantCulture);
      head = head.Substring(0, tick);
    }

    parsed = (head, arity, _SplitTopLevel(rest.Substring(open + 1, close - open - 1)), rest.Substring(close + 2));
    return true;
  }

  private static List<string> _SplitTopLevel(string list) {
    var result = new List<string>();
    if (list.Length == 0)
      return result;

    var depth = 0;
    var start = 0;
    for (var i = 0; i < list.Length; ++i)
      switch (list[i]) {
        case '<' or '(':
          ++depth;
          break;
        case '>' or ')':
          --depth;
          break;
        case ',' when depth == 0:
          result.Add(list.Substring(start, i - start));
          start = i + 1;
          break;
      }

    result.Add(list.Substring(start));
    return result;
  }

  /// <summary>A type as the check spells it, in C#; <see langword="null"/> for one that cannot be.</summary>
  private static string? _CSharpType(string id, IReadOnlyList<string> typeParameters, IReadOnlyList<string> methodTypeParameters) {
    id = id.Trim();

    // Custom modifiers do not change what C# calls the type.
    var modifier = id.IndexOf(" mod", StringComparison.Ordinal);
    if (modifier >= 0)
      id = id.Substring(0, modifier);

    if (id.EndsWith("&", StringComparison.Ordinal))
      return _CSharpType(id.Substring(0, id.Length - 1), typeParameters, methodTypeParameters) is { } byRef ? "ref " + byRef : null;

    if (id.EndsWith("*", StringComparison.Ordinal))
      return _CSharpType(id.Substring(0, id.Length - 1), typeParameters, methodTypeParameters) is { } pointed ? pointed + "*" : null;

    if (id.EndsWith("]", StringComparison.Ordinal)) {
      var bracket = id.LastIndexOf('[');
      return _CSharpType(id.Substring(0, bracket), typeParameters, methodTypeParameters) is { } element ? element + id.Substring(bracket) : null;
    }

    if (id.StartsWith("!!", StringComparison.Ordinal))
      return int.TryParse(id.Substring(2), out var m) && m < methodTypeParameters.Count ? methodTypeParameters[m] : null;

    if (id.StartsWith("!", StringComparison.Ordinal))
      return int.TryParse(id.Substring(1), out var t) && t < typeParameters.Count ? typeParameters[t] : null;

    switch (id) {
      case "Void": return "void";
      case "Boolean": return "bool";
      case "Char": return "char";
      case "SByte": return "sbyte";
      case "Byte": return "byte";
      case "Int16": return "short";
      case "UInt16": return "ushort";
      case "Int32": return "int";
      case "UInt32": return "uint";
      case "Int64": return "long";
      case "UInt64": return "ulong";
      case "Single": return "float";
      case "Double": return "double";
      case "String": return "string";
      case "Object": return "object";
      case "IntPtr": return "nint";
      case "UIntPtr": return "nuint";
      case "TypedReference": return "global::System.TypedReference";
    }

    if (id.StartsWith("method ", StringComparison.Ordinal))
      return null;

    var arguments = new List<string>();
    var lt = id.IndexOf('<');
    var name = id;
    if (lt >= 0) {
      foreach (var argument in _SplitTopLevel(id.Substring(lt + 1, id.Length - lt - 2)))
        if (_CSharpType(argument, typeParameters, methodTypeParameters) is { } converted)
          arguments.Add(converted);
        else
          return null;

      name = id.Substring(0, lt);
    }

    // Each nested part takes as many of the type arguments as its own arity says.
    var text = new StringBuilder("global::");
    var used = 0;
    var parts = name.Split('/');
    for (var i = 0; i < parts.Length; ++i) {
      var part = parts[i];
      var tick = part.IndexOf('`');
      var own = tick < 0 ? 0 : int.Parse(part.Substring(tick + 1), System.Globalization.CultureInfo.InvariantCulture);
      if (i > 0)
        text.Append('.');

      text.Append(tick < 0 ? part : part.Substring(0, tick));
      if (own > 0) {
        if (used + own > arguments.Count)
          return null;

        text.Append('<').Append(string.Join(", ", arguments.Skip(used).Take(own))).Append('>');
        used += own;
      }
    }

    return text.ToString();
  }

  #endregion

  #region Member names as Backports.CompatibilityCheck spells them

  /// <summary>The member as Backports.CompatibilityCheck names it, or the empty string for one it does not check.</summary>
  private static string _Id(ISymbol member) => member switch {
    IMethodSymbol method => "M:" + _MetadataTypeName(method.ContainingType) + "::" + method.MetadataName
                            + (method.Arity > 0 ? "`" + method.Arity : string.Empty)
                            + "(" + string.Join(",", method.Parameters.Select(static p => _ParameterId(p))) + "):"
                            + _ReturnId(method),
    IFieldSymbol { IsConst: false } field => "F:" + _MetadataTypeName(field.ContainingType) + "::" + field.MetadataName + ":" + _Modified(_TypeId(field.Type), field.CustomModifiers),
    _ => string.Empty
  };

  private static string _ParameterId(IParameterSymbol parameter) {
    var type = _Modified(_TypeId(parameter.Type), parameter.CustomModifiers);
    return parameter.RefKind == RefKind.None ? type : _Modified(type + "&", parameter.RefCustomModifiers);
  }

  private static string _ReturnId(IMethodSymbol method) {
    var type = _Modified(_TypeId(method.ReturnType), method.ReturnTypeCustomModifiers);
    return method.RefKind == RefKind.None ? type : _Modified(type + "&", method.RefCustomModifiers);
  }

  /// <summary>Custom modifiers as System.Reflection.Metadata decodes them: the innermost (last) first.</summary>
  private static string _Modified(string type, System.Collections.Immutable.ImmutableArray<CustomModifier> modifiers) {
    for (var i = modifiers.Length - 1; i >= 0; --i)
      type += (modifiers[i].IsOptional ? " modopt(" : " modreq(") + _MetadataTypeName((INamedTypeSymbol)modifiers[i].Modifier) + ")";

    return type;
  }

  private static string _MetadataTypeName(INamedTypeSymbol type) {
    type = type.OriginalDefinition;
    if (type.ContainingType != null)
      return _MetadataTypeName(type.ContainingType) + "/" + type.MetadataName;

    return type.ContainingNamespace is { IsGlobalNamespace: false } ns
      ? ns.ToDisplayString() + "." + type.MetadataName
      : type.MetadataName;
  }

  private static string _TypeId(ITypeSymbol type) {
    switch (type) {
      case ITypeParameterSymbol { TypeParameterKind: TypeParameterKind.Method } parameter:
        return "!!" + parameter.Ordinal;
      case ITypeParameterSymbol parameter: {
        var index = parameter.Ordinal;
        for (var outer = parameter.DeclaringType?.ContainingType; outer != null; outer = outer.ContainingType)
          index += outer.TypeParameters.Length;

        return "!" + index;
      }
      case IArrayTypeSymbol array:
        return _TypeId(array.ElementType) + (array.IsSZArray ? "[]" : "[" + new string(',', array.Rank - 1) + "]");
      case IPointerTypeSymbol pointer:
        return _TypeId(pointer.PointedAtType) + "*";
      case IFunctionPointerTypeSymbol function:
        return "method " + _ReturnId(function.Signature) + "*(" + string.Join(",", function.Signature.Parameters.Select(static p => _ParameterId(p))) + ")";
      case IDynamicTypeSymbol:
        return "Object";
      case INamedTypeSymbol named: {
        if (named.IsTupleType && named.TupleUnderlyingType is { } underlying)
          named = underlying;

        var primitive = named.SpecialType switch {
          SpecialType.System_Void => "Void",
          SpecialType.System_Boolean => "Boolean",
          SpecialType.System_Char => "Char",
          SpecialType.System_SByte => "SByte",
          SpecialType.System_Byte => "Byte",
          SpecialType.System_Int16 => "Int16",
          SpecialType.System_UInt16 => "UInt16",
          SpecialType.System_Int32 => "Int32",
          SpecialType.System_UInt32 => "UInt32",
          SpecialType.System_Int64 => "Int64",
          SpecialType.System_UInt64 => "UInt64",
          SpecialType.System_Single => "Single",
          SpecialType.System_Double => "Double",
          SpecialType.System_String => "String",
          SpecialType.System_Object => "Object",
          SpecialType.System_IntPtr => "IntPtr",
          SpecialType.System_UIntPtr => "UIntPtr",
          SpecialType.System_TypedReference => "TypedReference",
          _ => null
        };

        if (primitive != null)
          return primitive;

        var arguments = new List<ITypeSymbol>();
        for (var current = named; current != null; current = current.ContainingType)
          arguments.InsertRange(0, current.TypeArguments);

        var name = _MetadataTypeName(named);
        return arguments.Count == 0 ? name : name + "<" + string.Join(",", arguments.Select(_TypeId)) + ">";
      }
      default:
        return type.ToDisplayString();
    }
  }

  #endregion

}
