using Microsoft.CodeAnalysis;

namespace ProductCli.Vocabulary.Generator;

/// <summary>The generator's build errors (ADR-0005 D3, ADR-0018 D4). Each names what is wrong and where the record or the edition says otherwise.</summary>
internal static class Diagnostics
{
    private const string Category = "ProductCli.NodeKinds";

    internal static DiagnosticDescriptor NoTermTable { get; } = new(
        "PCLI0100",
        "The term table is missing",
        "The node-kind generator has no term table (sdlc-terms.txt among the additional files); it is written by ProductCli.Vocabulary.TermIndex before compile (ADR-0018 D3)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal static DiagnosticDescriptor NotAKind { get; } = new(
        "PCLI0101",
        "A record names no node kind of the edition",
        "{0} is marked [NodeKind(\"{1}\")], and {2} is not a class below sdlc:WhatElement in the pinned edition (ADR-0005 D3)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal static DiagnosticDescriptor UnknownTerm { get; } = new(
        "PCLI0102",
        "A property names a term the edition does not have",
        "{0}.{1} is mapped to \"{2}\", which the pinned edition neither declares as a property in ontology.ttl nor names as a sh:path in shapes.ttl (ADR-0005 D3, ADR-0018 D4)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal static DiagnosticDescriptor WrongType { get; } = new(
        "PCLI0103",
        "A property's type disagrees with its term",
        "{0}.{1} is declared {2}, and {3} takes {4} (ADR-0018 D4)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal static DiagnosticDescriptor MissingKinds { get; } = new(
        "PCLI0104",
        "A node kind of the edition has no record",
        "The pinned edition has node kinds with no record: {0}. Every kind is one record (ADR-0005 D1, D3; a warning there, an error under TreatWarningsAsErrors, ADR-0018 D1)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal static DiagnosticDescriptor Duplicate { get; } = new(
        "PCLI0105",
        "Two records claim one kind",
        "{0} and {1} both claim {2}; one kind is one record, and one name is one kind (ADR-0005 D1)",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);
}
