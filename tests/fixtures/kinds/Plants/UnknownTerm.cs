namespace ProductCli.Vocabulary.Kinds;

/// <summary>PCLI0102: sdlc:colour is no term of the edition.</summary>
[ValueNode]
public sealed partial record PlantedColour
{
    /// <summary>A term the edition does not have.</summary>
    [Term("sdlc:colour")]
    public Text? Colour { get; init; }
}
