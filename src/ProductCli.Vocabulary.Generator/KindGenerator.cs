using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ProductCli.Vocabulary.Generator;

/// <summary>
/// The node-kind generator (ADR-0005 D2, ADR-0018). From the hand-written
/// records and the edition's term table it emits, per record, the writer to
/// triples and the parser from triples, and once, the kind registry with each
/// kind's shape binding. A record that disagrees with the edition is a build
/// error (ADR-0005 D3).
/// </summary>
[Generator(LanguageNames.CSharp)]
internal sealed class KindGenerator : IIncrementalGenerator
{
    internal const string Kinds = "ProductCli.Vocabulary.Kinds";
    private const string NodeKindAttribute = Kinds + ".NodeKindAttribute";
    private const string ValueNodeAttribute = Kinds + ".ValueNodeAttribute";
    private const string TermAttribute = Kinds + ".TermAttribute";
    private const string TableFile = "sdlc-terms.txt";

    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<RecordModel> kinds = context.SyntaxProvider.ForAttributeWithMetadataName(
            NodeKindAttribute,
            static (node, _) => node is RecordDeclarationSyntax,
            static (ctx, ct) => Extract((INamedTypeSymbol)ctx.TargetSymbol, ctx.Attributes[0], isKind: true, ct));

        IncrementalValuesProvider<RecordModel> values = context.SyntaxProvider.ForAttributeWithMetadataName(
            ValueNodeAttribute,
            static (node, _) => node is RecordDeclarationSyntax,
            static (ctx, ct) => Extract((INamedTypeSymbol)ctx.TargetSymbol, ctx.Attributes[0], isKind: false, ct));

        IncrementalValueProvider<string?> table = context.AdditionalTextsProvider
            .Where(static f => string.Equals(Path.GetFileName(f.Path), TableFile, StringComparison.Ordinal))
            .Select(static (f, ct) => f.GetText(ct)?.ToString())
            .Collect()
            .Select(static (all, _) => all.IsEmpty ? null : all[0]);

        IncrementalValueProvider<((ImmutableArray<RecordModel> Kinds, ImmutableArray<RecordModel> Values) Records, string? Table)> everything =
            kinds.Collect().Combine(values.Collect()).Combine(table);

        context.RegisterSourceOutput(everything, static (spc, input) => Emitter.Run(spc, input.Records.Kinds, input.Records.Values, input.Table));
    }

    private static RecordModel Extract(INamedTypeSymbol type, AttributeData attribute, bool isKind, CancellationToken ct)
    {
        string classIri = string.Empty;
        string? cli = null;
        if (isKind)
        {
            classIri = attribute.ConstructorArguments.Length == 1 ? attribute.ConstructorArguments[0].Value as string ?? string.Empty : string.Empty;
            foreach (System.Collections.Generic.KeyValuePair<string, TypedConstant> named in attribute.NamedArguments)
            {
                if (named.Key == "Cli")
                {
                    cli = named.Value.Value as string;
                }
            }
        }

        ImmutableArray<TermProperty>.Builder properties = ImmutableArray.CreateBuilder<TermProperty>();
        foreach (INamedTypeSymbol level in Hierarchy(type))
        {
            foreach (IPropertySymbol property in level.GetMembers().OfType<IPropertySymbol>())
            {
                ct.ThrowIfCancellationRequested();
                AttributeData? term = property.GetAttributes().FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == TermAttribute);
                if (term is null)
                {
                    continue;
                }

                string iri = term.ConstructorArguments.Length == 1 ? term.ConstructorArguments[0].Value as string ?? string.Empty : string.Empty;
                bool ordered = term.NamedArguments.Any(n => n.Key == "Ordered" && n.Value.Value is true);
                (ValueShape shape, ITypeSymbol? element) = ShapeOf(property.Type);
                (ValueCategory category, string elementName) = CategoryOf(element);
                properties.Add(new TermProperty(
                    property.Name,
                    iri,
                    ordered,
                    category,
                    shape,
                    elementName,
                    property.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat.WithMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier)),
                    Place.Of(property.Locations.FirstOrDefault())));
            }
        }

        return new RecordModel(
            type.Name,
            type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            isKind,
            classIri,
            cli,
            new EquatableArray<TermProperty>(properties.ToImmutable()),
            Place.Of(type.Locations.FirstOrDefault()));
    }

    private static ImmutableArray<INamedTypeSymbol> Hierarchy(INamedTypeSymbol type)
    {
        ImmutableArray<INamedTypeSymbol>.Builder levels = ImmutableArray.CreateBuilder<INamedTypeSymbol>();
        for (INamedTypeSymbol? level = type; level is not null && level.SpecialType != SpecialType.System_Object; level = level.BaseType)
        {
            levels.Insert(0, level);
        }

        return levels.ToImmutable();
    }

    private static (ValueShape Shape, ITypeSymbol? Element) ShapeOf(ITypeSymbol type)
    {
        if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
        {
            ITypeSymbol inner = nullable.TypeArguments[0];
            return IsImmutableArray(inner, out ITypeSymbol? item) ? (ValueShape.List, item) : (ValueShape.One, inner);
        }

        if (IsImmutableArray(type, out ITypeSymbol? element))
        {
            return (ValueShape.Many, element);
        }

        if (type.IsReferenceType && type.NullableAnnotation == NullableAnnotation.Annotated)
        {
            return (ValueShape.One, type);
        }

        return (ValueShape.Unsupported, null);
    }

    private static bool IsImmutableArray(ITypeSymbol type, out ITypeSymbol? element)
    {
        if (type is INamedTypeSymbol { IsGenericType: true } named
            && named.OriginalDefinition.ToDisplayString() == "System.Collections.Immutable.ImmutableArray<T>")
        {
            element = named.TypeArguments[0];
            return true;
        }

        element = null;
        return false;
    }

    private static (ValueCategory Category, string Name) CategoryOf(ITypeSymbol? type)
    {
        if (type is null)
        {
            return (ValueCategory.Unsupported, string.Empty);
        }

        string name = type.WithNullableAnnotation(NullableAnnotation.NotAnnotated).ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        ValueCategory category = name switch
        {
            "global::" + Kinds + ".ElementIri" => ValueCategory.ElementIri,
            "global::" + Kinds + ".VocabularyIri" => ValueCategory.VocabularyIri,
            "global::" + Kinds + ".Text" => ValueCategory.Text,
            "global::" + Kinds + ".Flag" => ValueCategory.Flag,
            "global::" + Kinds + ".Literal" => ValueCategory.Literal,
            _ when type.GetAttributes().Any(a => a.AttributeClass?.ToDisplayString() == ValueNodeAttribute) => ValueCategory.Node,
            _ => ValueCategory.Unsupported,
        };

        return (category, name);
    }
}
