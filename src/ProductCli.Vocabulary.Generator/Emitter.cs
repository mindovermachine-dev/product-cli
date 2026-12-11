using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;

namespace ProductCli.Vocabulary.Generator;

/// <summary>Checks the records against the term table (ADR-0005 D3), and writes the generated code for those that agree (ADR-0005 D2).</summary>
internal static class Emitter
{
    private const string Graph = "global::ProductCli.Vocabulary.Graph";
    private const string Terms = Graph + ".Terms";
    private const string Immutable = "global::System.Collections.Immutable.ImmutableArray";
    private const string RdfTerm = "global::Varve.Rdf.RdfTerm";
    private const string RdfType = "http://www.w3.org/1999/02/22-rdf-syntax-ns#type";
    private const string Model = "global::" + KindGenerator.Kinds;

    internal static void Run(SourceProductionContext spc, ImmutableArray<RecordModel> kinds, ImmutableArray<RecordModel> values, string? tableText)
    {
        if (tableText is null)
        {
            spc.ReportDiagnostic(Diagnostic.Create(Diagnostics.NoTermTable, Location.None));
            return;
        }

        TermTable table = TermTable.Parse(tableText);
        List<(RecordModel Record, string ClassIri)> goodKinds = [];
        Dictionary<string, RecordModel> byClass = new(StringComparer.Ordinal);
        Dictionary<string, RecordModel> byCli = new(StringComparer.Ordinal);

        foreach (RecordModel kind in kinds.OrderBy(k => k.FullName, StringComparer.Ordinal))
        {
            bool good = CheckProperties(spc, table, kind);
            string? classIri = TermTable.Expand(kind.CompactClassIri);
            if (classIri is null || !table.IsKind(classIri))
            {
                spc.ReportDiagnostic(Diagnostic.Create(Diagnostics.NotAKind, kind.Place.ToLocation(), kind.Name, kind.CompactClassIri, classIri ?? kind.CompactClassIri));
                continue;
            }

            if (byClass.TryGetValue(classIri, out RecordModel? other))
            {
                spc.ReportDiagnostic(Diagnostic.Create(Diagnostics.Duplicate, kind.Place.ToLocation(), other.Name, kind.Name, kind.CompactClassIri));
                continue;
            }

            byClass.Add(classIri, kind);
            if (kind.Cli is string cli)
            {
                if (byCli.TryGetValue(cli, out RecordModel? named))
                {
                    spc.ReportDiagnostic(Diagnostic.Create(Diagnostics.Duplicate, kind.Place.ToLocation(), named.Name, kind.Name, "the name \"" + cli + "\""));
                    continue;
                }

                byCli.Add(cli, kind);
            }

            if (good)
            {
                goodKinds.Add((kind, classIri));
                spc.AddSource(kind.Name + ".Kind.g.cs", KindSource(kind, classIri));
            }
        }

        foreach (RecordModel value in values.OrderBy(v => v.FullName, StringComparer.Ordinal))
        {
            if (CheckProperties(spc, table, value))
            {
                spc.AddSource(value.Name + ".Value.g.cs", ValueSource(value));
            }
        }

        string[] missing = [.. table.Kinds().Where(k => !byClass.ContainsKey(k)).Select(Compact)];
        if (missing.Length > 0)
        {
            spc.ReportDiagnostic(Diagnostic.Create(Diagnostics.MissingKinds, Location.None, string.Join(", ", missing)));
        }

        spc.AddSource("KindRegistry.g.cs", RegistrySource(table, goodKinds));
    }

    private static bool CheckProperties(SourceProductionContext spc, TermTable table, RecordModel record)
    {
        bool good = true;
        foreach (TermProperty p in record.Properties)
        {
            string? iri = TermTable.Expand(p.CompactIri);
            bool declared = false;
            (bool IsObject, string Domain, string Range) term = default;
            if (iri is not null)
            {
                declared = table.TryGetProperty(iri, out term);
            }

            if (iri is null || (!declared && !table.IsPath(iri)))
            {
                spc.ReportDiagnostic(Diagnostic.Create(Diagnostics.UnknownTerm, p.Place.ToLocation(), record.Name, p.Name, p.CompactIri));
                good = false;
                continue;
            }

            string? expected = Expected(table, p, declared, term);
            if (expected is not null)
            {
                spc.ReportDiagnostic(Diagnostic.Create(Diagnostics.WrongType, p.Place.ToLocation(), record.Name, p.Name, p.DeclaredType, p.CompactIri, expected));
                good = false;
            }
        }

        return good;
    }

