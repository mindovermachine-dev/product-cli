namespace ProductCli.Vocabulary.Kinds;

/// <summary>A rule that must always hold; executable as a Decider's rejection. (<c>sdlc:Invariant</c>)</summary>
[NodeKind("sdlc:Invariant", Cli = "invariant")]
public sealed partial record Invariant : WhatElement
{
    /// <summary>The rule, as a checkable constraint. (<c>sdlc:statement</c>)</summary>
    [Term("sdlc:statement")]
    public Text? Statement { get; init; }

    /// <summary>The name a rejection carries on the wire. (<c>sdlc:wireName</c>)</summary>
    [Term("sdlc:wireName")]
    public Text? WireName { get; init; }
}
