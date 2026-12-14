using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>An event (the record is <c>DomainEvent</c>, because CA1716 refuses a type named after a keyword): a business fact that happened and was recorded. (<c>sdlc:Event</c>)</summary>
[NodeKind("sdlc:Event", Cli = "event")]
public sealed partial record DomainEvent : WhatElement
{
    /// <summary>The name the event carries on the wire. (<c>sdlc:wireName</c>)</summary>
    [Term("sdlc:wireName")]
    public Text? WireName { get; init; }

    /// <summary>The entities the event changes. (<c>sdlc:changes</c>)</summary>
    [Term("sdlc:changes")]
    public ImmutableArray<ElementIri> Changes { get; init; } = [];

    /// <summary>The payload's fields, in order. (<c>sdlc:fieldOrder</c>)</summary>
    [Term("sdlc:fieldOrder", Ordered = true)]
    public ImmutableArray<ElementIri>? FieldOrder { get; init; }
}
