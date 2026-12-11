using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Varve.Rdf;

namespace ProductCli.Vocabulary.Graph;

/// <summary>
/// The triples generated writers add to, in the default graph. Blank nodes
/// for the values inside a description and for RDF lists are minted here;
/// their labels carry no meaning, because RDFC-1.0 relabels them.
/// </summary>
internal sealed class GraphWriter
{
    private readonly InMemoryDatasetBuilder _graph = new();
    private readonly Dictionary<string, RdfTerm> _iris = new(StringComparer.Ordinal);
    private long _blank;

    internal RdfTerm Iri(string iri)
    {
        if (!_iris.TryGetValue(iri, out RdfTerm? term))
        {
            term = Terms.Iri(iri);
            _iris.Add(iri, term);
        }

        return term;
    }

    internal RdfTerm NewBlankNode() =>
        RdfTerm.BlankNode(Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"b{_blank++}")));

    internal void Add(RdfTerm subject, string predicate, RdfTerm value) => _graph.Add(subject, Iri(predicate), value, null);

    internal void OneValue<T>(RdfTerm subject, string predicate, T? value, Func<T, RdfTerm> term)
        where T : struct
    {
        if (value is T present)
        {
            Add(subject, predicate, term(present));
        }
    }

    internal void OneNode<T>(RdfTerm subject, string predicate, T? value, Func<T, RdfTerm> term)
        where T : class
    {
        if (value is not null)
        {
            Add(subject, predicate, term(value));
        }
    }

    internal void Many<T>(RdfTerm subject, string predicate, ImmutableArray<T> values, Func<T, RdfTerm> term)
    {
        if (values.IsDefault)
        {
            return;
        }

        foreach (T value in values)
        {
            Add(subject, predicate, term(value));
        }
    }

    /// <summary>Writes the values as one RDF list; an empty list is <c>rdf:nil</c>, and no list writes nothing.</summary>
    internal void List<T>(RdfTerm subject, string predicate, ImmutableArray<T>? values, Func<T, RdfTerm> term)
    {
        if (values is not ImmutableArray<T> present)
        {
            return;
        }

        RdfTerm head = Iri(Terms.RdfNil);
        ImmutableArray<T> items = present.IsDefault ? [] : present;
        for (int i = items.Length - 1; i >= 0; i--)
        {
            RdfTerm cell = NewBlankNode();
            Add(cell, Terms.RdfFirst, term(items[i]));
            Add(cell, Terms.RdfRest, head);
            head = cell;
        }

        Add(subject, predicate, head);
    }

    internal InMemoryDataset ToDataset() => _graph.ToDataset();
}
