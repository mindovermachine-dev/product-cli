using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>An event in a scenario's given or then: the event, with its payload bindings. A blank node inside its owner's description, never an element (DDD-dec-63 §4).</summary>
[ValueNode]
public sealed partial record EventReference
{
    /// <summary>The event. (<c>sdlc:event</c>)</summary>
    [Term("sdlc:event")]
    public ElementIri? Event { get; init; }

    /// <summary>The payload bindings. (<c>sdlc:with</c>)</summary>
    [Term("sdlc:with")]
    public ImmutableArray<Binding> With { get; init; } = [];
}
