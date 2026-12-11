using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ProductCli.Testing;

namespace ProductCli.Lift.Tests;

/// <summary>
/// The lift map, lift/map-1.json (ADR-0016 D8), read from its bytes with the
/// BCL's JsonDocument: no reflection, no serialiser.
/// </summary>
internal static class LiftMap
{
    internal const string Path = "lift/map-1.json";
    internal const string Product = "https://decision-driven-design.dk/products/product-cli";
    internal const string Sdlc = "https://decision-driven-design.dk/ns/sdlc#";
    internal const string RdfsLabel = "http://www.w3.org/2000/01/rdf-schema#label";

    internal static byte[] Bytes() => File.ReadAllBytes(Repository.PathOf(Path));

    internal static JsonDocument Open() => JsonDocument.Parse(Bytes());

    internal static JsonElement[] Array(JsonElement root, string name) => [.. root.GetProperty(name).EnumerateArray()];

    internal static string? OptionalString(JsonElement element, string name) =>
        element.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    /// <summary>
    /// One string per key, whatever its form (ADR-0016 D4): an input IRI, a
    /// blank node's (owner, predicate, description), a derived element's
    /// (rule, system, value), or an authored slug.
    /// </summary>
    internal static string KeyOf(JsonElement key)
    {
        if (key.TryGetProperty("iri", out JsonElement iri))
        {
            return "iri\u0001" + iri.GetString();
        }

        if (key.TryGetProperty("owner", out JsonElement owner))
        {
            BlankNodeKey blank = new(
                owner.GetString()!,
                key.GetProperty("predicate").GetString()!,
                [.. key.GetProperty("description").EnumerateArray().Select(pair => (pair[0].GetString()!, pair[1].GetString()!))]);
            return "blank\u0001" + blank.Canonical;
        }

        if (key.TryGetProperty("derived", out JsonElement rule))
        {
            return "derived\u0001" + rule.GetString() + "\u0001" + key.GetProperty("system").GetString() + "\u0001" + key.GetProperty("value").GetString();
        }

        if (key.TryGetProperty("authored", out JsonElement slug))
        {
            return "authored\u0001" + slug.GetString();
        }

        throw new InvalidDataException($"Not a key of the map: {key.GetRawText()}");
    }

    /// <summary>The kind of an element row, as a local name of sdlc:.</summary>
    internal static string KindOf(JsonElement element)
    {
        string kind = element.GetProperty("kind").GetString()!;
        if (!kind.StartsWith(Sdlc, StringComparison.Ordinal))
        {
            throw new InvalidDataException($"An element's kind is an sdlc: class: {kind}");
        }

        return kind[Sdlc.Length..];
    }

    /// <summary>Each element's label: as lifted or derived in its row, or else as an authored rdfs:label row gives it.</summary>
    internal static Dictionary<string, string> Labels(JsonElement root)
    {
        Dictionary<string, string> labels = [];
        foreach (JsonElement element in Array(root, "elements"))
        {
            if (OptionalString(element, "label") is string label)
            {
                labels[KeyOf(element.GetProperty("key"))] = label;
            }
        }

        foreach (JsonElement row in Array(root, "authored"))
        {
            if (row.GetProperty("predicate").GetString() == RdfsLabel)
            {
                string key = KeyOf(row.GetProperty("subject"));
                if (!labels.TryAdd(key, row.GetProperty("object").GetProperty("literal").GetString()!))
                {
                    throw new InvalidDataException($"Two labels for {key}: an element has one rdfs:label.");
                }
            }
        }

        return labels;
    }
}
