using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Text.Json;
using ProductCli.Testing;
using ProductCli.Vocabulary.Kinds;
using Varve.Rdf;
using Varve.Turtle;
using Xunit;

namespace ProductCli.Vocabulary.Tests;

/// <summary>
/// ADR-0005 D2, ADR-0018: decision-driven-design's behaviour fixture at
/// edition 1, read by the generated readers into kind records and written
/// back by the generated writers, gives its own canonical bytes and its
/// published graph hash (ADR-0006: the bytes, never the records).
/// </summary>
public sealed class AcmeShopRoundTripTests
{
    private const string GraphHash = "sha256:d5c54779062d2a8c6a7f60e38df496c415b19c3c0d09c177df3c4d41c49d1a97";

    /// <summary>The vendored files are the bytes SOURCE.md records.</summary>
    [Fact]
    public void TheVendoredFilesAreTheRecordedBytes()
    {
        string directory = Repository.PathOf("tests/fixtures/ddd");
        string source = File.ReadAllText(Path.Combine(directory, "SOURCE.md"));

        Assert.Contains($"`{Rdf.Sha256(File.ReadAllBytes(Path.Combine(directory, "acme-shop-5.ttl")))}`", source, StringComparison.Ordinal);
        Assert.Contains($"`{Rdf.Sha256(File.ReadAllBytes(Path.Combine(directory, "vectors-5.json")))}`", source, StringComparison.Ordinal);
    }

    /// <summary>Every element of acme-shop-5 is read by its kind and written back, and the canonical N-Quads are the file's, to the byte.</summary>
    [Fact]
    public void ReadingAndWritingAcmeShop5GivesItsCanonicalBytes()
    {
        InMemoryDataset file = Rdf.ParseFixture("acme-shop-5.ttl");
        byte[] expected = Rdf.Canonical(file);

        using JsonDocument vectors = JsonDocument.Parse(File.ReadAllBytes(Repository.PathOf("tests/fixtures/ddd/vectors-5.json")));
        Assert.Equal(GraphHash, vectors.RootElement.GetProperty("graphHash").GetString());
        Assert.Equal(GraphHash, "sha256:" + Rdf.Sha256(expected));

        ImmutableArray<WhatElement> elements = WhatGraph.Read(file);
        byte[] written = Rdf.Canonical(WhatGraph.Write(elements));

        Assert.Equal(System.Text.Encoding.UTF8.GetString(expected), System.Text.Encoding.UTF8.GetString(written));
        Assert.Equal(expected, written);
    }

    /// <summary>The canonical bytes, parsed as N-Quads and read again, write the same bytes: the round trip holds through the bytes themselves.</summary>
    [Fact]
    public void TheCanonicalBytesReadBackToTheSameBytes()
    {
        byte[] canonical = Rdf.Canonical(WhatGraph.Write(WhatGraph.Read(Rdf.ParseFixture("acme-shop-5.ttl"))));

        byte[] again = Rdf.Canonical(WhatGraph.Write(WhatGraph.Read(Rdf.Parse(canonical, RdfSyntax.NQuads))));

        Assert.Equal(canonical, again);
    }

    /// <summary>The fixture exercises the kinds it holds: 47 elements of 25 kinds, each read by its own record.</summary>
    [Fact]
    public void EachSubjectIsReadByTheRecordOfItsKind()
    {
        ImmutableArray<WhatElement> elements = WhatGraph.Read(Rdf.ParseFixture("acme-shop-5.ttl"));

        Assert.All(elements, e => Assert.Single(KindRegistry.All, k => k.Record == e.GetType()));
        Assert.Equal(25, elements.Select(e => e.GetType()).Distinct().Count());
        Assert.Equal(47, elements.Length);
        Assert.Contains(elements, e => e is Scenario { Given: { IsEmpty: true } });
        Assert.Contains(elements, e => e is ArchitecturalConstraint);
    }
}
