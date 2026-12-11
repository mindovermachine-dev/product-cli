using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Varve.Rdf;

namespace ProductCli.Vocabulary.Graph;

/// <summary>
/// The default graph of a quad source, by subject, for generated readers.
/// Every triple is taken by exactly one reader: a subject is described once,
/// and a triple left over when the graph is read is an error, never dropped
/// (ADR-0018 D4).
/// </summary>
internal sealed class GraphReader
{
    private readonly Dictionary<RdfTerm, List<(RdfTerm Predicate, RdfTerm Object)>> _subjects = new(RdfTerm.Comparer);
    private readonly HashSet<RdfTerm> _described = new(RdfTerm.Comparer);

    internal GraphReader(IQuadSource graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        using IQuadCursor cursor = graph.Match(TermHandle.None, TermHandle.None, TermHandle.None, GraphPattern.Any);
        while (cursor.MoveNext())
        {
            Quad quad = cursor.Current;
            if (!quad.IsDefaultGraph)
            {
                throw new NodeReadException("The graph has a quad in a named graph; a What is the default graph alone (ADR-0018 D4).");
            }

            RdfTerm subject = Externalise(graph, quad.Subject);
            if (!_subjects.TryGetValue(subject, out List<(RdfTerm, RdfTerm)>? description))
            {
                description = [];
                _subjects.Add(subject, description);
            }

            description.Add((Externalise(graph, quad.Predicate), Externalise(graph, quad.Object)));
        }
    }

    /// <summary>Each subject with its <c>rdf:type</c> IRIs, in a fixed order.</summary>
    internal ImmutableArray<(RdfTerm Subject, ImmutableArray<string> Types)> TypedSubjects() =>
        [.. _subjects
            .Select(entry => (entry.Key, Types: entry.Value
                .Where(t => t.Predicate.Kind == RdfTermKind.Iri && Terms.Lexical(t.Predicate) == Terms.RdfType && t.Object.Kind == RdfTermKind.Iri)
                .Select(t => Terms.Lexical(t.Object))
                .Order(StringComparer.Ordinal)
                .ToImmutableArray()))
            .Where(entry => !entry.Types.IsEmpty)
            .OrderBy(entry => Terms.Show(entry.Key), StringComparer.Ordinal)];

    /// <summary>Takes every triple of <paramref name="subject"/>; a subject is described once.</summary>
    internal Description Describe(RdfTerm subject)
    {
        if (!_described.Add(subject))
        {
            throw new NodeReadException($"{Terms.Show(subject)} is described twice: a blank node inside two descriptions, or an element read twice (DDD-dec-63 §4).");
        }

        List<(RdfTerm, RdfTerm)> triples = _subjects.TryGetValue(subject, out List<(RdfTerm, RdfTerm)>? found) ? found : [];
        _subjects.Remove(subject);
        return new Description(this, subject, triples);
    }

    /// <summary>Takes the description of a value inside another: a blank node, never an IRI.</summary>
    internal Description Node(RdfTerm value, string predicate) =>
        value.Kind == RdfTermKind.BlankNode
            ? Describe(value)
            : throw new NodeReadException($"<{predicate}> takes a blank node inside the description, and has {Terms.Show(value)} (DDD-dec-63 §4).");

    /// <summary>Reads the RDF list starting at <paramref name="head"/>, taking its cells.</summary>
    internal ImmutableArray<RdfTerm> List(RdfTerm head, string predicate)
    {
        ImmutableArray<RdfTerm>.Builder items = ImmutableArray.CreateBuilder<RdfTerm>();
        RdfTerm cell = head;
        while (!(cell.Kind == RdfTermKind.Iri && Terms.Lexical(cell) == Terms.RdfNil))
        {
            if (cell.Kind != RdfTermKind.BlankNode)
            {
                throw new NodeReadException($"<{predicate}> takes an RDF list, and a cell of it is {Terms.Show(cell)} (DDD-dec-63 §4).");
            }

            Description list = Describe(cell);
            items.Add(list.Required(Terms.RdfFirst));
            RdfTerm rest = list.Required(Terms.RdfRest);
            list.Done();
            cell = rest;
        }

        return items.ToImmutable();
    }

