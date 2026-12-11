namespace ProductCli.Vocabulary.Kinds;

/// <summary>A named, optionally typed field, within its entity, value object, command, event, subject kind or View (chapter 3, "Elements within an owner"). (<c>sdlc:Field</c>)</summary>
[NodeKind("sdlc:Field", Cli = "field")]
public sealed partial record Field : WhatElement
{
    /// <summary>The field's datatype: one of the five xsd: datatypes of §3.2. (<c>sdlc:fieldType</c>)</summary>
    [Term("sdlc:fieldType")]
    public VocabularyIri? FieldType { get; init; }

    /// <summary>Whether the field is set-valued; only a claim may be (§3.7). (<c>sdlc:setValued</c>)</summary>
    [Term("sdlc:setValued")]
    public Flag? SetValued { get; init; }

    /// <summary>The reference data the field's values are drawn from. (<c>sdlc:valuesFrom</c>)</summary>
    [Term("sdlc:valuesFrom")]
    public ElementIri? ValuesFrom { get; init; }

    /// <summary>The name the field carries on the wire (what.md §6). (<c>sdlc:wireName</c>)</summary>
    [Term("sdlc:wireName")]
    public Text? WireName { get; init; }
}
