using System.Text;
using Varve.Turtle;
using Xunit;

namespace ProductCli.Vocabulary.Tests;

/// <summary>
/// ADR-0018 D4: a graph the records cannot carry is refused on reading, with
/// a named reason, and never read in part: a triple no kind carries, a typed
/// subject of no kind, a second value where a kind takes one, a literal of the
/// wrong datatype, a blank node inside two descriptions.
/// </summary>
public sealed class ReadRefusalTests
{
    private const string Prefixes =
        "@prefix sdlc: <https://decision-driven-design.dk/ns/sdlc#> .\n" +
        "@prefix rdfs: <http://www.w3.org/2000/01/rdf-schema#> .\n" +
        "@prefix w: <https://example.test/p/what/> .\n";

    private static NodeReadException Refused(string turtle) =>
        Assert.Throws<NodeReadException>(() => WhatGraph.Read(Rdf.Parse(Encoding.UTF8.GetBytes(Prefixes + turtle), RdfSyntax.Turtle)));

    /// <summary>The same graph without the fault reads: each refusal below is the fault's.</summary>
    [Fact]
    public void TheGraphWithoutAFaultReads()
    {
        Assert.Single(WhatGraph.Read(Rdf.Parse(Encoding.UTF8.GetBytes(Prefixes + "w:01E a sdlc:Entity ; rdfs:label \"Order\" ; sdlc:isAggregateRoot true .\n"), RdfSyntax.Turtle)));
    }

    /// <summary>A predicate the kind does not carry.</summary>
    [Fact]
    public void APredicateTheKindDoesNotCarryIsRefused()
    {
        NodeReadException refused = Refused("w:01E a sdlc:Entity ; sdlc:colour \"red\" .\n");

        Assert.Contains("sdlc#colour", refused.Message, System.StringComparison.Ordinal);
    }

    /// <summary>A subject typed by a class that is no node kind.</summary>
    [Fact]
    public void ASubjectOfNoKindIsRefused()
    {
        NodeReadException refused = Refused("w:01S a sdlc:State .\n");

        Assert.Contains("no node kind", refused.Message, System.StringComparison.Ordinal);
    }

    /// <summary>Two labels where the kind takes one.</summary>
    [Fact]
    public void ASecondValueOfASingleValuedPropertyIsRefused()
    {
        NodeReadException refused = Refused("w:01E a sdlc:Entity ; rdfs:label \"Order\" , \"Purchase\" .\n");

        Assert.Contains("at most one", refused.Message, System.StringComparison.Ordinal);
    }

    /// <summary>A boolean property written as a string.</summary>
    [Fact]
    public void ALiteralOfTheWrongDatatypeIsRefused()
    {
        NodeReadException refused = Refused("w:01E a sdlc:Entity ; sdlc:isAggregateRoot \"yes\" .\n");

        Assert.Contains("xsd:boolean", refused.Message, System.StringComparison.Ordinal);
    }

    /// <summary>A triple about a subject no element is, or contains.</summary>
    [Fact]
    public void ATripleOfNoElementIsRefused()
    {
        NodeReadException refused = Refused("w:01E a sdlc:Entity .\nw:loose rdfs:label \"stray\" .\n");

        Assert.Contains("belong to no element", refused.Message, System.StringComparison.Ordinal);
    }

    /// <summary>One blank node inside two descriptions (DDD-dec-63 §4).</summary>
    [Fact]
    public void ABlankNodeInsideTwoDescriptionsIsRefused()
    {
        NodeReadException refused = Refused(
            "w:01R1 a sdlc:ScopeRule ; sdlc:key _:k .\n" +
            "w:01R2 a sdlc:ScopeRule ; sdlc:key _:k .\n" +
            "_:k sdlc:operator \"equals\" .\n");

        Assert.Contains("described twice", refused.Message, System.StringComparison.Ordinal);
    }

    /// <summary>An IRI where the kind takes a value inside the description.</summary>
    [Fact]
    public void AnIriWhereABlankNodeBelongsIsRefused()
    {
        NodeReadException refused = Refused("w:01R a sdlc:ScopeRule ; sdlc:key w:01K .\n");

        Assert.Contains("blank node", refused.Message, System.StringComparison.Ordinal);
    }
}
