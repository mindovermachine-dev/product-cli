using System;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>
/// Marks a record as the one record of a node kind (ADR-0005 D1). The
/// generator reads it at compile time; nothing reads it at run time.
/// </summary>
/// <param name="classIri">The kind's class, compact (<c>sdlc:Entity</c>).</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
internal sealed class NodeKindAttribute(string classIri) : Attribute
{
    /// <summary>The kind's class, compact.</summary>
    public string ClassIri { get; } = classIri;

    /// <summary>The kind's name for <c>product domain new</c> (definition chapter 3), if it has one.</summary>
    public string? Cli { get; init; }
}

/// <summary>
/// Marks a record as a value inside an element's description: a blank node
/// (DDD-dec-63 §4), never an element (ADR-0018 D1).
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
internal sealed class ValueNodeAttribute : Attribute;

/// <summary>Maps a property to its term (ADR-0005 D1).</summary>
/// <param name="propertyIri">The term, compact (<c>sdlc:within</c>, <c>rdfs:label</c>).</param>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
internal sealed class TermAttribute(string propertyIri) : Attribute
{
    /// <summary>The term, compact.</summary>
    public string PropertyIri { get; } = propertyIri;

    /// <summary>True when the values are one RDF list, in order (<c>sdlc:fieldOrder</c>, <c>sdlc:given</c>, <c>sdlc:thenEmit</c>).</summary>
    public bool Ordered { get; init; }
}