    /// <summary>Null when the property's type fits its term; otherwise what the term takes.</summary>
    private static string? Expected(TermTable table, TermProperty p, bool declared, (bool IsObject, string Domain, string Range) term)
    {
        const string Shapes = ", as T? for one value, ImmutableArray<T> for a set, or ImmutableArray<T>? with Ordered = true for an RDF list";
        string literal;
        if (!declared)
        {
            literal = "a literal (Text or Literal)";
            return p.Shape == ValueShape.Unsupported || (p.Category is not (ValueCategory.Text or ValueCategory.Literal)) ? literal + Shapes : ShapeProblem(p, Shapes);
        }

        if (term.IsObject)
        {
            string range = term.Range;
            bool open = range == "-";
            bool element = open || range == TermTable.WhatElement || table.IsKind(range);
            bool vocabulary = open || (!element);
            string takes = open
                ? "an IRI or a value record (ElementIri, VocabularyIri, or a [ValueNode] record)"
                : element ? "an element IRI (ElementIri), its range being " + Compact(range) : "a vocabulary IRI (VocabularyIri), its range being " + Compact(range);
            bool fits = p.Category switch
            {
                ValueCategory.ElementIri => element,
                ValueCategory.VocabularyIri => vocabulary,
                ValueCategory.Node => open,
                _ => false,
            };
            return fits ? ShapeProblem(p, Shapes) : takes + Shapes;
        }

        (ValueCategory want, string name) = term.Range switch
        {
            "http://www.w3.org/2001/XMLSchema#string" => (ValueCategory.Text, "an xsd:string literal (Text)"),
            "http://www.w3.org/2001/XMLSchema#boolean" => (ValueCategory.Flag, "an xsd:boolean literal (Flag)"),
            "-" => (ValueCategory.Literal, "a literal of any datatype (Literal)"),
            _ => (ValueCategory.Unsupported, "a literal of " + Compact(term.Range) + ", which no value type carries yet"),
        };
        return p.Category == want && want != ValueCategory.Unsupported ? ShapeProblem(p, Shapes) : name + Shapes;
    }

    private static string? ShapeProblem(TermProperty p, string shapes) => p.Shape switch
    {
        ValueShape.Unsupported => "one of its value types" + shapes,
        ValueShape.List when !p.Ordered => "an RDF list only with Ordered = true" + shapes,
        ValueShape.One or ValueShape.Many when p.Ordered => "ImmutableArray<T>? when Ordered = true" + shapes,
        _ => null,
    };

    private static string KindSource(RecordModel kind, string classIri)
    {
        StringBuilder s = Header(kind);
        s.Append("    /// <summary>The kind's class in the edition.</summary>\n");
        s.Append("    internal const string KindClassIri = ").Append(Quote(classIri)).Append(";\n\n");
        s.Append("    /// <summary>Reads the element described by <paramref name=\"d\"/>; every triple of it is taken, or the read fails.</summary>\n");
        s.Append("    internal static ").Append(kind.FullName).Append(" ReadFrom(").Append(Graph).Append(".Description d)\n    {\n");
        s.Append("        d.Type(KindClassIri);\n");
        s.Append("        ").Append(kind.FullName).Append(" result = new()\n        {\n");
        s.Append("            Iri = ").Append(Terms).Append(".ToElementIri(d.Subject, ").Append(Quote(RdfType)).Append("),\n");
        AppendReads(s, kind);
        s.Append("        };\n        d.Done();\n        return result;\n    }\n\n");
        s.Append("    /// <summary>Writes the element's triples.</summary>\n");
        s.Append("    internal void WriteTo(").Append(Graph).Append(".GraphWriter w)\n    {\n");
        s.Append("        ").Append(RdfTerm).Append(" s = w.Iri(this.Iri.Value);\n");
        s.Append("        w.Add(s, ").Append(Quote(RdfType)).Append(", w.Iri(KindClassIri));\n");
        AppendWrites(s, kind);
        s.Append("    }\n}\n");
        return s.ToString();
    }

