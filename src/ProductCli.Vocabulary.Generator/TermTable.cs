using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace ProductCli.Vocabulary.Generator;

/// <summary>
/// The term table the term index writes from the edition (ADR-0018 D3): the
/// classes, the properties, the individuals, the shape paths and the shape
/// targets. Lines, not Turtle: this generator reads no RDF syntax.
/// </summary>
internal sealed class TermTable
{
    internal const string Sdlc = "https://decision-driven-design.dk/ns/sdlc#";
    internal const string Rdfs = "http://www.w3.org/2000/01/rdf-schema#";
    internal const string WhatElement = Sdlc + "WhatElement";

    private readonly Dictionary<string, ImmutableArray<string>> _superclasses = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (bool IsObject, string Domain, string Range)> _properties = new(StringComparer.Ordinal);
    private readonly HashSet<string> _paths = new(StringComparer.Ordinal);
    private readonly List<(string Shape, string Target, string Iri)> _shapes = [];

    private TermTable()
    {
    }

    internal static TermTable Parse(string text)
    {
        TermTable table = new();
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.TrimEnd('\r');
            if (line.Length == 0 || line[0] == '#')
            {
                continue;
            }

            string[] f = line.Split('\t');
            switch (f[0])
            {
                case "class":
                    table._superclasses[f[1]] = [.. f.Skip(2)];
                    break;
                case "property" when f.Length == 5:
                    table._properties[f[1]] = (f[2] == "object", f[3], f[4]);
                    break;
                case "path":
                    table._paths.Add(f[1]);
                    break;
                case "shape" when f.Length == 4:
                    table._shapes.Add((f[1], f[2], f[3]));
                    break;
                default:
                    break;
            }
        }

        return table;
    }

    /// <summary>The classes that are node kinds: every class below <c>sdlc:WhatElement</c>, which is not one itself.</summary>
    internal ImmutableArray<string> Kinds() =>
        [.. _superclasses.Keys.Where(IsKind).OrderBy(k => k, StringComparer.Ordinal)];

    internal bool IsKind(string classIri) => classIri != WhatElement && Ancestors(classIri).Contains(WhatElement);

    internal bool IsClass(string iri) => _superclasses.ContainsKey(iri);

    /// <summary>The class and every class above it.</summary>
    internal ImmutableHashSet<string> Ancestors(string classIri)
    {
        HashSet<string> seen = new(StringComparer.Ordinal);
        Stack<string> open = new();
        open.Push(classIri);
        while (open.Count > 0)
        {
            string c = open.Pop();
            if (seen.Add(c) && _superclasses.TryGetValue(c, out ImmutableArray<string> supers))
            {
                foreach (string s in supers)
                {
                    open.Push(s);
                }
            }
        }

        return [.. seen];
    }

    internal bool TryGetProperty(string iri, out (bool IsObject, string Domain, string Range) property) => _properties.TryGetValue(iri, out property);

    internal bool IsPath(string iri) => _paths.Contains(iri);

    /// <summary>The shape binding (ADR-0018 D3): shapes targeting the class or a class above it, and shapes targeting subjects of a carried property.</summary>
    internal ImmutableArray<string> Shapes(string classIri, IEnumerable<string> carried)
    {
        ImmutableHashSet<string> ancestors = Ancestors(classIri);
        HashSet<string> properties = new(carried, StringComparer.Ordinal);
        return [.. _shapes
            .Where(s => (s.Target == "targetClass" && ancestors.Contains(s.Iri)) || (s.Target == "targetSubjectsOf" && properties.Contains(s.Iri)))
            .Select(s => s.Shape)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(s => s, StringComparer.Ordinal)];
    }

    /// <summary>Expands a compact IRI with the two prefixes the records use; null for any other prefix.</summary>
    internal static string? Expand(string compact)
    {
        int colon = compact.IndexOf(':');
        if (colon < 0)
        {
            return null;
        }

        string local = compact.Substring(colon + 1);
        return compact.Substring(0, colon) switch
        {
            "sdlc" => Sdlc + local,
            "rdfs" => Rdfs + local,
            _ => null,
        };
    }
}
