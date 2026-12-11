using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>A region within which a term has exactly one meaning, within a domain (§3.1). (<c>sdlc:BoundedContext</c>)</summary>
[NodeKind("sdlc:BoundedContext", Cli = "context")]
public sealed partial record BoundedContext : WhatElement
{
    /// <summary>What the context is. (<c>sdlc:definition</c>)</summary>
    [Term("sdlc:definition")]
    public Text? Definition { get; init; }

    /// <summary>The context's ubiquitous terms. (<c>sdlc:ubiquitousTerm</c>)</summary>
    [Term("sdlc:ubiquitousTerm")]
    public ImmutableArray<Text> UbiquitousTerm { get; init; } = [];
}
