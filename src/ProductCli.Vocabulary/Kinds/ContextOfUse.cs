namespace ProductCli.Vocabulary.Kinds;

/// <summary>A declared value of one context dimension (§3.2.2, §4.1). (<c>sdlc:ContextOfUse</c>)</summary>
[NodeKind("sdlc:ContextOfUse", Cli = "context-of-use")]
public sealed partial record ContextOfUse : WhatElement
{
    /// <summary>The dimension: platform, form factor, modality and so on. (<c>sdlc:dimension</c>)</summary>
    [Term("sdlc:dimension")]
    public Text? Dimension { get; init; }
}
