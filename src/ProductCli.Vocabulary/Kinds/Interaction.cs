using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>One interaction of a UI step, typed against one AIO, within its step (§3.2.1). (<c>sdlc:Interaction</c>)</summary>
[NodeKind("sdlc:Interaction", Cli = "interaction")]
public sealed partial record Interaction : WhatElement
{
    /// <summary>The AIO, one of the edition's ten (R-8). (<c>sdlc:typedAs</c>)</summary>
    [Term("sdlc:typedAs")]
    public VocabularyIri? TypedAs { get; init; }

    /// <summary>The View surfaced. (<c>sdlc:projection</c>)</summary>
    [Term("sdlc:projection")]
    public ElementIri? Projection { get; init; }

    /// <summary>The command offered. (<c>sdlc:command</c>)</summary>
    [Term("sdlc:command")]
    public ElementIri? Command { get; init; }

    /// <summary>The payload field entered. (<c>sdlc:field</c>)</summary>
    [Term("sdlc:field")]
    public ElementIri? Field { get; init; }

    /// <summary>The WCAG criteria the interaction must satisfy, by W3C IRI (§3.2.3). (<c>sdlc:mustSatisfy</c>)</summary>
    [Term("sdlc:mustSatisfy")]
    public ImmutableArray<VocabularyIri> MustSatisfy { get; init; } = [];

    /// <summary>The content keys the interaction carries. (<c>sdlc:references</c>)</summary>
    [Term("sdlc:references")]
    public ImmutableArray<ElementIri> References { get; init; } = [];
}
