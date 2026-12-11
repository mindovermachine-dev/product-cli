namespace ProductCli.Vocabulary.Kinds;

/// <summary>Meaning and rules, within the product (§3.1). (<c>sdlc:Domain</c>)</summary>
[NodeKind("sdlc:Domain")]
public sealed partial record Domain : WhatElement
{
    /// <summary>What the domain is for. (<c>sdlc:purpose</c>)</summary>
    [Term("sdlc:purpose")]
    public Text? Purpose { get; init; }
}
