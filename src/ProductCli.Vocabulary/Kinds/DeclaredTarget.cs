using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>A design system at an edition, or a content store with its locales (DDD-dec-57). (<c>sdlc:DeclaredTarget</c>)</summary>
[NodeKind("sdlc:DeclaredTarget", Cli = "declared-target")]
public sealed partial record DeclaredTarget : WhatElement
{
    /// <summary>design-system or content-store. (<c>sdlc:targetKind</c>)</summary>
    [Term("sdlc:targetKind")]
    public Text? TargetKind { get; init; }

    /// <summary>A dpp/1 reference to the target's vocabulary edition record. (<c>sdlc:edition</c>)</summary>
    [Term("sdlc:edition")]
    public Text? Edition { get; init; }

    /// <summary>The content store's locales, as BCP 47 tags. (<c>sdlc:locale</c>)</summary>
    [Term("sdlc:locale")]
    public ImmutableArray<Text> Locale { get; init; } = [];
}
