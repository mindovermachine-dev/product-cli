namespace ProductCli.Vocabulary.Kinds;

/// <summary>A kind of authenticated subject of the product, with a nature and claims (§3.7). (<c>sdlc:SubjectKind</c>)</summary>
[NodeKind("sdlc:SubjectKind", Cli = "subject-kind")]
public sealed partial record SubjectKind : WhatElement
{
    /// <summary>sdlc:natureHuman, sdlc:natureProcess or sdlc:natureExternal. (<c>sdlc:nature</c>)</summary>
    [Term("sdlc:nature")]
    public VocabularyIri? Nature { get; init; }

    /// <summary>Who the subjects are. (<c>sdlc:definition</c>)</summary>
    [Term("sdlc:definition")]
    public Text? Definition { get; init; }

    /// <summary>The name the subject kind carries on the wire. (<c>sdlc:wireName</c>)</summary>
    [Term("sdlc:wireName")]
    public Text? WireName { get; init; }
}
