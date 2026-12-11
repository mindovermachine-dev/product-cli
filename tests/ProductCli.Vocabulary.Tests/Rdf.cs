using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using ProductCli.Testing;
using Varve.Rdf;
using Varve.Turtle;
using Xunit;

namespace ProductCli.Vocabulary.Tests;

/// <summary>What the tests read and compare, through Varve alone: Turtle and N-Quads in, canonical N-Quads out.</summary>
internal static class Rdf
{
    internal static InMemoryDataset Parse(byte[] bytes, RdfSyntax syntax)
    {
        InMemoryDatasetBuilder builder = new();
        ParseResult parsed = TurtleParser.Parse(
            bytes,
            (in QuadView quad) => builder.Add(
                quad.Subject.Materialise(),
                quad.Predicate.Materialise(),
                quad.Object.Materialise(),
                quad.HasGraph ? quad.Graph.Materialise() : null),
            new TurtleOptions { Syntax = syntax });
        Assert.True(parsed.Succeeded, $"does not parse: {parsed.FirstError}");
        return builder.ToDataset();
    }

    internal static InMemoryDataset ParseFixture(string name) =>
        Parse(File.ReadAllBytes(Path.Combine(Repository.PathOf("tests/fixtures/ddd"), name)), RdfSyntax.Turtle);

    /// <summary>The graph's canonical N-Quads (RDFC-1.0, from Varve).</summary>
    internal static byte[] Canonical(IQuadSource graph) =>
        RdfCanonicaliser.Canonicalise(graph, cancellationToken: TestContext.Current.CancellationToken).NQuads.ToArray();

    internal static string Sha256(ReadOnlySpan<byte> bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    /// <summary>Every triple of a graph as (subject, predicate, object) IRIs or lexical forms, for reading the edition.</summary>
    internal static List<(string S, string P, string O)> Triples(Stream turtle)
    {
        using MemoryStream copy = new();
        turtle.CopyTo(copy);
        List<(string, string, string)> triples = [];
        ParseResult parsed = TurtleParser.Parse(
            copy.ToArray(),
            (in QuadView quad) => triples.Add((Text(quad.Subject.Materialise()), Text(quad.Predicate.Materialise()), Text(quad.Object.Materialise()))),
            new TurtleOptions { Syntax = RdfSyntax.Turtle });
        Assert.True(parsed.Succeeded, $"does not parse: {parsed.FirstError}");
        return triples;
    }

    private static string Text(RdfTerm term) => term.Kind == RdfTermKind.BlankNode ? "_:" + Encoding.UTF8.GetString(term.Lexical) : Encoding.UTF8.GetString(term.Lexical);
}
