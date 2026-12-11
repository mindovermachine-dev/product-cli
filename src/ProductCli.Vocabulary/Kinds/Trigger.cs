using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>What initiates a command: one source, acting as one subject kind (§3.2.0, §3.7). (<c>sdlc:Trigger</c>)</summary>
[NodeKind("sdlc:Trigger", Cli = "trigger")]
public sealed partial record Trigger : WhatElement
{
    /// <summary>The trigger's source: sdlc:sourceUser, sdlc:sourceExternal or sdlc:sourceAutomated. (<c>sdlc:source</c>)</summary>
    [Term("sdlc:source")]
    public VocabularyIri? Source { get; init; }

    /// <summary>The commands the trigger issues. (<c>sdlc:issues</c>)</summary>
    [Term("sdlc:issues")]
    public ImmutableArray<ElementIri> Issues { get; init; } = [];

    /// <summary>The Views an automated trigger watches. (<c>sdlc:watches</c>)</summary>
    [Term("sdlc:watches")]
    public ImmutableArray<ElementIri> Watches { get; init; } = [];

    /// <summary>The one source system a Translation's trigger reads events from. (<c>sdlc:translatesFrom</c>)</summary>
    [Term("sdlc:translatesFrom")]
    public ElementIri? TranslatesFrom { get; init; }

    /// <summary>The subject kind the trigger acts as. (<c>sdlc:subject</c>)</summary>
    [Term("sdlc:subject")]
    public ElementIri? Subject { get; init; }
}
