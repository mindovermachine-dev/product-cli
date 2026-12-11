namespace ProductCli.Vocabulary.Kinds;

/// <summary>A quality demand of kind 1, measured continuously against telemetry (§3.6). (<c>sdlc:RuntimeBound</c>)</summary>
[NodeKind("sdlc:RuntimeBound")]
public sealed partial record RuntimeBound : WhatElement
{
    /// <summary>The demand. (<c>sdlc:statement</c>)</summary>
    [Term("sdlc:statement")]
    public Text? Statement { get; init; }

    /// <summary>The bound. (<c>sdlc:bound</c>)</summary>
    [Term("sdlc:bound")]
    public Text? Bound { get; init; }

    /// <summary>What measures it. (<c>sdlc:measuredBy</c>)</summary>
    [Term("sdlc:measuredBy")]
    public Text? MeasuredBy { get; init; }
}
