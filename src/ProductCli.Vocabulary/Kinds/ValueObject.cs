namespace ProductCli.Vocabulary.Kinds;

/// <summary>A domain concept defined wholly by its attributes, and immutable. Its fields are <see cref="Field"/> elements within it (#59). (<c>sdlc:ValueObject</c>)</summary>
[NodeKind("sdlc:ValueObject", Cli = "value-object")]
public sealed partial record ValueObject : WhatElement
{
    /// <summary>What the value object is. (<c>sdlc:definition</c>)</summary>
    [Term("sdlc:definition")]
    public Text? Definition { get; init; }
}
