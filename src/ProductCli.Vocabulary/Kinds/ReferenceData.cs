using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>Constitutive instance data: remove a value and a behaviour becomes impossible (§3.1). (<c>sdlc:ReferenceData</c>)</summary>
[NodeKind("sdlc:ReferenceData", Cli = "reference-data")]
public sealed partial record ReferenceData : WhatElement
{
    /// <summary>The declared values. (<c>sdlc:value</c>)</summary>
    [Term("sdlc:value")]
    public ImmutableArray<Literal> Value { get; init; } = [];
}
