namespace ProductCli.Vocabulary.Kinds;

/// <summary>A domain concept with identity, within a bounded context; may be an aggregate root. (<c>sdlc:Entity</c>)</summary>
[NodeKind("sdlc:Entity", Cli = "entity")]
public sealed partial record Entity : WhatElement
{
    /// <summary>What the entity is. (<c>sdlc:definition</c>)</summary>
    [Term("sdlc:definition")]
    public Text? Definition { get; init; }

    /// <summary>Whether the entity is an aggregate root. (<c>sdlc:isAggregateRoot</c>)</summary>
    [Term("sdlc:isAggregateRoot")]
    public Flag? IsAggregateRoot { get; init; }
}
