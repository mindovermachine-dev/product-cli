using System.Collections.Immutable;
using System.Linq;
using System.Text;
using ProductCli.Vocabulary.Kinds;
using Varve.Turtle;
using Xunit;

namespace ProductCli.Vocabulary.Tests;

/// <summary>
/// #59, its first half: a value object's own fields are <c>sdlc:Field</c>
/// elements within it (chapter 3, "Elements within an owner"). Observed as
/// the canonical bytes written, and as the same bytes after reading them back
/// (ADR-0006).
/// </summary>
public sealed class ValueObjectFieldsTests
{
    private const string P = "https://example.test/products/shop";
    private const string Sdlc = "https://decision-driven-design.dk/ns/sdlc#";
    private const string Xsd = "http://www.w3.org/2001/XMLSchema#";

    private static ImmutableArray<WhatElement> Money() =>
    [
        new ValueObject { Iri = new(P + "/what/01M610JNAMVALUE0BJECT0000A"), Within = new(P + "/what/01M610JNAMC0NTEXT000000000"), Label = new("Money"), Definition = new("An amount in one currency.") },
        new Field { Iri = new(P + "/what/01M610JNAMF1E1DAM0VNT000000"), Within = new(P + "/what/01M610JNAMVALUE0BJECT0000A"), Label = new("amount"), FieldType = new(Xsd + "integer") },
        new Field { Iri = new(P + "/what/01M610JNAMF1E1DCVRRENCY0000"), Within = new(P + "/what/01M610JNAMVALUE0BJECT0000A"), Label = new("currency"), FieldType = new(Xsd + "string") },
    ];

    /// <summary>The value object and its two fields write exactly these canonical N-Quads.</summary>
    [Fact]
    public void AValueObjectsFieldsAreFieldElementsWithinIt()
    {
        string written = Encoding.UTF8.GetString(Rdf.Canonical(WhatGraph.Write(Money())));

        string expected =
            $"<{P}/what/01M610JNAMF1E1DAM0VNT000000> <http://www.w3.org/1999/02/22-rdf-syntax-ns#type> <{Sdlc}Field> .\n" +
            $"<{P}/what/01M610JNAMF1E1DAM0VNT000000> <http://www.w3.org/2000/01/rdf-schema#label> \"amount\" .\n" +
            $"<{P}/what/01M610JNAMF1E1DAM0VNT000000> <{Sdlc}fieldType> <{Xsd}integer> .\n" +
            $"<{P}/what/01M610JNAMF1E1DAM0VNT000000> <{Sdlc}within> <{P}/what/01M610JNAMVALUE0BJECT0000A> .\n" +
            $"<{P}/what/01M610JNAMF1E1DCVRRENCY0000> <http://www.w3.org/1999/02/22-rdf-syntax-ns#type> <{Sdlc}Field> .\n" +
            $"<{P}/what/01M610JNAMF1E1DCVRRENCY0000> <http://www.w3.org/2000/01/rdf-schema#label> \"currency\" .\n" +
            $"<{P}/what/01M610JNAMF1E1DCVRRENCY0000> <{Sdlc}fieldType> <{Xsd}string> .\n" +
            $"<{P}/what/01M610JNAMF1E1DCVRRENCY0000> <{Sdlc}within> <{P}/what/01M610JNAMVALUE0BJECT0000A> .\n" +
            $"<{P}/what/01M610JNAMVALUE0BJECT0000A> <http://www.w3.org/1999/02/22-rdf-syntax-ns#type> <{Sdlc}ValueObject> .\n" +
            $"<{P}/what/01M610JNAMVALUE0BJECT0000A> <http://www.w3.org/2000/01/rdf-schema#label> \"Money\" .\n" +
            $"<{P}/what/01M610JNAMVALUE0BJECT0000A> <{Sdlc}definition> \"An amount in one currency.\" .\n" +
            $"<{P}/what/01M610JNAMVALUE0BJECT0000A> <{Sdlc}within> <{P}/what/01M610JNAMC0NTEXT000000000> .\n";

        Assert.Equal(expected, written);
    }

    /// <summary>Read back from its bytes, the value object and its fields write the same bytes.</summary>
    [Fact]
    public void AValueObjectWithItsFieldsReadsBackToTheSameBytes()
    {
        byte[] written = Rdf.Canonical(WhatGraph.Write(Money()));

        ImmutableArray<WhatElement> read = WhatGraph.Read(Rdf.Parse(written, RdfSyntax.NQuads));

        Assert.Equal(written, Rdf.Canonical(WhatGraph.Write(read)));
        Assert.Equal(2, read.Count(e => e is Field { Within: { Value: P + "/what/01M610JNAMVALUE0BJECT0000A" } }));
    }
}
