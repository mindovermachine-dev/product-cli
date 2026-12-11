using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProductCli.Vocabulary;

namespace ProductCli.Lift.Tests;

/// <summary>
/// The patterns the lift tests check against, read from the embedded edition's
/// shapes.ttl (ADR-0015), never retyped here.
/// </summary>
internal static class EditionShapes
{
    private const string Sh = "http://www.w3.org/ns/shacl#";

    private static readonly Lazy<List<Triple>> Shapes = new(() =>
    {
        using Stream stream = SdlcEdition.OpenShapes();
        using MemoryStream bytes = new();
        stream.CopyTo(bytes);
        return LiftInput.Parse(bytes.ToArray());
    });

    /// <summary>ElementIdentityShape's sh:pattern: the form of P/what/&lt;ULID&gt;.</summary>
    internal static string ElementIdentityPattern => PatternOn(LiftMap.Sdlc + "ElementIdentityShape");

    /// <summary>The sh:pattern WireNameShape puts on sdlc:wireName: a dpp/1 token.</summary>
    internal static string WireNamePattern
    {
        get
        {
            string shape = LiftMap.Sdlc + "WireNameShape";
            IEnumerable<string> properties = Objects(shape, Sh + "property");
            string property = properties.Single(p => Objects(p, Sh + "path").Contains(LiftMap.Sdlc + "wireName"));
            return PatternOn(property);
        }
    }

    private static string PatternOn(string subject) => Objects(subject, Sh + "pattern").Single();

    private static IEnumerable<string> Objects(string subject, string predicate) =>
        Shapes.Value
            .Where(t => LiftInput.Text(t.Subject) == subject && LiftInput.Text(t.Predicate) == predicate)
            .Select(t => LiftInput.Text(t.Object));
}
