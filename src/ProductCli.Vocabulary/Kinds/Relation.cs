using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>A typed connection between two entities, with cardinality and rationale. (<c>sdlc:Relation</c>)</summary>
[NodeKind("sdlc:Relation", Cli = "relation")]
public sealed partial record Relation : WhatElement
{
    /// <summary>The relation's two ends. (<c>sdlc:relates</c>)</summary>
    [Term("sdlc:relates")]
    public ImmutableArray<ElementIri> Relates { get; init; } = [];

    /// <summary>The relation's cardinality. (<c>sdlc:cardinality</c>)</summary>
    [Term("sdlc:cardinality")]
    public Text? Cardinality { get; init; }

    /// <summary>Why the relation holds. (<c>sdlc:rationale</c>)</summary>
    [Term("sdlc:rationale")]
    public Text? Rationale { get; init; }
}
