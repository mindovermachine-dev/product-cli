using System.Collections.Generic;
using System.IO;
using System.Text;
using Varve.Rdf;
using Varve.Turtle;

namespace ProductCli.Vocabulary.TermIndex;

/// <summary>The triples of the edition's two files, as IRIs and lexical forms. Nothing here interprets Turtle: Varve.Turtle reads it.</summary>
internal sealed class Edition
{
    private readonly List<Statement> _statements = [];

    /// <summary>Every triple read, in file order.</summary>
    internal IReadOnlyList<Statement> Statements => _statements;

    /// <summary>Reads one Turtle file into <see cref="Statements"/>; a syntax error is <see cref="InvalidDataException"/>.</summary>
    internal void Read(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        ParseResult result = TurtleParser.Parse(
            bytes,
            (in QuadView quad) => _statements.Add(new Statement(
                Term.Of(quad.Subject.Materialise()),
                Term.Of(quad.Predicate.Materialise()),
                Term.Of(quad.Object.Materialise()))),
            new TurtleOptions { Syntax = RdfSyntax.Turtle });

        if (!result.Succeeded)
        {
            throw new InvalidDataException($"{path} does not parse as Turtle: {result.FirstError}");
        }
    }
}

/// <summary>One triple.</summary>
internal readonly record struct Statement(Term Subject, Term Predicate, Term Object);

/// <summary>One RDF term, reduced to what the table needs: its kind and its lexical form (an IRI, a blank node label, or a literal's lexical form).</summary>
internal readonly record struct Term(RdfTermKind Kind, string Text)
{
    internal bool IsIri => Kind == RdfTermKind.Iri;

    internal static Term Of(RdfTerm term) => new(term.Kind, Encoding.UTF8.GetString(term.Lexical));
}
