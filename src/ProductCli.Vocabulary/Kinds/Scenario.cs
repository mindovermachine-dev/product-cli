using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>A given / when / then case, within its Decider or Projector (§3.3, what.md §6). (<c>sdlc:Scenario</c>)</summary>
[NodeKind("sdlc:Scenario")]
public sealed partial record Scenario : WhatElement
{
    /// <summary>The events given, in order. (<c>sdlc:given</c>)</summary>
    [Term("sdlc:given", Ordered = true)]
    public ImmutableArray<EventReference>? Given { get; init; }

    /// <summary>The command, its payload and its subject. (<c>sdlc:when</c>)</summary>
    [Term("sdlc:when")]
    public CommandInvocation? When { get; init; }

    /// <summary>The events expected, in order. (<c>sdlc:thenEmit</c>)</summary>
    [Term("sdlc:thenEmit", Ordered = true)]
    public ImmutableArray<EventReference>? ThenEmit { get; init; }

    /// <summary>The invariant the command is expected to be rejected with. (<c>sdlc:thenReject</c>)</summary>
    [Term("sdlc:thenReject")]
    public ElementIri? ThenReject { get; init; }
}
