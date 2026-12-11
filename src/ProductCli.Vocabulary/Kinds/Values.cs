using System;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>
/// The IRI of a What element (<c>what.md</c> §2.2): the product IRI P, or
/// <c>P/what/&lt;ULID&gt;</c>. An object property whose range is a kind
/// carries one. Its form is the shapes' to check (ADR-0018 D1), not this type's.
/// </summary>
/// <param name="Value">The absolute IRI.</param>
public readonly record struct ElementIri(string Value)
{
    /// <summary>The IRI.</summary>
    public string Value { get; } = Value ?? throw new ArgumentNullException(nameof(Value));

    /// <inheritdoc/>
    public override string ToString() => Value;
}

/// <summary>
/// The IRI of a term that is not a What element: an individual of the edition
/// (a trigger source, a nature, an AIO, an interaction class, a projection
/// state), an <c>xsd:</c> datatype, or a W3C criterion (ADR-0018 D1).
/// </summary>
/// <param name="Value">The absolute IRI.</param>
public readonly record struct VocabularyIri(string Value)
{
    /// <summary>The IRI.</summary>
    public string Value { get; } = Value ?? throw new ArgumentNullException(nameof(Value));

    /// <inheritdoc/>
    public override string ToString() => Value;
}

/// <summary>An <c>xsd:string</c> literal.</summary>
/// <param name="Value">The lexical form.</param>
public readonly record struct Text(string Value)
{
    /// <summary>The lexical form.</summary>
    public string Value { get; } = Value ?? throw new ArgumentNullException(nameof(Value));

    /// <inheritdoc/>
    public override string ToString() => Value;
}

/// <summary>An <c>xsd:boolean</c> literal, written <c>true</c> or <c>false</c>.</summary>
/// <param name="Value">The value.</param>
public readonly record struct Flag(bool Value);

/// <summary>
/// A literal of any datatype, for a property whose range the edition leaves
/// open (<c>sdlc:value</c>). The lexical form is kept as written: term
/// equality, never value equality.
/// </summary>
/// <param name="Lexical">The lexical form.</param>
/// <param name="Datatype">The datatype IRI; <c>xsd:string</c> for a plain literal.</param>
public readonly record struct Literal(Text Lexical, VocabularyIri Datatype);
