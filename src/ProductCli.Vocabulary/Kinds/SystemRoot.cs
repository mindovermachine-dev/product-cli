using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>The distinguished node of a system's page graph, written with its system (§3.2.4; chapter 3, "What has no kind"). (<c>sdlc:SystemRoot</c>)</summary>
[NodeKind("sdlc:SystemRoot")]
public sealed partial record SystemRoot : WhatElement
{
    /// <summary>The global destinations. (<c>sdlc:navigatesFromRoot</c>)</summary>
    [Term("sdlc:navigatesFromRoot")]
    public ImmutableArray<ElementIri> NavigatesFromRoot { get; init; } = [];
}
