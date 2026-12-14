using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ProductCli.Vocabulary.Kinds;
using Xunit;

namespace ProductCli.Vocabulary.Tests;

/// <summary>
/// ADR-0005 D2 and D3, ADR-0018 D1 and D3: the generated registry against the
/// edition, read here a second way, with Varve.Turtle over the embedded files
/// rather than through the term index, so that the two cannot be wrong alike.
/// </summary>
public sealed class RegistryTests
{
    private const string Sdlc = "https://decision-driven-design.dk/ns/sdlc#";
    private const string Rdfs = "http://www.w3.org/2000/01/rdf-schema#";
    private const string Sh = "http://www.w3.org/ns/shacl#";

    /// <summary>The definition's chapter 3, "Node kinds for domain new", at decision-driven-design 4439825.</summary>
    private static readonly string[] DomainNewKinds =
    [
        "entity", "value-object", "field", "relation", "invariant", "context", "mapping", "reference-data", "event", "command", "view", "trigger",
        "ui-step", "interaction", "state-annotation", "content-key", "flow", "system", "context-of-use", "declared-target", "journey", "subject-kind", "quality-demand",
    ];

    private static readonly List<(string S, string P, string O)> Ontology = Read(SdlcEdition.OpenOntology);
    private static readonly List<(string S, string P, string O)> Shapes = Read(SdlcEdition.OpenShapes);

    /// <summary>The registry holds exactly the edition's kinds: every class below sdlc:WhatElement, 33 in edition 1.</summary>
    [Fact]
    public void TheRegistryHoldsExactlyTheEditionsKinds()
    {
        string[] editionKinds = [.. Ontology.Select(t => t.S).Distinct().Where(c => c != Sdlc + "WhatElement" && Ancestors(c).Contains(Sdlc + "WhatElement")).Order(StringComparer.Ordinal)];

        Assert.Equal(33, editionKinds.Length);
        Assert.Equal(editionKinds, KindRegistry.All.Select(k => k.ClassIri.Value));
    }

    /// <summary>The names for <c>product domain new</c> are the definition's 23, and no other.</summary>
    [Fact]
    public void TheCliNamesAreTheDefinitionsList()
    {
        Assert.Equal(DomainNewKinds.Order(StringComparer.Ordinal), KindRegistry.All.Where(k => k.CliName is not null).Select(k => k.CliName!.Value.Value).Order(StringComparer.Ordinal));
        Assert.All(DomainNewKinds, name => Assert.Equal(name, KindRegistry.ForCliName(new Text(name))!.CliName!.Value.Value));
    }

    /// <summary>Every kind is found by its class, and every record deriving from WhatElement is a kind's.</summary>
    [Fact]
    public void EveryRecordIsOneKindsAndEveryKindIsFoundByItsClass()
    {
        Type[] records = [.. typeof(WhatElement).Assembly.GetTypes().Where(t => t.IsSealed && typeof(WhatElement).IsAssignableFrom(t)).OrderBy(t => t.FullName, StringComparer.Ordinal)];

        Assert.Equal(records, KindRegistry.All.Select(k => k.Record).OrderBy(t => t.FullName, StringComparer.Ordinal));
        Assert.All(KindRegistry.All, k => Assert.Same(k, KindRegistry.ForClass(k.ClassIri)));
        Assert.Null(KindRegistry.ForClass(new VocabularyIri(Sdlc + "State")));
    }

    /// <summary>Each kind's shape binding is the shapes that target its class or a class above it, or the subjects of a property its record carries.</summary>
    [Fact]
    public void EachShapeBindingIsTheEditionsTargets()
    {
        foreach (NodeKind kind in KindRegistry.All)
        {
            HashSet<string> ancestors = Ancestors(kind.ClassIri.Value);
            HashSet<string> carried = Carried(kind.Record);
            string[] expected = [.. Shapes
                .Where(t => (t.P == Sh + "targetClass" && ancestors.Contains(t.O)) || (t.P == Sh + "targetSubjectsOf" && carried.Contains(t.O)))
                .Select(t => t.S)
                .Distinct()
                .Order(StringComparer.Ordinal)];

            Assert.NotEmpty(expected);
            Assert.Equal(expected, kind.Shapes.Select(s => s.Value));
        }
    }

    private static List<(string S, string P, string O)> Read(Func<Stream> open)
    {
        using Stream stream = open();
        return Rdf.Triples(stream);
    }

    private static HashSet<string> Ancestors(string classIri)
    {
        HashSet<string> seen = [];
        Stack<string> open = new([classIri]);
        while (open.Count > 0)
        {
            string c = open.Pop();
            if (seen.Add(c))
            {
                foreach ((string _, string _, string super) in Ontology.Where(t => t.S == c && t.P == Rdfs + "subClassOf"))
                {
                    open.Push(super);
                }
            }
        }

        return seen;
    }

    /// <summary>The terms a record carries, read from its properties' [Term] attributes, its base's included.</summary>
    private static HashSet<string> Carried(Type record) =>
        [.. record.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .SelectMany(p => p.CustomAttributes)
            .Where(a => a.AttributeType.Name == "TermAttribute")
            .Select(a => (string)a.ConstructorArguments[0].Value!)
            .Select(c => c.StartsWith("sdlc:", StringComparison.Ordinal) ? Sdlc + c[5..] : Rdfs + c[5..])];
}
