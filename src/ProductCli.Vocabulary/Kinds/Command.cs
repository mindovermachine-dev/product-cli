using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>An intention to change state, targeting an aggregate. (<c>sdlc:Command</c>)</summary>
[NodeKind("sdlc:Command", Cli = "command")]
public sealed partial record Command : WhatElement
{
    /// <summary>The name the command carries on the wire. (<c>sdlc:wireName</c>)</summary>
    [Term("sdlc:wireName")]
    public Text? WireName { get; init; }

    /// <summary>The aggregate the command targets. (<c>sdlc:targets</c>)</summary>
    [Term("sdlc:targets")]
    public ElementIri? Targets { get; init; }

    /// <summary>The events the command may emit. (<c>sdlc:emits</c>)</summary>
    [Term("sdlc:emits")]
    public ImmutableArray<ElementIri> Emits { get; init; } = [];

    /// <summary>The payload's fields, in order. (<c>sdlc:fieldOrder</c>)</summary>
    [Term("sdlc:fieldOrder", Ordered = true)]
    public ImmutableArray<ElementIri>? FieldOrder { get; init; }
}
