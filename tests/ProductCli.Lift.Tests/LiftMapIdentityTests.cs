using System;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace ProductCli.Lift.Tests;

/// <summary>ADR-0016 D4: every minted IRI is P/what/&lt;ULID&gt;, in the edition's identity form, and unique.</summary>
public sealed class LiftMapIdentityTests
{
    private const string Crockford = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";

    /// <summary>Every element IRI starts with P/what/ and matches ElementIdentityShape's pattern, read from the embedded shapes.</summary>
    [Fact]
    public void EveryElementIriHasTheIdentityForm()
    {
        using JsonDocument map = LiftMap.Open();
        Regex identity = new(EditionShapes.ElementIdentityPattern, RegexOptions.CultureInvariant);

        foreach (JsonElement element in LiftMap.Array(map.RootElement, "elements"))
        {
            string iri = element.GetProperty("iri").GetString()!;
            Assert.StartsWith(LiftMap.Product + "/what/", iri, StringComparison.Ordinal);
            Assert.Matches(identity, iri);

            string ulid = iri[(LiftMap.Product.Length + "/what/".Length)..];
            Assert.Equal(26, ulid.Length);
            Assert.All(ulid, c => Assert.Contains(c, Crockford));
            Assert.True(ulid[0] <= '7', $"{ulid} overflows 128 bits");
        }
    }

    /// <summary>No two elements share an IRI.</summary>
    [Fact]
    public void ElementIrisAreUnique()
    {
        using JsonDocument map = LiftMap.Open();
        string[] iris = [.. LiftMap.Array(map.RootElement, "elements").Select(e => e.GetProperty("iri").GetString()!)];

        Assert.Equal(iris.Length, iris.Distinct().Count());
    }

    /// <summary>A vocabulary row maps to an sdlc: individual or a WCAG 2.2 criterion, never to a minted IRI.</summary>
    [Fact]
    public void VocabularyIsNotMinted()
    {
        using JsonDocument map = LiftMap.Open();

        Assert.All(LiftMap.Array(map.RootElement, "vocabulary"), row =>
        {
            string target = row.GetProperty("sdlc").GetString()!;
            Assert.True(
                target.StartsWith(LiftMap.Sdlc + "aio", StringComparison.Ordinal)
                    || target.StartsWith("https://www.w3.org/TR/WCAG22/#", StringComparison.Ordinal),
                $"{target} is not vocabulary");
        });
    }
}
