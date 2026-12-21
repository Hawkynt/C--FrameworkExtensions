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
using Microsoft.CodeAnalysis.Text;

namespace Backports.SourceGenerators;

/// <summary>
/// Keeps every Backports asset a binary superset of the assets for older frameworks.
/// </summary>
/// <remarks>
/// <para>
/// NuGet hands a consumer the Backports asset nearest to the consumer's own framework, while a library
/// the consumer references may have been compiled against an older asset. On a newer framework a
/// polyfill is compiled out (its <c>SUPPORTS_*</c> or <c>OFFICIAL_*</c> guard is set), so without help
/// the library's references to it no longer resolve: the compiler reports CS7069 for a polyfilled type
/// in the library's API, and the runtime throws <see cref="TypeLoadException"/> or
/// <see cref="MissingMethodException"/> for the polyfill classes it calls.
/// </para>
/// <para>
/// Backports.csproj hands the generator the <c>DefineConstants</c> of every older target framework this
/// one can stand in for. Each source file is read again with each of those symbol sets - exactly the
/// code that older asset contains - and for each type in it:
/// </para>
/// <list type="bullet">
///   <item>a type the framework or a referenced package now defines gets
///   <c>[assembly: TypeForwardedTo]</c>, so the old reference lands on the real type;</item>
///   <item>a type still defined here gets the missing members as another part, if it is partial;</item>
///   <item>any other type (a polyfill class or a helper only Backports has) is compiled again, hidden
///   from IntelliSense.</item>
/// </list>
/// <para>
/// C# 14 extension blocks are lowered to the plain static methods the compiler emits for them
/// (block type parameters first, the receiver first for instance members, <c>get_</c>/<c>set_</c> for
/// properties, <c>op_</c> for operators), so the signatures match what the older assets contain while
/// code compiled against this asset still binds to the framework's own members. A body that does not
/// compile here falls back to calling the framework member it stands for.
/// </para>
/// <para>
/// The generated code is then compiled on its own, round by round: what does not compile here goes
/// first, then the later of two copies of a member, then what only failed for using such a copy, and
/// last any revived type a name in the library's own code would bind to instead of what it binds to
/// now. What is left out is listed in <c>BinaryCompatibility.Report.g.cs</c>; after the build
/// Backports.CompatibilityCheck fails on any member an older asset has and a newer one lacks, unless
/// BinaryCompatibility.Exceptions.txt gives the reason it cannot exist.
/// </para>
/// </remarks>
[Generator(LanguageNames.CSharp)]
public sealed partial class BinaryCompatibilityGenerator : IIncrementalGenerator {

  private const string _ENABLE_PROPERTY = "build_property.BackportsBinaryCompatibility";
  private const string _SYMBOLS_FILE = "BackportsCompatibleSymbols.txt";
  private const int _MAX_PRUNING_ROUNDS = 48;

  public void Initialize(IncrementalGeneratorInitializationContext context) {
    var enabled = context.AnalyzerConfigOptionsProvider.Select(static (options, _) =>
      options.GlobalOptions.TryGetValue(_ENABLE_PROPERTY, out var value) && string.Equals(value, "true", StringComparison.OrdinalIgnoreCase)
    );

    // One line per older framework this one can stand in for: "tfm=SYMBOL;SYMBOL;...", the symbols
    // that framework's asset was compiled with.
    var symbolSets = context.AdditionalTextsProvider
      .Where(static text => string.Equals(System.IO.Path.GetFileName(text.Path), _SYMBOLS_FILE, StringComparison.OrdinalIgnoreCase))
      .Select(static (text, token) => _ParseSymbolSets(text.GetText(token)?.ToString() ?? string.Empty))
      .Collect();

    // The members only the runtime assembly keeps (see Backports.CompatibilityCheck), one per line.
    var legacy = context.AdditionalTextsProvider
      .Where(static text => string.Equals(System.IO.Path.GetFileName(text.Path), _LEGACY_FILE, StringComparison.OrdinalIgnoreCase))
      .Select(static (text, token) => _ParseLegacy(text.GetText(token)?.ToString() ?? string.Empty))
      .Collect();

    context.RegisterSourceOutput(context.CompilationProvider.Combine(enabled).Combine(symbolSets).Combine(legacy), static (production, input) => {
      if (input.Left.Left.Right && input.Left.Left.Left is CSharpCompilation compilation)
        Generate(production, compilation, input.Left.Right.SelectMany(static s => s).ToList(), new HashSet<string>(input.Right.SelectMany(static s => s), StringComparer.Ordinal));
    });
  }

  private static List<HashSet<string>> _ParseSymbolSets(string text) {
    var result = new List<HashSet<string>>();
    foreach (var line in text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)) {
      var separator = line.IndexOf('=');
      if (separator < 0)
        continue;

      result.Add(new HashSet<string>(line.Substring(separator + 1).Split([';', ',', ' ', '\t'], StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal));
    }

    return result;
  }

