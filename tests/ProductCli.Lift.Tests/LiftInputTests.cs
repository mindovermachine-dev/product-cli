using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ProductCli.Testing;
using ProductCli.Vocabulary;
using Xunit;

namespace ProductCli.Lift.Tests;

/// <summary>ADR-0016 D1: the frozen input is the pinned graph, and the map pins the same input and edition.</summary>
public sealed class LiftInputTests
{
    /// <summary>The RDFC-1.0 hash of the input in the tree is the pin, with the pinned counts.</summary>
    [Fact]
    public void TheInputIsThePinnedGraph()
    {
        Assert.Equal(LiftInput.GraphHash, LiftInput.ComputeGraphHash(LiftInput.Bytes()));

        (var iris, var blanks) = LiftInput.Subjects();
        Assert.Equal(LiftInput.TripleCount, LiftInput.Triples.Count);
        Assert.Equal(LiftInput.SubjectCount, iris.Count + blanks.Count);
        Assert.Equal(LiftInput.BlankNodeCount, blanks.Count);
    }

    /// <summary>A graph that differs by one triple is not the input: the check the other tests read through refuses it.</summary>
    [Fact]
    public void AChangedGraphHashesOtherwise()
    {
        byte[] changed = [.. LiftInput.Bytes(), .. "\n<urn:x:s> <urn:x:p> <urn:x:o> .\n"u8];

        Assert.NotEqual(LiftInput.GraphHash, LiftInput.ComputeGraphHash(changed));
    }

    /// <summary>SOURCE.md records the bytes in the tree, and the pin.</summary>
    [Fact]
    public void SourceRecordsTheBytesAndThePin()
    {
        string source = File.ReadAllText(Repository.PathOf("lift/input/SOURCE.md"), Encoding.UTF8);

        Assert.Contains($"`{Convert.ToHexStringLower(SHA256.HashData(LiftInput.Bytes()))}`", source, StringComparison.Ordinal);
        Assert.Contains($"`{LiftInput.GraphHash}`", source, StringComparison.Ordinal);
    }

    /// <summary>The map names the same input and the edition this build embeds.</summary>
    [Fact]
    public void TheMapPinsTheInputAndTheEmbeddedEdition()
    {
        using JsonDocument map = LiftMap.Open();
        JsonElement root = map.RootElement;
        JsonElement input = root.GetProperty("input");
        JsonElement edition = root.GetProperty("edition");

        Assert.Equal("product-cli/lift-map/1", root.GetProperty("format").GetString());
        Assert.Equal(LiftInput.GraphHash, input.GetProperty("graphHash").GetString());
        Assert.Equal(LiftInput.TripleCount, input.GetProperty("triples").GetInt32());
        Assert.Equal(LiftInput.SubjectCount, input.GetProperty("subjects").GetInt32());
        Assert.Equal(LiftInput.BlankNodeCount, input.GetProperty("blankNodes").GetInt32());
        Assert.Equal("70395dfe317cb9a00665433813766ca763f3c58a", input.GetProperty("commit").GetString());
        Assert.Equal(SdlcEdition.Hash, edition.GetProperty("hash").GetString());
        Assert.Equal(SdlcEdition.VersionIri.AbsoluteUri, edition.GetProperty("versionIRI").GetString());
        Assert.Equal(LiftMap.Product, root.GetProperty("product").GetProperty("iri").GetString());
    }

    /// <summary>The map's bytes are written as D8 says: UTF-8 without a BOM, LF only, a final newline, two-space indent.</summary>
    [Fact]
    public void TheMapIsWrittenAsD8Says()
    {
        byte[] bytes = LiftMap.Bytes();

        Assert.False(bytes.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xEF, 0xBB, 0xBF]), "the map starts with a BOM");
        Assert.DoesNotContain((byte)'\r', bytes);
        Assert.Equal((byte)'\n', bytes[^1]);
        Assert.NotEqual((byte)'\n', bytes[^2]);
        string[] lines = Encoding.UTF8.GetString(bytes).Split('\n');
        Assert.All(lines, line => Assert.Equal(0, (line.Length - line.TrimStart(' ').Length) % 2));
        Assert.DoesNotContain(lines, line => line.StartsWith('\t'));
    }
}
