namespace ProductCli.Vocabulary.Kinds;

/// <summary>One key of a scope rule: a View field compared with a claim (§3.7). A blank node inside its owner's description, never an element (DDD-dec-63 §4).</summary>
[ValueNode]
public sealed partial record ScopeKey
{
    /// <summary>The View's field. (<c>sdlc:viewField</c>)</summary>
    [Term("sdlc:viewField")]
    public ElementIri? ViewField { get; init; }

    /// <summary>The subject kind's claim. (<c>sdlc:claim</c>)</summary>
    [Term("sdlc:claim")]
    public ElementIri? Claim { get; init; }

    /// <summary>equals or member-of. (<c>sdlc:operator</c>)</summary>
    [Term("sdlc:operator")]
    public Text? Operator { get; init; }
}
