namespace ProductCli.Vocabulary.Kinds;

/// <summary>Standing, authored words a screen carries, by key with a declared role; within the product or a system (§3.2.1). (<c>sdlc:ContentKey</c>)</summary>
[NodeKind("sdlc:ContentKey", Cli = "content-key")]
public sealed partial record ContentKey : WhatElement
{
    /// <summary>The key's role: heading, body, help, legal and so on. (<c>sdlc:role</c>)</summary>
    [Term("sdlc:role")]
    public Text? Role { get; init; }
}
