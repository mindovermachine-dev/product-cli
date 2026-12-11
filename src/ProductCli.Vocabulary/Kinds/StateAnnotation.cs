namespace ProductCli.Vocabulary.Kinds;

/// <summary>What one state of a surfaced projection means at a step, or a waiver with its reason; within its step (§3.2.1). (<c>sdlc:StateAnnotation</c>)</summary>
[NodeKind("sdlc:StateAnnotation", Cli = "state-annotation")]
public sealed partial record StateAnnotation : WhatElement
{
    /// <summary>The projection state annotated. (<c>sdlc:forState</c>)</summary>
    [Term("sdlc:forState")]
    public VocabularyIri? ForState { get; init; }

    /// <summary>What the state means to the user. (<c>sdlc:meaning</c>)</summary>
    [Term("sdlc:meaning")]
    public Text? Meaning { get; init; }

    /// <summary>Why no meaning is given. (<c>sdlc:waivedBecause</c>)</summary>
    [Term("sdlc:waivedBecause")]
    public Text? WaivedBecause { get; init; }
}