  private static void Generate(SourceProductionContext production, CSharpCompilation compilation, List<HashSet<string>> symbolSets, HashSet<string> legacy) {
    var forwards = new SortedSet<string>(StringComparer.Ordinal);
    var notes = new SortedSet<string>(StringComparer.Ordinal);
    var revived = new List<CompilationUnitSyntax>();
    var paths = new List<string>();
    var parseOptions = (CSharpParseOptions)compilation.SyntaxTrees.First().Options;

    _ExtensionHosts? hosts = null;
    foreach (var tree in compilation.SyntaxTrees) {
      production.CancellationToken.ThrowIfCancellationRequested();
      foreach (var root in _Revive(tree, symbolSets)) {
        hosts ??= new(compilation);
        var unit = _Rebuild(compilation, root, forwards, hosts, notes);
        if (unit == null)
          continue;

        revived.Add(unit);
        paths.Add(tree.FilePath);
      }
    }

    // The reachable twins of the members only the runtime assembly keeps - not hidden where they are
    // what a library compiles against.
    var reachable = new HashSet<int>();
    if (legacy.Count > 0) {
      reachable.Add(revived.Count);
      revived.Add(SyntaxFactory.ParseCompilationUnit(_TWIN_ATTRIBUTE, options: parseOptions));
      paths.Add("Twins.cs");
    }

    if (legacy.Count > 0)
      foreach (var (unit, isReachable) in _Twins(compilation, legacy, hosts ??= new(compilation), notes, parseOptions)) {
        if (isReachable)
          reachable.Add(revived.Count);

        revived.Add(unit);
        paths.Add("Twins.cs");
      }

    var dropped = new List<string>(notes);
    var trees = revived.Select((unit, i) => (SyntaxTree)CSharpSyntaxTree.Create(unit, parseOptions, $"BinaryCompatibility/{i:D4}.g.cs", Encoding.UTF8)).ToList();
    trees = _Prune(production, compilation, trees, paths, dropped);
    trees = _HideRevivedPartialTypes(compilation, trees, reachable);

    var kept = 0;
    for (var i = 0; i < trees.Count; ++i) {
      var root = (CompilationUnitSyntax)trees[i].GetRoot();
      if (!root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().Any() && !root.DescendantNodes().OfType<DelegateDeclarationSyntax>().Any())
        continue;

      // A twin class whose twins all failed to compile here would be an empty type no other asset has.
      if (paths[i] == "Twins.cs" && root.DescendantNodes().OfType<ClassDeclarationSyntax>().All(static c => c.Members.Count == 0 && !c.Identifier.ValueText.EndsWith("Attribute", StringComparison.Ordinal)))
        continue;

      kept += root.DescendantNodes().OfType<MemberDeclarationSyntax>().Count(m => m is not BaseNamespaceDeclarationSyntax);
      production.AddSource($"BinaryCompatibility.{i:D4}.{_FileStem(paths[i])}.g.cs", SourceText.From(_Header + root.ToFullString(), Encoding.UTF8));
    }

    var forwardSource = new StringBuilder(_Header);
    foreach (var type in forwards)
      forwardSource.Append("[assembly: global::System.Runtime.CompilerServices.TypeForwardedTo(typeof(").Append(type).AppendLine("))]");

    production.AddSource("BinaryCompatibility.TypeForwards.g.cs", SourceText.From(forwardSource.ToString(), Encoding.UTF8));

    var report = new StringBuilder("// <auto-generated/>\n");
    report.Append("// Binary compatibility for ").Append(compilation.AssemblyName).Append(": ")
      .Append(forwards.Count).Append(" type(s) forwarded, ")
      .Append(kept).Append(" member(s) kept, ")
      .Append(dropped.Count).AppendLine(" left out.");
    foreach (var line in dropped)
      report.Append("// left out: ").AppendLine(line.Replace('\r', ' ').Replace('\n', ' '));

    production.AddSource("BinaryCompatibility.Report.g.cs", SourceText.From(report.ToString(), Encoding.UTF8));
  }

  private const string _Header = "// <auto-generated/>\n#nullable enable\n#pragma warning disable\n";

  #region Reviving guarded files

  /// <summary>
  /// The file read again as each older framework compiled it, once for every distinct way its
  /// conditions come out there that differs from this build.
  /// </summary>
  /// <remarks>
  /// The symbol sets are the exact <c>DefineConstants</c> of the older assets, so what comes back is
  /// the very code those assets contain - including polyfills guarded member by member inside a class
  /// that is always compiled, and code that an older framework compiled differently rather than not at
  /// all. Newer frameworks come first, so where two of them produce the same member the closer one wins.
  /// </remarks>
  private static IEnumerable<CompilationUnitSyntax> _Revive(SyntaxTree tree, List<HashSet<string>> symbolSets) {
    var root = tree.GetRoot();
    if (!root.ContainsDirectives || symbolSets.Count == 0)
      yield break;

    var tested = new SortedSet<string>(StringComparer.Ordinal);
    for (var directive = root.GetFirstDirective(); directive != null; directive = directive.GetNextDirective()) {
      var condition = directive switch {
        IfDirectiveTriviaSyntax i => i.Condition,
        ElifDirectiveTriviaSyntax e => e.Condition,
        _ => null
      };

      if (condition != null)
        foreach (var identifier in condition.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>())
          tested.Add(identifier.Identifier.ValueText);
    }

    if (tested.Count == 0)
      yield break;

    var options = (CSharpParseOptions)tree.Options;
    var current = new HashSet<string>(options.PreprocessorSymbolNames, StringComparer.Ordinal);
    var seen = new HashSet<string>(StringComparer.Ordinal) { _Key(tested, current) };
    for (var i = symbolSets.Count - 1; i >= 0; --i) {
      var symbols = symbolSets[i];
      if (!seen.Add(_Key(tested, symbols)))
        continue;

      var reparsed = CSharpSyntaxTree.ParseText(tree.GetText(), options.WithPreprocessorSymbols(symbols), tree.FilePath);
      yield return (CompilationUnitSyntax)new _DirectiveStripper().Visit(reparsed.GetRoot());
    }

    static string _Key(SortedSet<string> tested, HashSet<string> symbols) => string.Join(";", tested.Where(symbols.Contains));
  }

  /// <summary>Drops preprocessor directives and the text they disabled, leaving the code that was active.</summary>
  private sealed class _DirectiveStripper() : CSharpSyntaxRewriter(visitIntoStructuredTrivia: false) {
    public override SyntaxTrivia VisitTrivia(SyntaxTrivia trivia) {
      if (trivia.IsDirective)
        return SyntaxFactory.EndOfLine("\n");

      return trivia.IsKind(SyntaxKind.DisabledTextTrivia) ? default : base.VisitTrivia(trivia);
    }
  }

  #endregion

  #region Rebuilding types

  private static CompilationUnitSyntax? _Rebuild(CSharpCompilation compilation, CompilationUnitSyntax root, ISet<string> forwards, _ExtensionHosts hosts, ISet<string> notes) {
    var members = _RebuildMembers(compilation, string.Empty, root.Members, forwards, hosts, notes);
    return members.Count == 0
      ? null
      : root.WithAttributeLists(default).WithMembers(SyntaxFactory.List(members));
  }

