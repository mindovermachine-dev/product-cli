using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Xunit;

namespace ProductCli.Lift.Tests;

/// <summary>
/// ADR-0016 D3 and D4: the map covers the frozen input, every subject and every
/// pf: term mapped or dropped, and nothing in the map is absent from the input.
/// </summary>
public sealed class LiftMapCoverageTests
{
    /// <summary>Each IRI subject of the input is the product, an element, a vocabulary row or a dropped subject: exactly one.</summary>
    [Fact]
    public void EveryIriSubjectIsPlacedExactlyOnce()
    {
        using JsonDocument map = LiftMap.Open();
        Dictionary<string, int> placed = Placements(map.RootElement);

        foreach (string iri in LiftInput.Subjects().Iris)
        {
            placed.TryGetValue("iri\u0001" + iri, out int count);
            Assert.True(count == 1, $"{iri} is placed {count} times in the map");
        }
    }

    /// <summary>Each blank node's key, computed from the input, matches exactly one element row.</summary>
    [Fact]
    public void EveryBlankNodeMatchesExactlyOneElement()
    {
        using JsonDocument map = LiftMap.Open();
        Dictionary<string, int> placed = Placements(map.RootElement);
        Dictionary<string, BlankNodeKey> keys = LiftInput.BlankNodeKeys();

        Assert.Equal(LiftInput.BlankNodeCount, keys.Values.Select(k => k.Canonical).Distinct().Count());
        foreach ((string label, BlankNodeKey key) in keys)
        {
            placed.TryGetValue("blank\u0001" + key.Canonical, out int count);
            Assert.True(count == 1, $"blank node _:{label} of {key.Owner} matches {count} rows");
        }
    }

    /// <summary>Each pf: class and predicate of the input is in terms or drops, exactly once, and each listed term is used.</summary>
    [Fact]
    public void EveryPfTermIsMappedOrDroppedExactlyOnce()
    {
        using JsonDocument map = LiftMap.Open();
        string[] listed =
        [
            .. LiftMap.Array(map.RootElement, "terms").Select(t => t.GetProperty("pf").GetString()!),
            .. LiftMap.Array(map.RootElement, "drops").Select(t => t.GetProperty("pf").GetString()!),
        ];
        HashSet<string> used = LiftInput.PfTerms();

        Assert.Equal(listed.Length, listed.Distinct().Count());
        Assert.Equal(used.Order(StringComparer.Ordinal), listed.Order(StringComparer.Ordinal));
        Assert.All(LiftMap.Array(map.RootElement, "drops"), d => Assert.False(string.IsNullOrWhiteSpace(d.GetProperty("reason").GetString())));
        Assert.All(LiftMap.Array(map.RootElement, "terms"), t => Assert.False(string.IsNullOrWhiteSpace(t.GetProperty("reason").GetString())));
    }

    /// <summary>
    /// Nothing in the map is absent from the input: every input key names a
    /// subject there, a derived key names a system and value the input states,
    /// and an authored element is given its label and place by authored rows.
    /// </summary>
    [Fact]
    public void NothingInTheMapIsAbsentFromTheInput()
    {
        using JsonDocument map = LiftMap.Open();
        JsonElement root = map.RootElement;
        (HashSet<string> iris, _) = LiftInput.Subjects();
        HashSet<string> blanks = [.. LiftInput.BlankNodeKeys().Values.Select(k => k.Canonical)];
        HashSet<string> authoredSubjects = [.. LiftMap.Array(root, "authored").Select(a => LiftMap.KeyOf(a.GetProperty("subject")) + "\u0001" + a.GetProperty("predicate").GetString())];

        foreach (JsonElement key in Keys(root))
        {
            string k = LiftMap.KeyOf(key);
            if (key.TryGetProperty("iri", out JsonElement iri))
            {
                Assert.Contains(iri.GetString()!, iris);
            }
            else if (key.TryGetProperty("owner", out _))
            {
                Assert.Contains(k["blank\u0001".Length..], blanks);
            }
            else if (key.TryGetProperty("derived", out JsonElement rule))
            {
                Assert.Equal("D-9", rule.GetString());
                string system = key.GetProperty("system").GetString()!;
                string value = key.GetProperty("value").GetString()!;
                Assert.Contains(LiftInput.Triples, t =>
                    LiftInput.Text(t.Subject) == system
                    && LiftInput.Text(t.Predicate) == LiftInput.Pf + "targetsPlatform"
                    && LiftInput.Text(t.Object) == value);
            }
            else
            {
                Assert.Contains(k + "\u0001" + LiftMap.RdfsLabel, authoredSubjects);
                Assert.Contains(k + "\u0001" + LiftMap.Sdlc + "within", authoredSubjects);
            }
        }
    }

    /// <summary>Every row is keyed uniquely across elements, vocabulary and dropped subjects.</summary>
    [Fact]
    public void KeysAreUnique()
    {
        using JsonDocument map = LiftMap.Open();
        string[] keys = [.. Keys(map.RootElement).Select(LiftMap.KeyOf)];

        Assert.Equal(keys.Length, keys.Distinct().Count());
    }

    /// <summary>Every authored row's subject, and every element it names as object, is the product or an element of the map.</summary>
    [Fact]
    public void AuthoredRowsNameElementsOfTheMap()
    {
        using JsonDocument map = LiftMap.Open();
        JsonElement root = map.RootElement;
        HashSet<string> elements = [.. LiftMap.Array(root, "elements").Select(e => LiftMap.KeyOf(e.GetProperty("key")))];

        foreach (JsonElement row in LiftMap.Array(root, "authored"))
        {
            Assert.Contains(LiftMap.KeyOf(row.GetProperty("subject")), elements);
            JsonElement value = row.GetProperty("object");
            if (value.TryGetProperty("element", out JsonElement element))
            {
                Assert.Contains(LiftMap.KeyOf(element), elements);
            }
            else if (value.TryGetProperty("iri", out JsonElement iri))
            {
                Assert.Equal(LiftMap.Product, iri.GetString());
            }
            else
            {
                Assert.False(string.IsNullOrWhiteSpace(value.GetProperty("literal").GetString()));
            }

            Assert.False(string.IsNullOrWhiteSpace(row.GetProperty("reason").GetString()));
        }
    }

    private static IEnumerable<JsonElement> Keys(JsonElement root) =>
        LiftMap.Array(root, "elements").Concat(LiftMap.Array(root, "vocabulary")).Concat(LiftMap.Array(root, "droppedSubjects"))
            .Select(row => row.GetProperty("key"))
            .Append(root.GetProperty("product").GetProperty("key"));

    private static Dictionary<string, int> Placements(JsonElement root)
    {
        Dictionary<string, int> placed = [];
        foreach (JsonElement key in Keys(root))
        {
            string k = LiftMap.KeyOf(key);
            placed[k] = placed.GetValueOrDefault(k) + 1;
        }

        return placed;
    }
}