    private static string ValueSource(RecordModel value)
    {
        StringBuilder s = Header(value);
        s.Append("    /// <summary>Reads the value described by <paramref name=\"d\"/>, a blank node; every triple of it is taken, or the read fails.</summary>\n");
        s.Append("    internal static ").Append(value.FullName).Append(" ReadFrom(").Append(Graph).Append(".Description d)\n    {\n");
        s.Append("        ").Append(value.FullName).Append(" result = new()\n        {\n");
        AppendReads(s, value);
        s.Append("        };\n        d.Done();\n        return result;\n    }\n\n");
        s.Append("    /// <summary>Writes the value as a new blank node, and returns it.</summary>\n");
        s.Append("    internal ").Append(RdfTerm).Append(" WriteTo(").Append(Graph).Append(".GraphWriter w)\n    {\n");
        s.Append("        ").Append(RdfTerm).Append(" s = w.NewBlankNode();\n");
        AppendWrites(s, value);
        s.Append("        return s;\n    }\n}\n");
        return s.ToString();
    }

    private static StringBuilder Header(RecordModel record)
    {
        StringBuilder s = new();
        s.Append("// <auto-generated/>\n// The node-kind generator (ADR-0005 D2, ADR-0018), from ").Append(record.Name).Append(" and the sdlc: term table.\n");
        s.Append("#nullable enable\n\nnamespace ").Append(KindGenerator.Kinds).Append(";\n\n");
        s.Append("partial record ").Append(record.Name).Append("\n{\n");
        return s;
    }

    private static void AppendReads(StringBuilder s, RecordModel record)
    {
        int i = 0;
        foreach (TermProperty p in record.Properties)
        {
            string iri = Quote(TermTable.Expand(p.CompactIri)!);
            string v = "v" + i++;
            string convert = Convert(p, v, iri);
            s.Append("            ").Append(p.Name).Append(" = ");
            switch (p.Shape)
            {
                case ValueShape.One:
                    s.Append("d.One(").Append(iri).Append(") is { } ").Append(v).Append(" ? ").Append(convert).Append(" : null,\n");
                    break;
                case ValueShape.Many:
                    s.Append(Immutable).Append(".CreateRange(d.Many(").Append(iri).Append("), ").Append(v).Append(" => ").Append(convert).Append("),\n");
                    break;
                case ValueShape.List:
                    s.Append("d.List(").Append(iri).Append(") is { } l").Append(v).Append(" ? ").Append(Immutable).Append(".CreateRange(l").Append(v).Append(", ").Append(v).Append(" => ").Append(convert).Append(") : null,\n");
                    break;
                default:
                    throw new InvalidOperationException(p.Name + " has no shape; CheckProperties refuses it first.");
            }
        }
    }

    private static string Convert(TermProperty p, string v, string iri) => p.Category switch
    {
        ValueCategory.ElementIri => Terms + ".ToElementIri(" + v + ", " + iri + ")",
        ValueCategory.VocabularyIri => Terms + ".ToVocabularyIri(" + v + ", " + iri + ")",
        ValueCategory.Text => Terms + ".ToText(" + v + ", " + iri + ")",
        ValueCategory.Flag => Terms + ".ToFlag(" + v + ", " + iri + ")",
        ValueCategory.Literal => Terms + ".ToLiteral(" + v + ", " + iri + ")",
        ValueCategory.Node => p.ElementType + ".ReadFrom(d.Graph.Node(" + v + ", " + iri + "))",
        _ => throw new InvalidOperationException(p.Name + " has no category; CheckProperties refuses it first."),
    };

    private static void AppendWrites(StringBuilder s, RecordModel record)
    {
        foreach (TermProperty p in record.Properties)
        {
            string iri = Quote(TermTable.Expand(p.CompactIri)!);
            string term = p.Category == ValueCategory.Node ? "n => n.WriteTo(w)" : "static v => " + Terms + ".Of(v)";
            string method = p.Shape switch
            {
                ValueShape.One => p.Category == ValueCategory.Node ? "OneNode" : "OneValue",
                ValueShape.Many => "Many",
                _ => "List",
            };
            s.Append("        w.").Append(method).Append("(s, ").Append(iri).Append(", this.").Append(p.Name).Append(", ").Append(term).Append(");\n");
        }
    }

