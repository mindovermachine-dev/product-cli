using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>What one subject kind may see of a scoped View: a conjunction of keys; within its View (§3.7). (<c>sdlc:ScopeRule</c>)</summary>
[NodeKind("sdlc:ScopeRule")]
public sealed partial record ScopeRule : WhatElement
{
    /// <summary>The subject kind the rule is for. (<c>sdlc:forSubject</c>)</summary>
    [Term("sdlc:forSubject")]
    public ElementIri? ForSubject { get; init; }

    /// <summary>The keys; none is a declared every-row. (<c>sdlc:key</c>)</summary>
    [Term("sdlc:key")]
    public ImmutableArray<ScopeKey> Key { get; init; } = [];
}