  private static List<MemberDeclarationSyntax> _RebuildMembers(CSharpCompilation compilation, string @namespace, SyntaxList<MemberDeclarationSyntax> members, ISet<string> forwards, _ExtensionHosts hosts, ISet<string> notes) {
    var result = new List<MemberDeclarationSyntax>();
    foreach (var member in members)
      switch (member) {
        case BaseNamespaceDeclarationSyntax ns: {
          var name = @namespace.Length == 0 ? ns.Name.ToString() : @namespace + "." + ns.Name;
          var inner = _RebuildMembers(compilation, name, ns.Members, forwards, hosts, notes);
          if (inner.Count > 0)
            result.Add(ns.WithMembers(SyntaxFactory.List(inner)));

          break;
        }
        case BaseTypeDeclarationSyntax or DelegateDeclarationSyntax: {
          var rebuilt = _RebuildType(compilation, @namespace, member, forwards, hosts, notes);
          if (rebuilt != null)
            result.Add(rebuilt);

          break;
        }
      }

    return result;
  }

  private static MemberDeclarationSyntax? _RebuildType(CSharpCompilation compilation, string @namespace, MemberDeclarationSyntax declaration, ISet<string> forwards, _ExtensionHosts hosts, ISet<string> notes) {
    var (name, arity) = declaration switch {
      TypeDeclarationSyntax t => (t.Identifier.ValueText, t.TypeParameterList?.Parameters.Count ?? 0),
      EnumDeclarationSyntax e => (e.Identifier.ValueText, 0),
      DelegateDeclarationSyntax d => (d.Identifier.ValueText, d.TypeParameterList?.Parameters.Count ?? 0),
      _ => (string.Empty, 0)
    };

    if (name.Length == 0)
      return null;

    var metadataName = (@namespace.Length == 0 ? string.Empty : @namespace + ".") + name + (arity > 0 ? "`" + arity : string.Empty);
    var isPublic = declaration.Modifiers.Any(SyntaxKind.PublicKeyword);

    // Still defined in this build: only a partial type can take the missing parts.
    if (compilation.Assembly.GetTypeByMetadataName(metadataName) != null)
      if (declaration is TypeDeclarationSyntax partial && partial.Modifiers.Any(SyntaxKind.PartialKeyword))
        return _Lower(partial, hideType: false, hosts);
      else {
        notes.Add($"type {metadataName}: not partial, so members older frameworks have cannot be added");
        return null;
      }

    // Now the framework's (or a referenced package's): send the old reference there.
    if (_FindReferencedType(compilation, metadataName) is { } external) {
      if (isPublic && external.DeclaredAccessibility == Accessibility.Public)
        forwards.Add(_TypeOf(@namespace, name, arity));

      return null;
    }

    // Only Backports has it: compile it again, out of sight.
    // A partial type is hidden once, on its first part, after pruning: every part repeating the attribute would not compile.
    return declaration is TypeDeclarationSyntax type
      ? _Lower(type, hideType: isPublic && !type.Modifiers.Any(SyntaxKind.PartialKeyword), hosts)
      : isPublic ? _Hide(declaration) : declaration;
  }

  private static INamedTypeSymbol? _FindReferencedType(CSharpCompilation compilation, string metadataName) {
    foreach (var reference in compilation.References) {
      if (compilation.GetAssemblyOrModuleSymbol(reference) is not IAssemblySymbol assembly)
        continue;

      var type = assembly.GetTypeByMetadataName(metadataName) ?? assembly.ResolveForwardedType(metadataName);
      if (type is { DeclaredAccessibility: Accessibility.Public })
        return type;
    }

    return null;
  }

  private static string _TypeOf(string @namespace, string name, int arity)
    => "global::" + (@namespace.Length == 0 ? string.Empty : @namespace + ".") + name + (arity > 0 ? "<" + new string(',', arity - 1) + ">" : string.Empty);

  #endregion

  #region Lowering extension blocks

  /// <summary>The type with its extension blocks turned into the static methods the compiler emits for them.</summary>
  private static TypeDeclarationSyntax _Lower(TypeDeclarationSyntax type, bool hideType, _ExtensionHosts hosts) {
    var members = new List<MemberDeclarationSyntax>();
    foreach (var member in type.Members)
      switch (member) {
        case ExtensionBlockDeclarationSyntax block:
          members.AddRange(_LowerBlock(block, hosts));
          break;
        case MethodDeclarationSyntax method when method.ParameterList.Parameters.FirstOrDefault()?.Modifiers.Any(SyntaxKind.ThisKeyword) == true: {
          var parameters = method.ParameterList.Parameters;
          var call = parameters[0].Identifier.Text + "." + method.Identifier.Text + "(" + string.Join(", ", parameters.Skip(1).Where(_IsPassedOn).Select(_Argument)) + ")";
          var arguments = parameters.Where(_IsPassedOn).Select(_Argument).ToList();
          members.Add(_Hide(_WithoutThis(method)).WithAdditionalAnnotations(
            new SyntaxAnnotation(_DELEGATE_ANNOTATION, call),
            new SyntaxAnnotation(_QUALIFIED_ANNOTATION, hosts.Call(method.Identifier.Text, null, arguments) ?? string.Empty)
          ));
          break;
        }
        default:
          members.Add(member.Modifiers.Any(SyntaxKind.PublicKeyword) ? _Hide(member) : member);
          break;
      }

    var lowered = type.WithMembers(SyntaxFactory.List(members));
    if (!hideType)
      return lowered.WithAttributeLists(default);

    return (TypeDeclarationSyntax)_Hide(lowered);
  }

