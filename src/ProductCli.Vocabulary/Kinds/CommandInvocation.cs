using System.Collections.Immutable;

namespace ProductCli.Vocabulary.Kinds;

/// <summary>A scenario's when: the command, its payload bindings and the subject it acts as. A blank node inside its owner's description, never an element (DDD-dec-63 §4).</summary>
[ValueNode]
public sealed partial record CommandInvocation
{
    /// <summary>The command. (<c>sdlc:command</c>)</summary>
    [Term("sdlc:command")]
    public ElementIri? Command { get; init; }

    /// <summary>The subject kind the command is issued as. (<c>sdlc:asSubject</c>)</summary>
    [Term("sdlc:asSubject")]
    public ElementIri? AsSubject { get; init; }

    /// <summary>The payload and claim bindings. (<c>sdlc:with</c>)</summary>
    [Term("sdlc:with")]
    public ImmutableArray<Binding> With { get; init; } = [];
}
