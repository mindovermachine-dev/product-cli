using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>decide and evolve for one aggregate; only the logic is authored, held by digest (§3.3). (<c>sdlc:Decider</c>)</summary>
[NodeKind("sdlc:Decider")]
public sealed partial record Decider : WhatElement
{
    /// <summary>The aggregate the Decider decides for. (<c>sdlc:decidesFor</c>)</summary>
    [Term("sdlc:decidesFor")]
    public ElementIri? DecidesFor { get; init; }

    /// <summary>The commands the Decider handles. (<c>sdlc:handles</c>)</summary>
    [Term("sdlc:handles")]
    public ImmutableArray<ElementIri> Handles { get; init; } = [];

    /// <summary>The fields of state or claims a rejection or emission reads. (<c>sdlc:reads</c>)</summary>
    [Term("sdlc:reads")]
    public ImmutableArray<ElementIri> Reads { get; init; } = [];

    /// <summary>The invariants the Decider can reject with. (<c>sdlc:rejects</c>)</summary>
    [Term("sdlc:rejects")]
    public ImmutableArray<ElementIri> Rejects { get; init; } = [];

    /// <summary>The sha256: digest of the decision logic (DDD-dec-63 §6). (<c>sdlc:logic</c>)</summary>
    [Term("sdlc:logic")]
    public Text? Logic { get; init; }

    /// <summary>The logic artefact's media type. (<c>sdlc:logicMediaType</c>)</summary>
    [Term("sdlc:logicMediaType")]
    public Text? LogicMediaType { get; init; }
}