    /// <summary>Fails when a triple was read by no kind: nothing of a What is dropped on reading.</summary>
    internal void Done()
    {
        if (_subjects.Count != 0)
        {
            int triples = _subjects.Values.Sum(t => t.Count);
            string first = _subjects.Keys.Select(Terms.Show).Order(StringComparer.Ordinal).First();
            throw new NodeReadException(string.Create(CultureInfo.InvariantCulture, $"{triples} triples of {_subjects.Count} subjects belong to no element, the first about {first}: no kind reads them (ADR-0018 D4)."));
        }
    }

    private static RdfTerm Externalise(IQuadSource graph, TermHandle handle) =>
        graph.TryExternalise(handle, out RdfTerm? term) && term is not null
            ? term
            : throw new NodeReadException("The graph has a term its source cannot externalise.");
}

/// <summary>The triples of one subject, taken by predicate. A predicate no reader takes is an error at <see cref="Done"/>.</summary>
internal sealed class Description
{
    private readonly GraphReader _graph;
    private readonly List<(RdfTerm Predicate, RdfTerm Object)> _triples;

    internal Description(GraphReader graph, RdfTerm subject, List<(RdfTerm Predicate, RdfTerm Object)> triples)
    {
        _graph = graph;
        Subject = subject;
        _triples = triples;
    }

    internal RdfTerm Subject { get; }

    internal GraphReader Graph => _graph;

    /// <summary>Takes the <c>rdf:type</c> triple naming <paramref name="classIri"/>.</summary>
    internal void Type(string classIri)
    {
        int index = _triples.FindIndex(t => Is(t.Predicate, Terms.RdfType) && Is(t.Object, classIri));
        if (index < 0)
        {
            throw new NodeReadException($"{Terms.Show(Subject)} is not typed <{classIri}>.");
        }

        _triples.RemoveAt(index);
    }

    /// <summary>Takes the one value of <paramref name="predicate"/>, or none; two is an error.</summary>
    internal RdfTerm? One(string predicate)
    {
        ImmutableArray<RdfTerm> values = Many(predicate);
        return values.Length switch
        {
            0 => null,
            1 => values[0],
            _ => throw new NodeReadException(string.Create(CultureInfo.InvariantCulture, $"{Terms.Show(Subject)} has {values.Length} values of <{predicate}>, and its kind takes at most one (ADR-0018 D4).")),
        };
    }

    internal RdfTerm Required(string predicate) =>
        One(predicate) ?? throw new NodeReadException($"{Terms.Show(Subject)} has no <{predicate}>.");

    /// <summary>Takes every value of <paramref name="predicate"/>, in a fixed order.</summary>
    internal ImmutableArray<RdfTerm> Many(string predicate)
    {
        ImmutableArray<RdfTerm> values = [.. _triples.Where(t => Is(t.Predicate, predicate)).Select(t => t.Object).OrderBy(Terms.Show, StringComparer.Ordinal)];
        _triples.RemoveAll(t => Is(t.Predicate, predicate));
        return values;
    }

    /// <summary>Takes the one RDF list of <paramref name="predicate"/>, or none.</summary>
    internal ImmutableArray<RdfTerm>? List(string predicate) =>
        One(predicate) is RdfTerm head ? _graph.List(head, predicate) : null;

    /// <summary>Fails when a triple of the subject was taken by no property of its kind.</summary>
    internal void Done()
    {
        if (_triples.Count != 0)
        {
            string predicates = string.Join(", ", _triples.Select(t => Terms.Show(t.Predicate)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
            throw new NodeReadException($"{Terms.Show(Subject)} has {predicates}, which its kind does not carry (ADR-0018 D4).");
        }
    }

    private static bool Is(RdfTerm term, string iri) => term.Kind == RdfTermKind.Iri && Terms.Lexical(term) == iri;
}
