using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using ProductCli.Vocabulary.Graph;
using ProductCli.Vocabulary.Kinds;
using Varve.Rdf;

namespace ProductCli.Vocabulary;

/// <summary>
/// A What graph to its elements and back, through the generated writers and
/// readers of the kind records (ADR-0005 D2). Nothing is canonicalised here:
/// RDFC-1.0 runs over the graph, from Varve (ADR-0005 D4).
/// </summary>
public static class WhatGraph
{
    /// <summary>Writes the elements' triples into one graph, the default graph.</summary>
    /// <param name="elements">The elements; each is written by its kind's generated writer.</param>
    /// <returns>The graph.</returns>
    public static InMemoryDataset Write(IEnumerable<WhatElement> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);
        GraphWriter graph = new();
        foreach (WhatElement element in elements)
        {
            ArgumentNullException.ThrowIfNull(element);
            KindRegistry.ForRecord(element).Write(element, graph);
        }

        return graph.ToDataset();
    }

    /// <summary>
    /// Reads every element of a graph. Every typed subject must be of exactly
    /// one kind, and every triple must be read by one; otherwise
    /// <see cref="NodeReadException"/>, and nothing is returned.
    /// </summary>
    /// <param name="graph">The graph; its default graph alone.</param>
    /// <returns>The elements, ordered by subject.</returns>
    public static ImmutableArray<WhatElement> Read(IQuadSource graph)
    {
        GraphReader reader = new(graph);
        ImmutableArray<WhatElement>.Builder elements = ImmutableArray.CreateBuilder<WhatElement>();
        foreach ((RdfTerm subject, ImmutableArray<string> types) in reader.TypedSubjects())
        {
            if (types.Length != 1)
            {
                throw new NodeReadException($"{Terms.Show(subject)} has {types.Length} rdf:type values ({string.Join(", ", types)}); an element is of exactly one kind (ADR-0018 D4).");
            }

            NodeKind kind = KindRegistry.ForClass(new VocabularyIri(types[0]))
                ?? throw new NodeReadException($"{Terms.Show(subject)} is typed <{types[0]}>, which is no node kind of the edition (ADR-0018 D1).");

            if (subject.Kind != RdfTermKind.Iri)
            {
                throw new NodeReadException($"{Terms.Show(subject)} is a blank node typed <{types[0]}>; an element is an IRI (DDD-dec-63 §4).");
            }

            elements.Add(kind.Read(reader.Describe(subject)));
        }

        reader.Done();
        return elements.ToImmutable();
    }
}