    private static string RegistrySource(TermTable table, List<(RecordModel Record, string ClassIri)> kinds)
    {
        List<(RecordModel Record, string ClassIri)> ordered = [.. kinds.OrderBy(k => k.ClassIri, StringComparer.Ordinal)];
        StringBuilder s = new();
        s.Append("// <auto-generated/>\n// The node-kind generator (ADR-0005 D2, ADR-0018): the kind registry and the shape binding.\n");
        s.Append("#nullable enable\n\nnamespace ProductCli.Vocabulary;\n\n");
        s.Append("/// <summary>\n/// The kind registry (ADR-0005 D2): every node kind of the pinned edition, with\n/// its record, its name for <c>product domain new</c>, and its shape binding.\n/// Generated from the records alone; there is no other list of kinds.\n/// </summary>\n");
        s.Append("public static partial class KindRegistry\n{\n");
        s.Append("    /// <summary>Every node kind, ordered by class IRI.</summary>\n");
        s.Append("    public static ").Append(Immutable).Append("<global::ProductCli.Vocabulary.NodeKind> All { get; } =\n    [\n");
        foreach ((RecordModel record, string classIri) in ordered)
        {
            IEnumerable<string> carried = record.Properties.Select(p => TermTable.Expand(p.CompactIri)!);
            string shapes = string.Join(", ", table.Shapes(classIri, carried).Select(x => "new " + Model + ".VocabularyIri(" + Quote(x) + ")"));
            s.Append("        new global::ProductCli.Vocabulary.NodeKind(\n");
            s.Append("            new ").Append(Model).Append(".VocabularyIri(").Append(Quote(classIri)).Append("),\n");
            s.Append("            ").Append(record.Cli is null ? "null" : "new " + Model + ".Text(" + Quote(record.Cli) + ")").Append(",\n");
            s.Append("            typeof(").Append(record.FullName).Append("),\n");
            s.Append("            [").Append(shapes).Append("],\n");
            s.Append("            static d => ").Append(record.FullName).Append(".ReadFrom(d),\n");
            s.Append("            static (e, w) => ((").Append(record.FullName).Append(")e).WriteTo(w)),\n");
        }

        s.Append("    ];\n\n");
        s.Append("    /// <summary>The kind whose class is <paramref name=\"classIri\"/>, or null.</summary>\n");
        s.Append("    /// <param name=\"classIri\">A class IRI.</param>\n    /// <returns>The kind, or null when the class is no kind of the edition.</returns>\n");
        s.Append("    public static global::ProductCli.Vocabulary.NodeKind? ForClass(").Append(Model).Append(".VocabularyIri classIri) => classIri.Value switch\n    {\n");
        for (int i = 0; i < ordered.Count; i++)
        {
            s.Append("        ").Append(Quote(ordered[i].ClassIri)).Append(" => All[").Append(i).Append("],\n");
        }

        s.Append("        _ => null,\n    };\n\n");
        s.Append("    /// <summary>The kind <c>product domain new</c> names <paramref name=\"name\"/>, or null.</summary>\n");
        s.Append("    /// <param name=\"name\">A kind name of the definition's chapter 3.</param>\n    /// <returns>The kind, or null when no kind has that name.</returns>\n");
        s.Append("    public static global::ProductCli.Vocabulary.NodeKind? ForCliName(").Append(Model).Append(".Text name) => name.Value switch\n    {\n");
        for (int i = 0; i < ordered.Count; i++)
        {
            if (ordered[i].Record.Cli is string cli)
            {
                s.Append("        ").Append(Quote(cli)).Append(" => All[").Append(i).Append("],\n");
            }
        }

        s.Append("        _ => null,\n    };\n\n");
        s.Append("    /// <summary>The kind of <paramref name=\"element\"/>'s record.</summary>\n");
        s.Append("    internal static global::ProductCli.Vocabulary.NodeKind ForRecord(").Append(Model).Append(".WhatElement element) => element switch\n    {\n");
        for (int i = 0; i < ordered.Count; i++)
        {
            s.Append("        ").Append(ordered[i].Record.FullName).Append(" => All[").Append(i).Append("],\n");
        }

        s.Append("        _ => throw new global::System.ArgumentException(\"The element's record is of no node kind.\", nameof(element)),\n    };\n}\n");
        return s.ToString();
    }

    private static string Compact(string iri) =>
        iri.StartsWith(TermTable.Sdlc, StringComparison.Ordinal) ? "sdlc:" + iri.Substring(TermTable.Sdlc.Length)
        : iri.StartsWith("http://www.w3.org/2001/XMLSchema#", StringComparison.Ordinal) ? "xsd:" + iri.Substring(33)
        : iri;

    private static string Quote(string text) => "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
}
