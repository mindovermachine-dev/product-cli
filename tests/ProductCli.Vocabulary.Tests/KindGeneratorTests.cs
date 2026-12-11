using System;
using ProductCli.Testing;
using Xunit;

namespace ProductCli.Vocabulary.Tests;

/// <summary>
/// ADR-0005 D3, ADR-0018 D4: a record that disagrees with the pinned edition
/// fails the build, with the generator's code. Each case builds the node-kind
/// probe, the real Vocabulary sources and generator, with one plant, and reads
/// the compiler's output.
/// </summary>
public sealed class KindGeneratorTests
{
    /// <summary>With no plant, the generator reports nothing.</summary>
    [Fact]
    public void TheRealRecordsGiveNoGeneratorError()
    {
        CommandResult build = Probe.Kinds(plant: null);

        Assert.DoesNotContain("PCLI01", build.Output, StringComparison.Ordinal);
        Assert.Contains("ProductCli.KindsProbe", build.Output, StringComparison.Ordinal);
    }

    /// <summary>PCLI0101: a record naming a class that is no node kind.</summary>
    [Fact]
    public void ARecordOfNoKindFails() =>
        Assert.Contains("error PCLI0101: PlantedState is marked [NodeKind(\"sdlc:State\")]", Probe.Kinds("not-a-kind").Output, StringComparison.Ordinal);

    /// <summary>PCLI0102: a property mapped to a term the edition does not have.</summary>
    [Fact]
    public void AnUnknownTermFails() =>
        Assert.Contains("error PCLI0102: PlantedColour.Colour is mapped to \"sdlc:colour\"", Probe.Kinds("unknown-term").Output, StringComparison.Ordinal);

    /// <summary>PCLI0103: a property whose type disagrees with its term.</summary>
    [Fact]
    public void AWrongTypeFails() =>
        Assert.Contains("error PCLI0103: PlantedRoot.IsAggregateRoot is declared Text?, and sdlc:isAggregateRoot takes an xsd:boolean literal (Flag)", Probe.Kinds("wrong-type").Output, StringComparison.Ordinal);

    /// <summary>PCLI0104: a kind of the edition with no record.</summary>
    [Fact]
    public void AKindWithNoRecordFails() =>
        Assert.Contains("error PCLI0104: The pinned edition has node kinds with no record: sdlc:Flow.", Probe.Kinds("missing-kind").Output, StringComparison.Ordinal);

    /// <summary>PCLI0105: two records of one kind.</summary>
    [Fact]
    public void TwoRecordsOfOneKindFail() =>
        Assert.Contains("error PCLI0105: Flow and PlantedFlow both claim sdlc:Flow", Probe.Kinds("duplicate").Output, StringComparison.Ordinal);
}
