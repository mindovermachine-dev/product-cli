using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>A declared correspondence between concepts in two bounded contexts. (<c>sdlc:ContextMapping</c>)</summary>
[NodeKind("sdlc:ContextMapping", Cli = "mapping")]
public sealed partial record ContextMapping : WhatElement
{
    /// <summary>The concepts mapped to. (<c>sdlc:mapsTo</c>)</summary>
    [Term("sdlc:mapsTo")]
    public ImmutableArray<ElementIri> MapsTo { get; init; } = [];

    /// <summary>The concept mapped from, whose meaning is the source; at most one is a warning's to say (DDD-dec-113 E-8). (<c>sdlc:mapsFrom</c>)</summary>
    [Term("sdlc:mapsFrom")]
    public ImmutableArray<ElementIri> MapsFrom { get; init; } = [];

    /// <summary>Why the mapping holds. (<c>sdlc:rationale</c>)</summary>
    [Term("sdlc:rationale")]
    public Text? Rationale { get; init; }
}
