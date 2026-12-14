using System;
using System.Collections.Immutable;
using ProductCli.Vocabulary.Graph;
using ProductCli.Vocabulary.Kinds;

namespace ProductCli.Vocabulary;

/// <summary>
/// One node kind of the edition, as the kind registry holds it (ADR-0005 D2):
/// its class, its name for <c>product domain new</c>, its record, and its
/// shape binding. Made only by generated code.
/// </summary>
public sealed class NodeKind
{
    private readonly Func<Description, WhatElement> _read;
    private readonly Action<WhatElement, GraphWriter> _write;

    internal NodeKind(VocabularyIri classIri, Text? cliName, Type record, ImmutableArray<VocabularyIri> shapes, Func<Description, WhatElement> read, Action<WhatElement, GraphWriter> write)
    {
        ClassIri = classIri;
        CliName = cliName;
        Record = record;
        Shapes = shapes;
        _read = read;
        _write = write;
    }

    /// <summary>The kind's class in the edition.</summary>
    public VocabularyIri ClassIri { get; }

    /// <summary>The kind's name for <c>product domain new</c> (definition chapter 3), or none for a kind another verb writes.</summary>
    public Text? CliName { get; }

    /// <summary>The kind's record.</summary>
    public Type Record { get; }

    /// <summary>
    /// The shape binding: the edition's shapes that target the kind's class,
    /// directly or through <c>rdfs:subClassOf</c>, or that target the subjects
    /// of a property the record carries. Sorted by IRI.
    /// </summary>
    public ImmutableArray<VocabularyIri> Shapes { get; }

    internal WhatElement Read(Description description) => _read(description);

    internal void Write(WhatElement element, GraphWriter graph) => _write(element, graph);
}
