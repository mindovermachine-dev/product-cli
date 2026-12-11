using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ProductCli.Testing;
using Varve.Rdf;
using Varve.Turtle;

namespace ProductCli.Lift.Tests;

/// <summary>One triple of a parsed Turtle file, as owned terms.</summary>
internal sealed record Triple(RdfTerm Subject, RdfTerm Predicate, RdfTerm Object);

/// <summary>
/// The frozen lift input (ADR-0016 D1), read by its graph hash. Every lift
/// test reads the input through <see cref="Triples"/>, which refuses any graph
/// but the pinned one, so a changed input fails them all.
/// </summary>
internal static class LiftInput
{
    internal const string Path = "lift/input/product-cli.ttl";
    internal const string GraphHash = "sha256:ad855b900abd76bdc8a26d91ce995e267856dad8c47d15e1ee509f41c5d07e06";
    internal const int TripleCount = 1412;
    internal const int SubjectCount = 289;
    internal const int BlankNodeCount = 32;

    internal const string Pf = "https://productframework.org/ns#";
    internal const string RdfType = "http://www.w3.org/1999/02/22-rdf-syntax-ns#type";
    internal const string XsdString = "http://www.w3.org/2001/XMLSchema#string";

    private static readonly Lazy<List<Triple>> Pinned = new(LoadPinned);

    /// <summary>The input's triples, once its RDFC-1.0 hash is the pin's.</summary>
    internal static IReadOnlyList<Triple> Triples => Pinned.Value;

    /// <summary>The input's bytes as they are in the tree.</summary>
    internal static byte[] Bytes() => File.ReadAllBytes(Repository.PathOf(Path));

    /// <summary>Parses Turtle into owned triples; a parse failure is an exception.</summary>
    internal static List<Triple> Parse(byte[] turtle, InMemoryDatasetBuilder? builder = null)
    {
        List<Triple> triples = [];
        ParseResult parsed = TurtleParser.Parse(
            turtle,
            (in QuadView quad) =>
            {
                RdfTerm s = quad.Subject.Materialise();
                RdfTerm p = quad.Predicate.Materialise();
                RdfTerm o = quad.Object.Materialise();
                triples.Add(new Triple(s, p, o));
                builder?.Add(s, p, o, quad.HasGraph ? quad.Graph.Materialise() : null);
            },
            new TurtleOptions { Syntax = RdfSyntax.Turtle });
        if (!parsed.Succeeded)
        {
            throw new InvalidDataException($"The Turtle does not parse: {parsed.FirstError}");
        }

        return triples;
    }

    /// <summary>The RDFC-1.0 graph hash of the input's bytes as they are in the tree.</summary>
    internal static string ComputeGraphHash(byte[] turtle)
    {
        InMemoryDatasetBuilder builder = new();
        Parse(turtle, builder);
        CanonicalDataset canonical = RdfCanonicaliser.Canonicalise(builder.ToDataset());
        return "sha256:" + Convert.ToHexStringLower(SHA256.HashData(canonical.NQuads.Span));
    }

    /// <summary>A term's text: the IRI, the blank-node label, or the literal's lexical form.</summary>
    internal static string Text(RdfTerm term) => Encoding.UTF8.GetString(term.Lexical);

    internal static bool IsIri(RdfTerm term) => term.Kind == RdfTermKind.Iri;

    internal static bool IsBlank(RdfTerm term) => term.Kind == RdfTermKind.BlankNode;

