namespace ProductCli.Vocabulary.Kinds;

/// <summary>An irreducible computation specified by reference, an I/O contract and an oracle (§3.5). (<c>sdlc:NamedAlgorithm</c>)</summary>
[NodeKind("sdlc:NamedAlgorithm")]
public sealed partial record NamedAlgorithm : WhatElement
{
    /// <summary>The reference that specifies the algorithm. (<c>sdlc:specifiedByReference</c>)</summary>
    [Term("sdlc:specifiedByReference")]
    public Text? SpecifiedByReference { get; init; }

    /// <summary>The sha256: digest of the oracle's input/output pairs. (<c>sdlc:pinnedByOracle</c>)</summary>
    [Term("sdlc:pinnedByOracle")]
    public Text? PinnedByOracle { get; init; }
}
