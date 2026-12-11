namespace ProductCli.Vocabulary.Kinds;

/// <summary>A named, connected subgraph of a system's page graph with an entry page (§3.2.4). (<c>sdlc:Flow</c>)</summary>
[NodeKind("sdlc:Flow", Cli = "flow")]
public sealed partial record Flow : WhatElement
{
    /// <summary>The flow's entry page. (<c>sdlc:entryPage</c>)</summary>
    [Term("sdlc:entryPage")]
    public ElementIri? EntryPage { get; init; }
}
