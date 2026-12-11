namespace ProductCli.Vocabulary.Kinds;

/// <summary>A quality demand of kind 2, held at build time by a How contract anchored to it (§3.6). (<c>sdlc:ArchitecturalConstraint</c>)</summary>
[NodeKind("sdlc:ArchitecturalConstraint")]
public sealed partial record ArchitecturalConstraint : WhatElement
{
    /// <summary>The demand. (<c>sdlc:statement</c>)</summary>
    [Term("sdlc:statement")]
    public Text? Statement { get; init; }
}
