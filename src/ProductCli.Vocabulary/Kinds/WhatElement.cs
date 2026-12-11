using System.Collections.Immutable;
using DecisionDriven;
using DecisionDriven.Ledger.ProductCli;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>
/// A What element (<c>sdlc:WhatElement</c>): the base of the one record per
/// node kind (ADR-0005 D1, ADR-0018 D6). Each kind is a sealed record deriving
/// from it, and generated code alone writes it to triples and reads it back.
/// </summary>
[Contract(typeof(NodeKinds.KindRecords), Role = "the base of every node-kind record")]
public abstract record WhatElement
{
    /// <summary>The element's IRI, the subject of its description.</summary>
    public required ElementIri Iri { get; init; }

    /// <summary>The element's name (<c>rdfs:label</c>); names are labels, never identity (<c>what.md</c> §2.2).</summary>
    [Term("rdfs:label")]
    public Text? Label { get; init; }

    /// <summary>The one element this one is within (<c>sdlc:within</c>); the product node has none.</summary>
    [Term("sdlc:within")]
    public ElementIri? Within { get; init; }

    /// <summary>The retired elements this one continues (<c>sdlc:succeeds</c>).</summary>
    [Term("sdlc:succeeds")]
    public ImmutableArray<ElementIri> Succeeds { get; init; } = [];

    /// <summary>The elements of a re-founded product this one carries (<c>sdlc:refounds</c>).</summary>
    [Term("sdlc:refounds")]
    public ImmutableArray<ElementIri> Refounds { get; init; } = [];
}
