using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using ProductCli.Testing;
using Xunit;

namespace ProductCli.Vocabulary.Tests;

/// <summary>
/// ADR-0015: the sdlc: edition 1 pin. Each test observes bytes (ADR-0006):
/// the resources as they are in the built assembly's file, the files in the
/// tree, the ADR's text, and the compiler's output of the edition probe.
/// </summary>
public sealed class EditionTests
{
    private const string EditionHash = "sha256:a2006d9da588586bbf7ac19b3eec4861ff5a1aec0006a61784e9e0d842672f29";
    private const string VersionIri = "https://decision-driven-design.dk/ns/sdlc/1";
    private const string TagObject = "bb47a720832c77f6a53c82b90388cd4a2c5c23bf";
    private const string Commit = "1ab1de005eb60ce2ea019e9942cd52b790aab0e7";

    private const string Adr = "docs/decisions/ADR-0015-sdlc-edition-1-pin.md";
    private const string EditionDirectory = "src/ProductCli.Vocabulary/Edition/1";

    /// <summary>The two files, in hash order: name, logical name of the resource, and the sha256 ADR-0015 D1 records.</summary>
    private static readonly (string File, string Resource, string Sha256)[] Files =
    [
        ("ontology.ttl", "ProductCli.Vocabulary.Edition.1.ontology.ttl", "e640b80f6312eee9063921756fd727700b65886201d769e9f16639736554aa02"),
        ("shapes.ttl", "ProductCli.Vocabulary.Edition.1.shapes.ttl", "89084dc5dad52abaa29c8fe6e859005b367cf78aac233105996c11e4ecdb2741"),
    ];

    /// <summary>The embedded resources, ontology then shapes, hash to the pinned edition hash.</summary>
    [Fact]
    public void TheEmbeddedResourcesHashInOrderToTheEditionHash()
    {
        Dictionary<string, byte[]> embedded = EmbeddedResources();

        using IncrementalHash sha256 = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach ((string _, string resource, string _) in Files)
        {
            sha256.AppendData(embedded[resource]);
        }

        Assert.Equal(EditionHash, "sha256:" + Convert.ToHexStringLower(sha256.GetHashAndReset()));
    }

    /// <summary>Each embedded resource has the sha256 ADR-0015 records for it, and the ADR records the pin this test holds.</summary>
    [Fact]
    public void EachEmbeddedResourceHasTheSha256TheAdrRecords()
    {
        Dictionary<string, byte[]> embedded = EmbeddedResources();
        string adr = File.ReadAllText(Repository.PathOf(Adr), Encoding.UTF8);

        foreach ((string file, string resource, string sha256) in Files)
        {
            Assert.Equal(sha256, Convert.ToHexStringLower(SHA256.HashData(embedded[resource])));
            Assert.Contains($"`applications/sdlc/what/{file}`", adr, StringComparison.Ordinal);
            Assert.Contains($"`{sha256}`", adr, StringComparison.Ordinal);
        }

        Assert.Contains($"`{EditionHash}`", adr, StringComparison.Ordinal);
        Assert.Contains($"`owl:versionIRI <{VersionIri}>`", adr, StringComparison.Ordinal);
        Assert.Contains($"tag object `{TagObject}`", adr, StringComparison.Ordinal);
        Assert.Contains($"commit `{Commit}`", adr, StringComparison.Ordinal);
    }

    /// <summary>Each embedded resource equals its file in the tree, byte for byte.</summary>
    [Fact]
    public void EachEmbeddedResourceEqualsItsFileInTheTree()
    {
        Dictionary<string, byte[]> embedded = EmbeddedResources();

        foreach ((string file, string resource, string _) in Files)
        {
            Assert.Equal(File.ReadAllBytes(Repository.PathOf($"{EditionDirectory}/{file}")), embedded[resource]);
        }
    }

    /// <summary>The embedded ontology states the version IRI of the pin.</summary>
    [Fact]
    public void TheEmbeddedOntologyStatesTheVersionIri()
    {
        string ontology = Encoding.UTF8.GetString(EmbeddedResources()[Files[0].Resource]);

        Assert.Contains($"owl:versionIRI <{VersionIri}>", ontology, StringComparison.Ordinal);
    }

    /// <summary>SdlcEdition serves the embedded bytes and states the pin the build checked.</summary>
    [Fact]
    public void SdlcEditionServesTheEmbeddedBytes()
    {
        Dictionary<string, byte[]> embedded = EmbeddedResources();

        Assert.Equal(embedded[Files[0].Resource], ReadAll(SdlcEdition.OpenOntology()));
        Assert.Equal(embedded[Files[1].Resource], ReadAll(SdlcEdition.OpenShapes()));
        Assert.Equal(EditionHash, SdlcEdition.Hash);
        Assert.Equal(new Uri(VersionIri), SdlcEdition.VersionIri);
    }

