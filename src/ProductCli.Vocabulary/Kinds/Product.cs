namespace ProductCli.Vocabulary.Kinds;

/// <summary>The root of the What; its IRI is the product IRI P (DDD-dec-63 §1). (<c>sdlc:Product</c>)</summary>
[NodeKind("sdlc:Product")]
public sealed partial record Product : WhatElement
{
    /// <summary>What the product is for. (<c>sdlc:purpose</c>)</summary>
    [Term("sdlc:purpose")]
    public Text? Purpose { get; init; }
}
