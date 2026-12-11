using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace ProductCli.Lift.Tests;

/// <summary>ADR-0016 D7: wire names, by DDD-dec-125 R-5's rule, one per element that needs one, unique per kind.</summary>
public sealed class WireNameTests
{
    private static readonly HashSet<string> NamedKinds = ["Command", "Event", "Invariant", "SubjectKind"];

    /// <summary>The rule on the cases D7 names: words split at separators and camelCase, kebab or snake.</summary>
    [Theory]
    [InlineData("Add Bounded Context", "add-bounded-context", "add_bounded_context")]
    [InlineData("isAggregateRoot", "is-aggregate-root", "is_aggregate_root")]
    [InlineData("session-id", "session-id", "session_id")]
    [InlineData("Run `product init`", "run-product-init", "run_product_init")]
    [InlineData("HTTPServer2 Up", "http-server-2-up", "http_server_2_up")]
    public void TheRuleSplitsLowercasesAndJoins(string label, string kebab, string snake)
    {
        Assert.Equal(kebab, WireNameRule.Kebab(label));
        Assert.Equal(snake, WireNameRule.Snake(label));
    }

    /// <summary>Each command, event, invariant and subject kind has exactly one wire name, and no other element has one.</summary>
    [Fact]
    public void ExactlyTheKindsThatNeedOneCarryOne()
    {
        using JsonDocument map = LiftMap.Open();
        JsonElement[] elements = LiftMap.Array(map.RootElement, "elements");

        foreach (JsonElement element in elements)
        {
            bool hasName = element.TryGetProperty("wireName", out _);
            Assert.True(NamedKinds.Contains(LiftMap.KindOf(element)) == hasName, $"{element.GetProperty("iri").GetString()} ({LiftMap.KindOf(element)}) {(hasName ? "has" : "lacks")} a wire name");
        }

        Assert.Equal(64, elements.Count(e => e.TryGetProperty("wireName", out _)));
        Assert.DoesNotContain(elements, e => LiftMap.KindOf(e) is "SubjectKind");
    }

    /// <summary>Each wire name is a dpp/1 token by WireNameShape's pattern, read from the embedded shapes, and unique within its kind.</summary>
    [Fact]
    public void WireNamesAreTokensAndUniquePerKind()
    {
        using JsonDocument map = LiftMap.Open();
        Regex token = new(EditionShapes.WireNamePattern, RegexOptions.CultureInvariant);

        foreach (IGrouping<string, JsonElement> kind in Named(map).GroupBy(LiftMap.KindOf))
        {
            string[] names = [.. kind.Select(Name)];
            Assert.All(names, name => Assert.Matches(token, name));
            Assert.Equal(names.Length, names.Distinct().Count());
        }
    }

    /// <summary>Each wire name is the rule applied to the element's label, so a hand-edited name fails.</summary>
    [Fact]
    public void EachWireNameIsTheRuleAppliedToItsLabel()
    {
        using JsonDocument map = LiftMap.Open();
        Dictionary<string, string> labels = LiftMap.Labels(map.RootElement);

        foreach (JsonElement element in Named(map))
        {
            string key = LiftMap.KeyOf(element.GetProperty("key"));
            Assert.True(labels.TryGetValue(key, out string? label), $"{key} has no label to name it by");
            Assert.Equal(WireNameRule.Kebab(label!), Name(element));
        }
    }

    /// <summary>A field's wire name, where one is given, is snake_case and unique within its owner (R-5; DDD-dec-64 R-1).</summary>
    [Fact]
    public void FieldWireNamesAreSnakeAndUniqueWithinTheirOwner()
    {
        using JsonDocument map = LiftMap.Open();
        JsonElement[] fields = [.. LiftMap.Array(map.RootElement, "elements").Where(e => LiftMap.KindOf(e) == "Field" && e.TryGetProperty("wireName", out _))];

        foreach (IGrouping<string, JsonElement> owner in fields.GroupBy(f => f.GetProperty("key").GetProperty("owner").GetString()!))
        {
            string[] names = [.. owner.Select(Name)];
            Assert.Equal(names.Length, names.Distinct().Count());
            Assert.All(owner, f => Assert.Equal(WireNameRule.Snake(f.GetProperty("label").GetString()!), Name(f)));
        }
    }

    private static IEnumerable<JsonElement> Named(JsonDocument map) =>
        LiftMap.Array(map.RootElement, "elements").Where(e => e.TryGetProperty("wireName", out _));

    private static string Name(JsonElement element) => element.GetProperty("wireName").GetProperty("name").GetString()!;
}
