using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>A read model: what recorded events present to a consumer, with its state space. (<c>sdlc:View</c>)</summary>
[NodeKind("sdlc:View", Cli = "view")]
public sealed partial record View : WhatElement
{
    /// <summary>The events the View is built from. (<c>sdlc:projects</c>)</summary>
    [Term("sdlc:projects")]
    public ImmutableArray<ElementIri> Projects { get; init; } = [];

    /// <summary>The projection states the View can be in. (<c>sdlc:hasState</c>)</summary>
    [Term("sdlc:hasState")]
    public ImmutableArray<VocabularyIri> HasState { get; init; } = [];

    /// <summary>Whether every subject kind sees the whole View (§3.7). (<c>sdlc:public</c>)</summary>
    [Term("sdlc:public")]
    public Flag? Public { get; init; }
}
