using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>The point in a flow where a person sees something and acts: a page of the page graph (§3.2.1). (<c>sdlc:UIStep</c>)</summary>
[NodeKind("sdlc:UIStep", Cli = "ui-step")]
public sealed partial record UIStep : WhatElement
{
    /// <summary>The flows the step is in. (<c>sdlc:inFlow</c>)</summary>
    [Term("sdlc:inFlow")]
    public ImmutableArray<ElementIri> InFlow { get; init; } = [];

    /// <summary>The steps the step transitions to. (<c>sdlc:transitionsTo</c>)</summary>
    [Term("sdlc:transitionsTo")]
    public ImmutableArray<ElementIri> TransitionsTo { get; init; } = [];

    /// <summary>The subject kinds the step is offered to (§3.7). (<c>sdlc:offeredTo</c>)</summary>
    [Term("sdlc:offeredTo")]
    public ImmutableArray<ElementIri> OfferedTo { get; init; } = [];

    /// <summary>Specification debt: what the model does not yet determine. (<c>sdlc:intent</c>)</summary>
    [Term("sdlc:intent")]
    public Text? Intent { get; init; }

    /// <summary>What the step emphasises. (<c>sdlc:emphasis</c>)</summary>
    [Term("sdlc:emphasis")]
    public Text? Emphasis { get; init; }

    /// <summary>The content keys the step carries. (<c>sdlc:references</c>)</summary>
    [Term("sdlc:references")]
    public ImmutableArray<ElementIri> References { get; init; } = [];

    /// <summary>The WCAG criteria the step must satisfy, by W3C IRI (§3.2.3). (<c>sdlc:mustSatisfy</c>)</summary>
    [Term("sdlc:mustSatisfy")]
    public ImmutableArray<VocabularyIri> MustSatisfy { get; init; } = [];
}
