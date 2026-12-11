namespace ProductCli.Vocabulary.Kinds;

/// <summary>A non-functional demand, never prose, within the element it scopes (§3.6). (<c>sdlc:QualityDemand</c>)</summary>
[NodeKind("sdlc:QualityDemand", Cli = "quality-demand")]
public sealed partial record QualityDemand : WhatElement
{
    /// <summary>The demand. (<c>sdlc:statement</c>)</summary>
    [Term("sdlc:statement")]
    public Text? Statement { get; init; }
}