  /// <summary>A static extension operator as the plain method the compiler emits for it.</summary>
  private static MethodDeclarationSyntax _LowerOperator(ExtensionBlockDeclarationSyntax block, BaseMethodDeclarationSyntax op, TypeSyntax returnType, string name, ParameterListSyntax parameters, BlockSyntax? body, ArrowExpressionClauseSyntax? expressionBody)
    => SyntaxFactory.MethodDeclaration(returnType.WithTrailingTrivia(SyntaxFactory.Space), SyntaxFactory.Identifier(name))
      .WithAttributeLists(op.AttributeLists)
      .WithModifiers(_StaticModifiers(op.Modifiers))
      .WithTypeParameterList(_MergeTypeParameters(block.TypeParameterList, null))
      .WithParameterList(parameters)
      .WithConstraintClauses(block.ConstraintClauses)
      .WithBody(body)
      .WithExpressionBody(expressionBody)
      .WithSemicolonToken(body == null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default)
      .WithLeadingTrivia(op.GetLeadingTrivia());

  /// <summary>The metadata name of a user-defined operator, or <see langword="null"/> for one not lowered here.</summary>
  private static string? _OperatorName(OperatorDeclarationSyntax op) {
    var unary = op.ParameterList.Parameters.Count == 1;
    var name = op.OperatorToken.Kind() switch {
      SyntaxKind.PlusToken => unary ? "UnaryPlus" : "Addition",
      SyntaxKind.MinusToken => unary ? "UnaryNegation" : "Subtraction",
      SyntaxKind.AsteriskToken => "Multiply",
      SyntaxKind.SlashToken => "Division",
      SyntaxKind.PercentToken => "Modulus",
      SyntaxKind.AmpersandToken => "BitwiseAnd",
      SyntaxKind.BarToken => "BitwiseOr",
      SyntaxKind.CaretToken => "ExclusiveOr",
      SyntaxKind.LessThanLessThanToken => "LeftShift",
      SyntaxKind.GreaterThanGreaterThanToken => "RightShift",
      SyntaxKind.GreaterThanGreaterThanGreaterThanToken => "UnsignedRightShift",
      SyntaxKind.EqualsEqualsToken => "Equality",
      SyntaxKind.ExclamationEqualsToken => "Inequality",
      SyntaxKind.LessThanToken => "LessThan",
      SyntaxKind.GreaterThanToken => "GreaterThan",
      SyntaxKind.LessThanEqualsToken => "LessThanOrEqual",
      SyntaxKind.GreaterThanEqualsToken => "GreaterThanOrEqual",
      SyntaxKind.ExclamationToken => "LogicalNot",
      SyntaxKind.TildeToken => "OnesComplement",
      SyntaxKind.PlusPlusToken => "Increment",
      SyntaxKind.MinusMinusToken => "Decrement",
      SyntaxKind.TrueKeyword => "True",
      SyntaxKind.FalseKeyword => "False",
      _ => null
    };

    if (name == null || (unary != name is "UnaryPlus" or "UnaryNegation" or "LogicalNot" or "OnesComplement" or "Increment" or "Decrement" or "True" or "False"))
      return null;

    return op.CheckedKeyword.IsKind(SyntaxKind.CheckedKeyword) ? "op_Checked" + name : "op_" + name;
  }

  private static IEnumerable<MemberDeclarationSyntax> _LowerBlock(ExtensionBlockDeclarationSyntax block, _ExtensionHosts hosts) {
    var receiver = block.ParameterList?.Parameters.FirstOrDefault();
    var hasReceiver = receiver is { Identifier.ValueText.Length: > 0 };

    foreach (var member in block.Members)
      switch (member) {
        case MethodDeclarationSyntax method: {
          var isStatic = method.Modifiers.Any(SyntaxKind.StaticKeyword);
          if (!isStatic && !hasReceiver)
            continue;

          var parameters = method.ParameterList.Parameters;
          if (!isStatic)
            parameters = parameters.Insert(0, _ReceiverParameter(receiver!));

          var call = (isStatic ? receiver!.Type!.ToString() : receiver!.Identifier.Text) + "." + method.Identifier.Text
                     + (method.TypeParameterList == null ? string.Empty : "<" + string.Join(", ", method.TypeParameterList.Parameters.Select(static t => t.Identifier.Text)) + ">")
                     + "(" + string.Join(", ", method.ParameterList.Parameters.Where(_IsPassedOn).Select(_Argument)) + ")";

          yield return _Hide(
            method
              .WithModifiers(_StaticModifiers(method.Modifiers))
              .WithTypeParameterList(_MergeTypeParameters(block.TypeParameterList, method.TypeParameterList))
              .WithParameterList(method.ParameterList.WithParameters(parameters))
              .WithConstraintClauses(block.ConstraintClauses.AddRange(method.ConstraintClauses))
          ).WithAdditionalAnnotations(
            new SyntaxAnnotation(_DELEGATE_ANNOTATION, call),
            new SyntaxAnnotation(
              _QUALIFIED_ANNOTATION,
              isStatic ? string.Empty : hosts.Call(method.Identifier.Text, method.TypeParameterList, new[] { receiver!.Identifier.Text }.Concat(method.ParameterList.Parameters.Where(_IsPassedOn).Select(_Argument)).ToList()) ?? string.Empty
            )
          );
          break;
        }
        case OperatorDeclarationSyntax op when op.Modifiers.Any(SyntaxKind.StaticKeyword) && _OperatorName(op) is { } name: {
          var operands = op.ParameterList.Parameters.Select(static p => p.Identifier.Text).ToList();
          var call = operands.Count == 2 ? operands[0] + " " + op.OperatorToken.Text + " " + operands[1] : op.OperatorToken.Text + operands[0];
          yield return _Hide(_LowerOperator(block, op, op.ReturnType, name, op.ParameterList, op.Body, op.ExpressionBody))
            .WithAdditionalAnnotations(new SyntaxAnnotation(_DELEGATE_ANNOTATION, call));
          break;
        }
        case ConversionOperatorDeclarationSyntax conversion when conversion.Modifiers.Any(SyntaxKind.StaticKeyword) && conversion.ParameterList.Parameters.Count == 1: {
          var name = conversion.ImplicitOrExplicitKeyword.IsKind(SyntaxKind.ImplicitKeyword) ? "op_Implicit" : "op_Explicit";
          yield return _Hide(_LowerOperator(block, conversion, conversion.Type, name, conversion.ParameterList, conversion.Body, conversion.ExpressionBody))
            .WithAdditionalAnnotations(new SyntaxAnnotation(_DELEGATE_ANNOTATION, "(" + conversion.Type + ")" + conversion.ParameterList.Parameters[0].Identifier.Text));
          break;
        }
        case PropertyDeclarationSyntax property: {
          var isStatic = property.Modifiers.Any(SyntaxKind.StaticKeyword);
          if (!isStatic && !hasReceiver)
            continue;

          var target = (isStatic ? receiver!.Type!.ToString() : receiver!.Identifier.Text) + "." + property.Identifier.Text;
          foreach (var accessor in _Accessors(property))
            yield return _Hide(_LowerAccessor(block, property, accessor.Kind, accessor.Modifiers, accessor.Body, accessor.Expression, isStatic ? null : receiver))
              .WithAdditionalAnnotations(new SyntaxAnnotation(_DELEGATE_ANNOTATION, accessor.Kind == SyntaxKind.GetAccessorDeclaration ? target : target + " = value"));

          break;
        }
      }
  }

