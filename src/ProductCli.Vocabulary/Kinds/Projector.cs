using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>The executable fold of a View (§3.4). (<c>sdlc:Projector</c>)</summary>
[NodeKind("sdlc:Projector")]
public sealed partial record Projector : WhatElement
{
    /// <summary>The View the Projector folds for. (<c>sdlc:projectsFor</c>)</summary>
    [Term("sdlc:projectsFor")]
    public ElementIri? ProjectsFor { get; init; }

    /// <summary>The events the Projector folds. (<c>sdlc:folds</c>)</summary>
    [Term("sdlc:folds")]
    public ImmutableArray<ElementIri> Folds { get; init; } = [];

    /// <summary>The fields the fold is keyed by (§3.7). (<c>sdlc:keyedBy</c>)</summary>
    [Term("sdlc:keyedBy")]
    public ImmutableArray<ElementIri> KeyedBy { get; init; } = [];

    /// <summary>The sha256: digest of the fold. (<c>sdlc:logic</c>)</summary>
    [Term("sdlc:logic")]
    public Text? Logic { get; init; }

    /// <summary>The logic artefact's media type. (<c>sdlc:logicMediaType</c>)</summary>
    [Term("sdlc:logicMediaType")]
    public Text? LogicMediaType { get; init; }
}
