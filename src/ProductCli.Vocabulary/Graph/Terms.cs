using System.Globalization;
using System.Text;
using ProductCli.Vocabulary.Kinds;
using Varve.Rdf;

namespace ProductCli.Vocabulary.Graph;

/// <summary>
/// Between the kinds' values and Varve's terms, both ways. Generated code
/// calls it; a term of the wrong kind is a <see cref="NodeReadException"/>,
/// never a default (ADR-0018 D4).
/// </summary>
internal static class Terms
{
    internal const string XsdString = "http://www.w3.org/2001/XMLSchema#string";
    internal const string XsdBoolean = "http://www.w3.org/2001/XMLSchema#boolean";
    internal const string RdfType = "http://www.w3.org/1999/02/22-rdf-syntax-ns#type";
    internal const string RdfFirst = "http://www.w3.org/1999/02/22-rdf-syntax-ns#first";
    internal const string RdfRest = "http://www.w3.org/1999/02/22-rdf-syntax-ns#rest";
    internal const string RdfNil = "http://www.w3.org/1999/02/22-rdf-syntax-ns#nil";

    internal static RdfTerm Iri(string iri) => RdfTerm.Iri(Encoding.UTF8.GetBytes(iri));

    internal static RdfTerm Of(ElementIri value) => Iri(value.Value);

    internal static RdfTerm Of(VocabularyIri value) => Iri(value.Value);

    internal static RdfTerm Of(Text value) => RdfTerm.Literal(Encoding.UTF8.GetBytes(value.Value));

    internal static RdfTerm Of(Flag value) => RdfTerm.Literal(value.Value ? "true"u8 : "false"u8, Iri(XsdBoolean));

    internal static RdfTerm Of(Literal value) => RdfTerm.Literal(Encoding.UTF8.GetBytes(value.Lexical.Value), Iri(value.Datatype.Value));

    internal static string Show(RdfTerm term) => term.Kind switch
    {
        RdfTermKind.Iri => "<" + Lexical(term) + ">",
        RdfTermKind.BlankNode => "_:" + Lexical(term),
        RdfTermKind.Literal => "\"" + Lexical(term) + "\"^^<" + DatatypeIri(term) + ">",
        _ => "a triple term",
    };

    internal static string Lexical(RdfTerm term) => Encoding.UTF8.GetString(term.Lexical);

    internal static string DatatypeIri(RdfTerm term) => Encoding.UTF8.GetString(term.DatatypeIri);

    internal static ElementIri ToElementIri(RdfTerm term, string predicate) =>
        term.Kind == RdfTermKind.Iri ? new ElementIri(Lexical(term)) : throw Wrong(term, predicate, "an element IRI");

    internal static VocabularyIri ToVocabularyIri(RdfTerm term, string predicate) =>
        term.Kind == RdfTermKind.Iri ? new VocabularyIri(Lexical(term)) : throw Wrong(term, predicate, "an IRI");

    internal static Text ToText(RdfTerm term, string predicate) =>
        term.Kind == RdfTermKind.Literal && term.Language.IsEmpty && DatatypeIri(term) == XsdString
            ? new Text(Lexical(term))
            : throw Wrong(term, predicate, "an xsd:string literal");

    internal static Flag ToFlag(RdfTerm term, string predicate)
    {
        if (term.Kind == RdfTermKind.Literal && DatatypeIri(term) == XsdBoolean)
        {
            switch (Lexical(term))
            {
                case "true":
                    return new Flag(true);
                case "false":
                    return new Flag(false);
                default:
                    break;
            }
        }

        throw Wrong(term, predicate, "an xsd:boolean literal written true or false");
    }

    internal static Literal ToLiteral(RdfTerm term, string predicate) =>
        term.Kind == RdfTermKind.Literal && term.Language.IsEmpty
            ? new Literal(new Text(Lexical(term)), new VocabularyIri(DatatypeIri(term)))
            : throw Wrong(term, predicate, "a literal with no language tag");

    private static NodeReadException Wrong(RdfTerm term, string predicate, string expected) =>
        new(string.Create(CultureInfo.InvariantCulture, $"<{predicate}> has {Show(term)}, and the kind takes {expected} there (ADR-0018 D4)."));
}