  private static IEnumerable<(SyntaxKind Kind, SyntaxTokenList Modifiers, BlockSyntax? Body, ArrowExpressionClauseSyntax? Expression)> _Accessors(PropertyDeclarationSyntax property) {
    if (property.ExpressionBody != null) {
      yield return (SyntaxKind.GetAccessorDeclaration, default, null, property.ExpressionBody);
      yield break;
    }

    if (property.AccessorList == null)
      yield break;

    foreach (var accessor in property.AccessorList.Accessors)
      yield return (accessor.Kind(), accessor.Modifiers, accessor.Body, accessor.ExpressionBody);
  }

  private static MethodDeclarationSyntax _LowerAccessor(
    ExtensionBlockDeclarationSyntax block,
    PropertyDeclarationSyntax property,
    SyntaxKind kind,
    SyntaxTokenList accessorModifiers,
    BlockSyntax? body,
    ArrowExpressionClauseSyntax? expression,
    ParameterSyntax? receiver
  ) {
    var isGetter = kind == SyntaxKind.GetAccessorDeclaration;
    var parameters = new List<ParameterSyntax>();
    if (receiver != null)
      parameters.Add(_ReceiverParameter(receiver));

    if (!isGetter)
      parameters.Add(SyntaxFactory.Parameter(SyntaxFactory.Identifier("value")).WithType(property.Type));

    var access = accessorModifiers.Any(m => m.IsKind(SyntaxKind.PrivateKeyword) || m.IsKind(SyntaxKind.InternalKeyword) || m.IsKind(SyntaxKind.ProtectedKeyword))
      ? accessorModifiers
      : property.Modifiers;

    var method = SyntaxFactory.MethodDeclaration(
        isGetter ? property.Type : SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.VoidKeyword).WithTrailingTrivia(SyntaxFactory.Space)),
        SyntaxFactory.Identifier((isGetter ? "get_" : "set_") + property.Identifier.ValueText)
      )
      .WithAttributeLists(property.AttributeLists)
      .WithModifiers(_StaticModifiers(access))
      .WithTypeParameterList(block.TypeParameterList)
      .WithParameterList(SyntaxFactory.ParameterList(SyntaxFactory.SeparatedList(parameters)))
      .WithConstraintClauses(block.ConstraintClauses);

    return body != null
      ? method.WithBody(body)
      : method.WithExpressionBody(expression).WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken));
  }

  private const string _DELEGATE_ANNOTATION = "BackportsDelegate";
  private const string _QUALIFIED_ANNOTATION = "BackportsDelegateQualified";
  private const string _REASON_ANNOTATION = "BackportsDelegateReason";

  /// <summary>The framework's extension methods by name, to call one by its class when it is not in scope.</summary>
  private sealed class _ExtensionHosts {
    private readonly Dictionary<string, List<(string Host, int Parameters)>> _byName = new(StringComparer.Ordinal);

    public _ExtensionHosts(CSharpCompilation compilation) {
      foreach (var reference in compilation.References)
        if (compilation.GetAssemblyOrModuleSymbol(reference) is IAssemblySymbol assembly)
          this._Collect(assembly.GlobalNamespace);
    }

    private void _Collect(INamespaceSymbol @namespace) {
      foreach (var inner in @namespace.GetNamespaceMembers())
        this._Collect(inner);

      foreach (var type in @namespace.GetTypeMembers())
        if (type is { IsStatic: true, MightContainExtensionMethods: true, DeclaredAccessibility: Accessibility.Public })
          foreach (var method in type.GetMembers().OfType<IMethodSymbol>())
            if (method is { IsExtensionMethod: true, DeclaredAccessibility: Accessibility.Public }) {
              if (!this._byName.TryGetValue(method.Name, out var hosts))
                this._byName[method.Name] = hosts = [];

              var host = "global::" + type.ToDisplayString();
              if (!hosts.Contains((host, method.Parameters.Length)))
                hosts.Add((host, method.Parameters.Length));
            }
    }

    /// <summary>A call naming the class of the framework extension method, or <see langword="null"/> when there is none with that many parameters.</summary>
    public string? Call(string name, TypeParameterListSyntax? typeParameters, IReadOnlyList<string> arguments) {
      if (!this._byName.TryGetValue(name, out var hosts))
        return null;

      foreach (var (host, count) in hosts)
        if (count == arguments.Count)
          return host + "." + name + "(" + string.Join(", ", arguments) + ")";

      return null;
    }
  }

  /// <summary>Whether a delegating call passes the parameter on: an optional parameter of a <c>__</c>-named marker type only steers overload resolution.</summary>
  private static bool _IsPassedOn(ParameterSyntax parameter)
    => parameter.Default == null || parameter.Type is not { } type || !type.ToString().Split('.').Last().StartsWith("__", StringComparison.Ordinal);

  /// <summary>An argument passing <paramref name="parameter"/> on unchanged.</summary>
  private static string _Argument(ParameterSyntax parameter) {
    var prefix = parameter.Modifiers.Any(SyntaxKind.OutKeyword) ? "out "
      : parameter.Modifiers.Any(SyntaxKind.RefKeyword) ? "ref "
      : parameter.Modifiers.Any(SyntaxKind.InKeyword) ? "in "
      : string.Empty;

    return prefix + parameter.Identifier.Text;
  }

  /// <summary>The member with its polyfill body replaced by a call to the framework member it stands for.</summary>
  private static MethodDeclarationSyntax? _Delegated(MethodDeclarationSyntax method) {
    var kind = _DELEGATE_ANNOTATION;
    var call = method.GetAnnotations(kind).FirstOrDefault()?.Data;
    if (call == null) {
      kind = _QUALIFIED_ANNOTATION;
      call = method.GetAnnotations(kind).FirstOrDefault()?.Data;
    }

    if (string.IsNullOrEmpty(call))
      return null;

    return method
      .WithModifiers(SyntaxFactory.TokenList(method.Modifiers.Where(static m => !m.IsKind(SyntaxKind.AsyncKeyword))))
      .WithBody(null)
      .WithExpressionBody(SyntaxFactory.ArrowExpressionClause(SyntaxFactory.ParseExpression(call!)))
      .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken))
      .WithoutAnnotations(kind);
  }

  private static ParameterSyntax _ReceiverParameter(ParameterSyntax receiver)
    => receiver.WithAttributeLists(default).WithDefault(null);

  private static MethodDeclarationSyntax _WithoutThis(MethodDeclarationSyntax method) {
    var first = method.ParameterList.Parameters[0];
    var modifiers = SyntaxFactory.TokenList(first.Modifiers.Where(m => !m.IsKind(SyntaxKind.ThisKeyword)));
    return method.WithParameterList(method.ParameterList.WithParameters(method.ParameterList.Parameters.Replace(first, first.WithModifiers(modifiers))));
  }

  private static TypeParameterListSyntax? _MergeTypeParameters(TypeParameterListSyntax? outer, TypeParameterListSyntax? inner) {
    if (outer == null)
      return inner;

    return inner == null ? outer : outer.WithParameters(outer.Parameters.AddRange(inner.Parameters));
  }

  private static SyntaxTokenList _StaticModifiers(SyntaxTokenList modifiers) {
    var tokens = modifiers.Where(m => !m.IsKind(SyntaxKind.ReadOnlyKeyword) && !m.IsKind(SyntaxKind.StaticKeyword)).ToList();
    tokens.Add(SyntaxFactory.Token(SyntaxKind.StaticKeyword).WithTrailingTrivia(SyntaxFactory.Space));
    return SyntaxFactory.TokenList(tokens);
  }

  private static readonly AttributeListSyntax _editorBrowsableNever = SyntaxFactory.ParseCompilationUnit(
    "[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] class _ {}"
  ).Members.OfType<ClassDeclarationSyntax>().First().AttributeLists[0];

  /// <summary>Kept for old binaries only: hidden from IntelliSense.</summary>
  private static MemberDeclarationSyntax _Hide(MemberDeclarationSyntax member) {
    if (!member.Modifiers.Any(SyntaxKind.PublicKeyword) && !member.Modifiers.Any(SyntaxKind.ProtectedKeyword))
      return member;

    return _IsHidden(member) ? member : member.WithAttributeLists(member.AttributeLists.Insert(0, _editorBrowsableNever));
  }

  /// <summary>
  /// Hides each revived type only Backports has whose parts are all partial - once, on its first part,
  /// as every part repeating the attribute would not compile.
  /// </summary>
  private static List<SyntaxTree> _HideRevivedPartialTypes(CSharpCompilation compilation, List<SyntaxTree> trees, HashSet<int> visible) {
    var parts = new Dictionary<string, List<(int Tree, TypeDeclarationSyntax Type)>>(StringComparer.Ordinal);
    var shown = new HashSet<string>(StringComparer.Ordinal);
    for (var i = 0; i < trees.Count; ++i)
      foreach (var type in visible.Contains(i) ? trees[i].GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>() : [])
        shown.Add(_MetadataName(type));

    for (var i = 0; i < trees.Count; ++i)
      foreach (var type in trees[i].GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>()) {
        var name = _MetadataName(type);
        if (compilation.Assembly.GetTypeByMetadataName(name) != null)
          continue;

        if (!parts.TryGetValue(name, out var list))
          parts[name] = list = [];

        list.Add((i, type));
      }

    var first = new Dictionary<int, List<TypeDeclarationSyntax>>();
    foreach (var pair in parts) {
      var list = pair.Value;
      if (shown.Contains(pair.Key) || list.Any(static p => _IsHidden(p.Type)) || !list[0].Type.Modifiers.Any(SyntaxKind.PublicKeyword))
        continue;

      if (!first.TryGetValue(list[0].Tree, out var types))
        first[list[0].Tree] = types = [];

      types.Add(list[0].Type);
    }

    foreach (var pair in first) {
      var tree = trees[pair.Key];
      var root = tree.GetRoot().ReplaceNodes(pair.Value, static (original, _) => original.WithAttributeLists(original.AttributeLists.Insert(0, _editorBrowsableNever)));
      trees[pair.Key] = tree.WithRootAndOptions(root, tree.Options);
    }

    return trees;
  }

  private static bool _IsHidden(MemberDeclarationSyntax member)
    => member.AttributeLists.SelectMany(static l => l.Attributes).Any(static a => a.Name.ToString().EndsWith("EditorBrowsable", StringComparison.Ordinal) || a.Name.ToString().EndsWith("EditorBrowsableAttribute", StringComparison.Ordinal));

  #endregion

  #region Pruning

  /// <summary>Removes, round by round, what duplicates an existing member or does not compile on this framework.</summary>
  private static List<SyntaxTree> _Prune(SourceProductionContext production, CSharpCompilation compilation, List<SyntaxTree> trees, List<string> paths, List<string> dropped) {
    for (var round = 0; round < _MAX_PRUNING_ROUNDS && trees.Count > 0; ++round) {
      production.CancellationToken.ThrowIfCancellationRequested();
      var combined = compilation.AddSyntaxTrees(trees);
      var generated = new HashSet<SyntaxTree>(trees);
      var changed = false;

      // Real errors go first, then duplicate declarations, and only then ambiguities, which are mostly
      // the echo of a duplicate: of two copies of a member the one that stays is one that builds here,
      // and code using a member that existed twice is not dropped for it.
      var tiers = new Dictionary<SyntaxNode, string>[3][];
      for (var t = 0; t < tiers.Length; ++t)
        tiers[t] = new Dictionary<SyntaxNode, string>[trees.Count];

      for (var i = 0; i < trees.Count; ++i) {
        var tree = trees[i];
        var model = combined.GetSemanticModel(tree);
        var root = tree.GetRoot();
        for (var t = 0; t < tiers.Length; ++t)
          tiers[t][i] = new Dictionary<SyntaxNode, string>();

        foreach (var diagnostic in model.GetDiagnostics())
          if (diagnostic.Severity == DiagnosticSeverity.Error && diagnostic.Location.SourceTree == tree) {
            var target = _Removable(root.FindNode(diagnostic.Location.SourceSpan));
            if (target == null)
              continue;

            var bucket = tiers[_duplicateCodes.Contains(diagnostic.Id) ? 1 : _ambiguityCodes.Contains(diagnostic.Id) ? 2 : 0][i];
            if (!bucket.ContainsKey(target))
              bucket[target] = diagnostic.Id + " " + diagnostic.GetMessage() + string.Concat(diagnostic.AdditionalLocations.Select(static l => " (see " + System.IO.Path.GetFileName(l.SourceTree?.FilePath) + ":" + (l.GetLineSpan().StartLinePosition.Line + 1) + ")"));
          }

        foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
          if (!tiers[1][i].ContainsKey(method) && model.GetDeclaredSymbol(method) is { } symbol && _HasTwin(symbol, tree, method.SpanStart, generated, trees))
            tiers[1][i][method] = "duplicates " + symbol.ToDisplayString();
      }

      var tier = Array.FindIndex(tiers, static buckets => buckets.Any(static b => b.Count > 0));
      if (tier < 0) {
        // Everything compiles: last, a revived type must not change what the library's own code binds to.
        var shadowing = _Shadowing(compilation, combined, trees, production.CancellationToken);
        if (shadowing.All(static b => b.Count == 0))
          break;

        tiers = [shadowing];
        tier = 0;
      }

      for (var i = 0; i < trees.Count; ++i) {
        var tree = trees[i];
        var root = tree.GetRoot();
        var doomed = tiers[tier][i];

        // A node inside another doomed node goes with it.
        var outermost = doomed.Keys.Where(n => !n.Ancestors().Any(doomed.ContainsKey)).ToList();
        if (outermost.Count == 0)
          continue;

        // A lowered member whose polyfill body does not compile here calls the framework member instead;
        // only what cannot do that either is left out.
        var delegated = new Dictionary<SyntaxNode, SyntaxNode>();
        var removed = new List<SyntaxNode>();
        foreach (var node in outermost)
          if (node is MethodDeclarationSyntax method && _Delegated(method) is { } replacement)
            delegated[node] = replacement.WithAdditionalAnnotations(new SyntaxAnnotation(_REASON_ANNOTATION, doomed[node]));
          else {
            removed.Add(node);
            var first = node.GetAnnotations(_REASON_ANNOTATION).FirstOrDefault()?.Data;
            dropped.Add($"{System.IO.Path.GetFileName(paths[i])}: {_Describe(node)}: {doomed[node]}{(first == null ? null : " (own body: " + first + ")")}");
          }

        var pruned = root.TrackNodes(removed.Concat(delegated.Keys));
        foreach (var pair in delegated)
          pruned = pruned.ReplaceNode(pruned.GetCurrentNode(pair.Key)!, pair.Value);

        if (removed.Count > 0)
          pruned = pruned.RemoveNodes(removed.Select(n => pruned.GetCurrentNode(n)!), SyntaxRemoveOptions.KeepNoTrivia)!;

        trees[i] = tree.WithRootAndOptions(pruned, tree.Options);
        changed = true;
      }

      if (!changed)
        break;
    }

    return trees;
  }

  /// <summary>
  /// The revived types that a name in the library's own code would bind to instead of what it binds to
  /// without them - such as a polyfill declared in namespace <c>System</c> that wins over a
  /// <c>using System.Buffers;</c> for code inside <c>System.Numerics.Tensors</c>.
  /// </summary>
  private static Dictionary<SyntaxNode, string>[] _Shadowing(CSharpCompilation compilation, CSharpCompilation combined, List<SyntaxTree> trees, System.Threading.CancellationToken token) {
    var result = trees.Select(static _ => new Dictionary<SyntaxNode, string>()).ToArray();
    var index = new Dictionary<SyntaxTree, int>();
    for (var i = 0; i < trees.Count; ++i)
      index[trees[i]] = i;

    var names = new HashSet<string>(StringComparer.Ordinal);
    foreach (var tree in trees)
      foreach (var type in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
        if (compilation.Assembly.GetTypeByMetadataName(_MetadataName(type)) == null)
          names.Add(type.Identifier.ValueText);

    if (names.Count == 0)
      return result;

    foreach (var tree in compilation.SyntaxTrees) {
      token.ThrowIfCancellationRequested();
      SemanticModel? before = null, after = null;
      foreach (var name in tree.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>()) {
        if (!names.Contains(name.Identifier.ValueText))
          continue;

        before ??= compilation.GetSemanticModel(tree);
        after ??= combined.GetSemanticModel(tree);
        if (after.GetSymbolInfo(name).Symbol is not { } now || now.OriginalDefinition.DeclaringSyntaxReferences.FirstOrDefault() is not { } reference || !index.TryGetValue(reference.SyntaxTree, out var owner))
          continue;

        var was = before.GetSymbolInfo(name).Symbol;
        if (was != null && was.OriginalDefinition.ToDisplayString() == now.OriginalDefinition.ToDisplayString())
          continue;

        var declaration = reference.GetSyntax();
        if (_Removable(declaration) is { } removable && !result[owner].ContainsKey(removable))
          result[owner][removable] = $"would rebind {name.Identifier.ValueText} in {System.IO.Path.GetFileName(tree.FilePath)} from {was?.OriginalDefinition.ToDisplayString() ?? "nothing"}";
      }
    }

    return result;
  }

  private static string _MetadataName(BaseTypeDeclarationSyntax type) {
    var types = new List<string>();
    var namespaces = new List<string>();
    for (SyntaxNode? node = type; node != null; node = node.Parent)
      switch (node) {
        case BaseTypeDeclarationSyntax t:
          var arity = (t as TypeDeclarationSyntax)?.TypeParameterList?.Parameters.Count ?? 0;
          types.Insert(0, t.Identifier.ValueText + (arity > 0 ? "`" + arity : string.Empty));
          break;
        case BaseNamespaceDeclarationSyntax ns:
          namespaces.Insert(0, ns.Name.ToString());
          break;
      }

    return (namespaces.Count == 0 ? string.Empty : string.Join(".", namespaces) + ".") + string.Join("+", types);
  }


  /// <summary>Errors from two copies of one member, settled after the real ones.</summary>
  private static readonly HashSet<string> _duplicateCodes = new(StringComparer.Ordinal) { "CS0082", "CS0101", "CS0102", "CS0111", "CS0663" };

  /// <summary>Errors from using a member that is declared twice, settled last.</summary>
  private static readonly HashSet<string> _ambiguityCodes = new(StringComparer.Ordinal) { "CS0121", "CS0229" };

  private static SyntaxNode? _Removable(SyntaxNode node) {
    foreach (var ancestor in node.AncestorsAndSelf())
      switch (ancestor) {
        case UsingDirectiveSyntax:
          return ancestor;
        case MemberDeclarationSyntax member when member is not BaseNamespaceDeclarationSyntax && member.Parent is TypeDeclarationSyntax:
          return member;
        case BaseTypeDeclarationSyntax or DelegateDeclarationSyntax when ancestor.Parent is BaseNamespaceDeclarationSyntax or CompilationUnitSyntax:
          return ancestor;
      }

    return null;
  }

  private static string _Describe(SyntaxNode node) => node switch {
    ExtensionBlockDeclarationSyntax e => (e.Parent is BaseTypeDeclarationSyntax host ? host.Identifier.ValueText + "." : string.Empty) + "extension" + e.TypeParameterList + e.ParameterList,
    MethodDeclarationSyntax m => m.Identifier.ValueText + m.ParameterList,
    BaseTypeDeclarationSyntax t => "type " + t.Identifier.ValueText,
    PropertyDeclarationSyntax p => "property " + p.Identifier.ValueText,
    FieldDeclarationSyntax f => "field " + string.Join(", ", f.Declaration.Variables.Select(v => v.Identifier.ValueText)),
    UsingDirectiveSyntax u => "using " + u.NamespaceOrType,
    _ => node.Kind().ToString()
  };

  /// <summary>Whether another method with this signature exists: in the sources, or in a generated file before this one.</summary>
  private static bool _HasTwin(IMethodSymbol method, SyntaxTree tree, int position, HashSet<SyntaxTree> generated, List<SyntaxTree> order) {
    if (method.ContainingType == null)
      return false;

    var ownIndex = order.IndexOf(tree);
    foreach (var other in method.ContainingType.GetMembers(method.Name).OfType<IMethodSymbol>()) {
      if (SymbolEqualityComparer.Default.Equals(other, method) || !_SameSignature(method, other))
        continue;

      var reference = other.DeclaringSyntaxReferences.FirstOrDefault();
      if (reference == null || !generated.Contains(reference.SyntaxTree))
        return true;

      var otherIndex = order.IndexOf(reference.SyntaxTree);
      if (otherIndex < ownIndex || (otherIndex == ownIndex && reference.Span.Start < position))
        return true;
    }

    return false;
  }

  private static bool _SameSignature(IMethodSymbol left, IMethodSymbol right) {
    if (left.Arity != right.Arity || left.Parameters.Length != right.Parameters.Length || left.IsStatic != right.IsStatic)
      return false;

    for (var i = 0; i < left.Parameters.Length; ++i)
      if (left.Parameters[i].RefKind != right.Parameters[i].RefKind || !_SameType(left.Parameters[i].Type, right.Parameters[i].Type))
        return false;

    return true;
  }

  private static bool _SameType(ITypeSymbol left, ITypeSymbol right) => (left, right) switch {
    (ITypeParameterSymbol { TypeParameterKind: TypeParameterKind.Method } l, ITypeParameterSymbol { TypeParameterKind: TypeParameterKind.Method } r) => l.Ordinal == r.Ordinal,
    (IArrayTypeSymbol l, IArrayTypeSymbol r) => l.Rank == r.Rank && _SameType(l.ElementType, r.ElementType),
    (IPointerTypeSymbol l, IPointerTypeSymbol r) => _SameType(l.PointedAtType, r.PointedAtType),
    (INamedTypeSymbol { IsGenericType: true } l, INamedTypeSymbol { IsGenericType: true } r) =>
      SymbolEqualityComparer.Default.Equals(l.OriginalDefinition, r.OriginalDefinition)
      && l.TypeArguments.Zip(r.TypeArguments, static (a, b) => (a, b)).All(static p => _SameType(p.a, p.b)),
    _ => SymbolEqualityComparer.Default.Equals(left, right)
  };

  #endregion

  private static string _FileStem(string path) {
    var name = System.IO.Path.GetFileNameWithoutExtension(path);
    var builder = new StringBuilder(name.Length);
    foreach (var c in name)
      builder.Append(char.IsLetterOrDigit(c) ? c : '_');

    return builder.ToString();
  }
}
