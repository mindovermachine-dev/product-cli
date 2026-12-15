using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Xunit;

namespace ProductCli.Lift.Tests;

/// <summary>
/// ADR-0016 D6 to D8 and D1.21: every wire name, vocabulary row and authored
/// row is adopted in review, with a reference to that review. This test fails
/// until the review adopts them, which is what the map's being done needs.
/// </summary>
public sealed class AdoptionTests
{
    private const string Review = "https://github.com/mindovermachine-dev/product-cli/";

    /// <summary>Every wire name, vocabulary row and authored row carries an adoptedBy that references a review on GitHub.</summary>
    [Fact]
    public void EveryChoiceIsAdoptedWithItsReference()
    {
        using JsonDocument map = LiftMap.Open();
        JsonElement root = map.RootElement;
        List<string> unadopted = [];

        foreach (JsonElement element in LiftMap.Array(root, "elements"))
        {
            if (element.TryGetProperty("wireName", out JsonElement wireName) && !Adopted(wireName))
            {
                unadopted.Add("wire name " + wireName.GetProperty("name").GetString());
            }
        }

        unadopted.AddRange(LiftMap.Array(root, "vocabulary").Where(v => !Adopted(v)).Select(v => "vocabulary " + v.GetProperty("key").GetProperty("iri").GetString()));
        unadopted.AddRange(LiftMap.Array(root, "authored").Where(a => !Adopted(a)).Select(a => "authored " + LiftMap.KeyOf(a.GetProperty("subject")).Replace('\u0001', ' ') + " " + a.GetProperty("predicate").GetString()));

        Assert.True(unadopted.Count == 0, $"{unadopted.Count} choices are not adopted in review yet; the first: {unadopted.FirstOrDefault()}");
    }

    /// <summary>
    /// A subject dropped by a ruling rather than as How or catalogue (Q-B on
    /// #169) carries its adoption, the input's rationale and where it is
    /// carried on; any other adoptedBy on a dropped subject is a review on GitHub.
    /// </summary>
    [Fact]
    public void ADroppedSubjectByRulingIsAdoptedAndKeepsItsRationale()
    {
        using JsonDocument map = LiftMap.Open();
        JsonElement[] dropped = LiftMap.Array(map.RootElement, "droppedSubjects");

        JsonElement relation = dropped.Single(d => d.GetProperty("key").GetProperty("iri").GetString()!.EndsWith("#rel-session-inphase-phase", StringComparison.Ordinal));
        Assert.True(Adopted(relation));
        Assert.Contains("advances strictly forward", LiftMap.OptionalString(relation, "rationale") ?? string.Empty, StringComparison.Ordinal);
        Assert.Equal(Review + "issues/59", LiftMap.OptionalString(relation, "see"));
        Assert.All(dropped.Where(d => d.TryGetProperty("adoptedBy", out _)), d => Assert.True(Adopted(d)));
    }

    private static bool Adopted(JsonElement row) =>
        LiftMap.OptionalString(row, "adoptedBy") is string reference
        && reference.StartsWith(Review, StringComparison.Ordinal)
        && reference.Contains('#', StringComparison.Ordinal);
}
