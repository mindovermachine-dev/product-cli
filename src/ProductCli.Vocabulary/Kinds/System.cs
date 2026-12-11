using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>A surface: one way the product is used (§3.2.5). (<c>sdlc:System</c>)</summary>
[NodeKind("sdlc:System", Cli = "system")]
public sealed partial record System : WhatElement
{
    /// <summary>What sort of thing the system is: application, website, service, CLI. (<c>sdlc:systemKind</c>)</summary>
    [Term("sdlc:systemKind")]
    public Text? SystemKind { get; init; }

    /// <summary>What the system is for. (<c>sdlc:purpose</c>)</summary>
    [Term("sdlc:purpose")]
    public Text? Purpose { get; init; }

    /// <summary>The whole domains the system references. (<c>sdlc:referencesDomain</c>)</summary>
    [Term("sdlc:referencesDomain")]
    public ImmutableArray<ElementIri> ReferencesDomain { get; init; } = [];

    /// <summary>The interaction classes the system targets (sdlc:GUI, sdlc:TUI). (<c>sdlc:targetsClass</c>)</summary>
    [Term("sdlc:targetsClass")]
    public ImmutableArray<VocabularyIri> TargetsClass { get; init; } = [];

    /// <summary>The contexts of use the system targets. (<c>sdlc:targetsContext</c>)</summary>
    [Term("sdlc:targetsContext")]
    public ImmutableArray<ElementIri> TargetsContext { get; init; } = [];
}
