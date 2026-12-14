namespace ProductCli.Vocabulary.Kinds;

/// <summary>One payload or claim binding: a field and its value (what.md §6.3.1). A blank node inside its owner's description, never an element (DDD-dec-63 §4).</summary>
[ValueNode]
public sealed partial record Binding
{
    /// <summary>The field. (<c>sdlc:field</c>)</summary>
    [Term("sdlc:field")]
    public ElementIri? Field { get; init; }

    /// <summary>The value, as written. (<c>sdlc:value</c>)</summary>
    [Term("sdlc:value")]
    public Literal? Value { get; init; }
}
