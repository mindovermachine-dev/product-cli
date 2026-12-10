using System;
using System.IO;

namespace ProductCli.Vocabulary;

/// <summary>
/// The <c>sdlc:</c> edition this build implements, edition 1 (ADR-0015): its
/// version IRI, its edition hash, and its two files, embedded byte for byte
/// and checked against the pin at every build.
/// </summary>
/// <remarks>Nothing here parses the files. The shape engine reads them (chapter 6; step 3).</remarks>
public static class SdlcEdition
{
    /// <summary>The edition's <c>owl:versionIRI</c>.</summary>
    public static Uri VersionIri { get; } = new(SdlcEditionPin.VersionIri, UriKind.Absolute);

    /// <summary>The edition hash: <c>sha256:</c> and the lowercase hex sha256 over <c>ontology.ttl</c> then <c>shapes.ttl</c> (DDD-dec-72).</summary>
    public static string Hash => SdlcEditionPin.Hash;

    /// <summary>Opens the embedded <c>ontology.ttl</c>, the bytes as tagged.</summary>
    /// <returns>A read-only stream over the file's bytes; the caller disposes it.</returns>
    public static Stream OpenOntology() => Open(SdlcEditionPin.OntologyResource);

    /// <summary>Opens the embedded <c>shapes.ttl</c>, the bytes as tagged.</summary>
    /// <returns>A read-only stream over the file's bytes; the caller disposes it.</returns>
    public static Stream OpenShapes() => Open(SdlcEditionPin.ShapesResource);

    private static Stream Open(string logicalName) =>
        typeof(SdlcEdition).Assembly.GetManifestResourceStream(logicalName)
            ?? throw new InvalidOperationException($"{logicalName} is not embedded in {typeof(SdlcEdition).Assembly.GetName().Name} (ADR-0015 D4).");
}
