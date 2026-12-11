namespace ProductCli.Vocabulary.Kinds;

/// <summary>PCLI0103: sdlc:isAggregateRoot is an xsd:boolean, and the record declares text.</summary>
[ValueNode]
public sealed partial record PlantedRoot
{
    /// <summary>A boolean term, declared as text.</summary>
    [Term("sdlc:isAggregateRoot")]
    public Text? IsAggregateRoot { get; init; }
}
