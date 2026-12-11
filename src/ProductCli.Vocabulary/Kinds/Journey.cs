using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>A product-level composition of single-system flows (§3.0.1). (<c>sdlc:Journey</c>)</summary>
[NodeKind("sdlc:Journey", Cli = "journey")]
public sealed partial record Journey : WhatElement
{
    /// <summary>The flows the journey composes. (<c>sdlc:composesFlow</c>)</summary>
    [Term("sdlc:composesFlow")]
    public ImmutableArray<ElementIri> ComposesFlow { get; init; } = [];

    /// <summary>The automated triggers the journey crosses through. (<c>sdlc:crossesVia</c>)</summary>
    [Term("sdlc:crossesVia")]
    public ImmutableArray<ElementIri> CrossesVia { get; init; } = [];
}
