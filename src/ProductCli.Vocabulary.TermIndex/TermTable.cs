using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace ProductCli.Vocabulary.TermIndex;

/// <summary>
/// The term table (ADR-0018 D3): one line per fact the generator needs, tab
/// separated, sorted, so the same edition gives the same bytes.
/// <list type="bullet">
/// <item><c>class</c>, the IRI, then each direct <c>rdfs:subClassOf</c> IRI</item>
/// <item><c>property</c>, the IRI, <c>object</c> or <c>datatype</c>, the <c>rdfs:domain</c> and <c>rdfs:range</c> IRIs or <c>-</c></item>
/// <item><c>individual</c>, the IRI, its class</item>
/// <item><c>path</c>, an IRI some shape names as <c>sh:path</c></item>
/// <item><c>shape</c>, the shape IRI, <c>targetClass</c> or <c>targetSubjectsOf</c>, the target IRI</item>
/// </list>
/// </summary>
internal static class TermTable
{
    private const string Rdf = "http://www.w3.org/1999/02/22-rdf-syntax-ns#";
    private const string Rdfs = "http://www.w3.org/2000/01/rdf-schema#";
    private const string Owl = "http://www.w3.org/2002/07/owl#";
    private const string Sh = "http://www.w3.org/ns/shacl#";

    private const string Type = Rdf + "type";

    internal static string Write(Edition edition)
    {
        IReadOnlyList<Statement> all = edition.Statements;
        SortedSet<string> lines = new(StringComparer.Ordinal);

        HashSet<string> classes = new(StringComparer.Ordinal);
        HashSet<string> objectProperties = new(StringComparer.Ordinal);
        HashSet<string> datatypeProperties = new(StringComparer.Ordinal);
        foreach (Statement s in all.Where(s => s.Predicate.Text == Type && s.Subject.IsIri && s.Object.IsIri))
        {
            switch (s.Object.Text)
            {
                case Owl + "Class":
                case Rdfs + "Class":
                    classes.Add(s.Subject.Text);
                    break;
                case Owl + "ObjectProperty":
                    objectProperties.Add(s.Subject.Text);
                    break;
                case Owl + "DatatypeProperty":
                    datatypeProperties.Add(s.Subject.Text);
                    break;
                default:
                    break;
            }
        }

        foreach (string c in classes)
        {
            IEnumerable<string> supers = Objects(all, c, Rdfs + "subClassOf").Order(StringComparer.Ordinal);
            lines.Add(Line("class", [c, .. supers]));
        }

        foreach (string p in objectProperties.Concat(datatypeProperties))
        {
            if (objectProperties.Contains(p) && datatypeProperties.Contains(p))
            {
                throw new System.IO.InvalidDataException($"{p} is declared both an object and a datatype property.");
            }

            string kind = objectProperties.Contains(p) ? "object" : "datatype";
            lines.Add(Line("property", [p, kind, Single(all, p, Rdfs + "domain"), Single(all, p, Rdfs + "range")]));
        }

        foreach (Statement s in all.Where(s => s.Predicate.Text == Type && s.Subject.IsIri && s.Object.IsIri && classes.Contains(s.Object.Text)))
        {
            lines.Add(Line("individual", [s.Subject.Text, s.Object.Text]));
        }

        foreach (Statement s in all.Where(s => s.Predicate.Text == Sh + "path" && s.Object.IsIri))
        {
            lines.Add(Line("path", [s.Object.Text]));
        }

        foreach (Statement s in all.Where(s => s.Subject.IsIri && s.Object.IsIri))
        {
            if (s.Predicate.Text == Sh + "targetClass")
            {
                lines.Add(Line("shape", [s.Subject.Text, "targetClass", s.Object.Text]));
            }
            else if (s.Predicate.Text == Sh + "targetSubjectsOf")
            {
                lines.Add(Line("shape", [s.Subject.Text, "targetSubjectsOf", s.Object.Text]));
            }
        }

        StringBuilder table = new();
        table.Append("# The sdlc: term table (ADR-0018 D3). Written at build time from the embedded edition; never committed.\n");
        foreach (string line in lines)
        {
            table.Append(line).Append('\n');
        }

        return table.ToString();
    }

    private static IEnumerable<string> Objects(IReadOnlyList<Statement> all, string subject, string predicate) =>
        all.Where(s => s.Subject.IsIri && s.Subject.Text == subject && s.Predicate.Text == predicate && s.Object.IsIri)
           .Select(s => s.Object.Text);

    private static string Single(IReadOnlyList<Statement> all, string subject, string predicate)
    {
        string[] found = [.. Objects(all, subject, predicate).Distinct(StringComparer.Ordinal)];
        return found.Length switch
        {
            0 => "-",
            1 => found[0],
            _ => throw new System.IO.InvalidDataException(string.Create(CultureInfo.InvariantCulture, $"{subject} has {found.Length} values of {predicate}; the table takes one.")),
        };
    }

    private static string Line(string kind, IEnumerable<string> fields) => kind + "\t" + string.Join('\t', fields);
}