    /// <summary>The probe builds against an unchanged copy of the two files: each failure below is the change's.</summary>
    [Fact]
    public void AnUnchangedCopyBuilds()
    {
        using EditionCopy copy = new();

        CommandResult build = Probe.Edition(copy.Directory, reversed: false);

        Assert.True(build.ExitCode == 0, build.Output);
    }

    /// <summary>One changed byte in either file fails the build with PCLI0007, naming the file, and PCLI0006.</summary>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void AChangedByteFailsTheBuild(int index)
    {
        using EditionCopy copy = new();
        string file = Files[index].File;
        copy.ChangeOneByte(file);
        string changed = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(copy.Directory, file))));

        CommandResult build = Probe.Edition(copy.Directory, reversed: false);

        Assert.NotEqual(0, build.ExitCode);
        Assert.Contains(
            $"error PCLI0007: The sdlc: edition file {file} has sha256 {changed}, and the pin records {Files[index].Sha256}",
            build.Output,
            StringComparison.Ordinal);
        Assert.Contains("error PCLI0006: The sdlc: edition files (ontology.ttl, shapes.ttl, in that order) hash to sha256:", build.Output, StringComparison.Ordinal);
        Assert.Contains($"and the pin is {EditionHash}", build.Output, StringComparison.Ordinal);
        Assert.DoesNotContain($"edition file {Files[1 - index].File} has sha256", build.Output, StringComparison.Ordinal);
    }

    /// <summary>The two files, unchanged, declared in the other order fail the build with PCLI0006 alone.</summary>
    [Fact]
    public void TheOtherOrderFailsTheBuild()
    {
        using EditionCopy copy = new();

        CommandResult build = Probe.Edition(copy.Directory, reversed: true);

        Assert.NotEqual(0, build.ExitCode);
        Assert.Contains("error PCLI0006: The sdlc: edition files (shapes.ttl, ontology.ttl, in that order) hash to sha256:", build.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("PCLI0007", build.Output, StringComparison.Ordinal);
    }

    /// <summary>A missing file fails the build with PCLI0007, naming it.</summary>
    [Fact]
    public void AMissingFileFailsTheBuild()
    {
        using EditionCopy copy = new();
        File.Delete(Path.Combine(copy.Directory, "shapes.ttl"));

        CommandResult build = Probe.Edition(copy.Directory, reversed: false);

        Assert.NotEqual(0, build.ExitCode);
        Assert.Contains("error PCLI0007: The sdlc: edition file shapes.ttl is missing", build.Output, StringComparison.Ordinal);
    }

    /// <summary>
    /// The manifest resources of the built ProductCli.Vocabulary.dll, read
    /// from the file's bytes: each is a 4-byte little-endian length and its
    /// bytes, at its offset in the CLI header's resources directory.
    /// </summary>
    private static Dictionary<string, byte[]> EmbeddedResources()
    {
        string assembly = Path.Combine(AppContext.BaseDirectory, "ProductCli.Vocabulary.dll");
        using FileStream stream = File.OpenRead(assembly);
        using PEReader pe = new(stream);
        MetadataReader metadata = pe.GetMetadataReader();
        DirectoryEntry resources = pe.PEHeaders.CorHeader!.ResourcesDirectory;

        Dictionary<string, byte[]> result = new(StringComparer.Ordinal);
        foreach (ManifestResourceHandle handle in metadata.ManifestResources)
        {
            ManifestResource resource = metadata.GetManifestResource(handle);
            Assert.True(resource.Implementation.IsNil, "The resource is in the assembly itself.");

            PEMemoryBlock block = pe.GetSectionData(resources.RelativeVirtualAddress + (int)resource.Offset);
            BlobReader reader = block.GetReader();
            int length = reader.ReadInt32();
            result[metadata.GetString(resource.Name)] = reader.ReadBytes(length);
        }

        return result;
    }

    private static byte[] ReadAll(Stream stream)
    {
        using (stream)
        using (MemoryStream bytes = new())
        {
            stream.CopyTo(bytes);
            return bytes.ToArray();
        }
    }

    /// <summary>A copy of the two edition files in a temporary directory, deleted on dispose.</summary>
    private sealed class EditionCopy : IDisposable
    {
        public EditionCopy()
        {
            Directory = Path.Combine(Path.GetTempPath(), "productcli-edition-" + Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(Directory);
            foreach ((string file, string _, string _) in Files)
            {
                File.Copy(Repository.PathOf($"{EditionDirectory}/{file}"), Path.Combine(Directory, file));
            }
        }

        public string Directory { get; }

        /// <summary>Flips the low bit of the first byte of <paramref name="file"/> in the copy.</summary>
        public void ChangeOneByte(string file)
        {
            string path = Path.Combine(Directory, file);
            byte[] bytes = File.ReadAllBytes(path);
            bytes[0] ^= 1;
            File.WriteAllBytes(path, bytes);
        }

        public void Dispose() => System.IO.Directory.Delete(Directory, recursive: true);
    }
}