    /// <summary>The term as N-Triples writes it: the form the map's blank-node keys use (ADR-0016 D4).</summary>
    internal static string NTriples(RdfTerm term)
    {
        switch (term.Kind)
        {
            case RdfTermKind.Iri:
                return "<" + Text(term) + ">";
            case RdfTermKind.Literal:
                StringBuilder text = new("\"");
                foreach (char c in Text(term))
                {
                    text.Append(c switch
                    {
                        '"' => "\\\"",
                        '\\' => "\\\\",
                        '\n' => "\\n",
                        '\r' => "\\r",
                        _ => c.ToString(),
                    });
                }

                text.Append('"');
                string language = Encoding.UTF8.GetString(term.Language);
                string datatype = Encoding.UTF8.GetString(term.DatatypeIri);
                if (language.Length > 0)
                {
                    text.Append('@').Append(language);
                }
                else if (datatype != XsdString)
                {
                    text.Append("^^<").Append(datatype).Append('>');
                }

                return text.ToString();
            default:
                throw new InvalidDataException($"No N-Triples form for a {term.Kind} in a key.");
        }
    }

    private static List<Triple> LoadPinned()
    {
        byte[] bytes = Bytes();
        string hash = ComputeGraphHash(bytes);
        if (hash != GraphHash)
        {
            throw new InvalidDataException($"{Path} is not the frozen input: its graph hash is {hash}, the pin is {GraphHash} (ADR-0016 D1).");
        }

        return Parse(bytes);
    }

    /// <summary>The distinct subjects of the input, by kind.</summary>
    internal static (HashSet<string> Iris, HashSet<string> Blanks) Subjects()
    {
        HashSet<string> iris = [];
        HashSet<string> blanks = [];
        foreach (Triple t in Triples)
        {
            (IsBlank(t.Subject) ? blanks : iris).Add(Text(t.Subject));
        }

        return (iris, blanks);
    }

    /// <summary>
    /// Each blank node's key, as ADR-0016 D4 states it: its owning subject's
    /// IRI, the predicate from the owner, and its own description as sorted
    /// (predicate, N-Triples object) pairs. Throws if a node has no single owner.
    /// </summary>
    internal static Dictionary<string, BlankNodeKey> BlankNodeKeys()
    {
        Dictionary<string, BlankNodeKey> keys = [];
        foreach (string blank in Subjects().Blanks)
        {
            Triple[] owners = [.. Triples.Where(t => IsBlank(t.Object) && Text(t.Object) == blank)];
            if (owners.Length != 1 || !IsIri(owners[0].Subject))
            {
                throw new InvalidDataException($"Blank node _:{blank} has {owners.Length} owners; the key needs exactly one IRI owner.");
            }

            List<(string Predicate, string Object)> description =
            [
                .. Triples.Where(t => IsBlank(t.Subject) && Text(t.Subject) == blank)
                    .Select(t => (Text(t.Predicate), NTriples(t.Object))),
            ];
            description.Sort((a, b) =>
            {
                int byPredicate = string.CompareOrdinal(a.Predicate, b.Predicate);
                return byPredicate != 0 ? byPredicate : string.CompareOrdinal(a.Object, b.Object);
            });
            keys[blank] = new BlankNodeKey(Text(owners[0].Subject), Text(owners[0].Predicate), description);
        }

        return keys;
    }

    /// <summary>Every pf: class (an object of rdf:type) and pf: predicate the input uses.</summary>
    internal static HashSet<string> PfTerms()
    {
        HashSet<string> terms = [];
        foreach (Triple t in Triples)
        {
            string predicate = Text(t.Predicate);
            if (predicate.StartsWith(Pf, StringComparison.Ordinal))
            {
                terms.Add(predicate);
            }

            if (predicate == RdfType && IsIri(t.Object) && Text(t.Object).StartsWith(Pf, StringComparison.Ordinal))
            {
                terms.Add(Text(t.Object));
            }
        }

        return terms;
    }
}

/// <summary>A blank node's key (ADR-0016 D4).</summary>
internal sealed record BlankNodeKey(string Owner, string Predicate, IReadOnlyList<(string Predicate, string Object)> Description)
{
    /// <summary>One string per key, for comparison and uniqueness.</summary>
    public string Canonical =>
        Owner + "\u0001" + Predicate + "\u0001" + string.Join("\u0002", Description.Select(d => d.Predicate + "\u0003" + d.Object));
}
