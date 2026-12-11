using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace ProductCli.Vocabulary.Generator;

/// <summary>What a property's value is, as the record declares it.</summary>
internal enum ValueCategory
{
    Unsupported,
    ElementIri,
    VocabularyIri,
    Text,
    Flag,
    Literal,
    Node,
}

/// <summary>How many values a property takes.</summary>
internal enum ValueShape
{
    Unsupported,
    One,
    Many,
    List,
}

/// <summary>A source location, kept as values so that the model compares equal across runs.</summary>
internal sealed record Place(string Path, TextSpan Span, LinePositionSpan Lines)
{
    internal static Place Of(Location? location) =>
        location is null || !location.IsInSource
            ? new Place(string.Empty, default, default)
            : new Place(location.SourceTree!.FilePath, location.SourceSpan, location.GetLineSpan().Span);

    internal Location ToLocation() => Path.Length == 0 ? Location.None : Location.Create(Path, Span, Lines);
}

/// <summary>One property of a record that carries a term.</summary>
internal sealed record TermProperty(
    string Name,
    string CompactIri,
    bool Ordered,
    ValueCategory Category,
    ValueShape Shape,
    string ElementType,
    string DeclaredType,
    Place Place);

/// <summary>One record: a node kind, or a value inside a description.</summary>
internal sealed record RecordModel(
    string Name,
    string FullName,
    bool IsKind,
    string CompactClassIri,
    string? Cli,
    EquatableArray<TermProperty> Properties,
    Place Place);

/// <summary>An immutable array with value equality, for the generator's incremental model.</summary>
internal readonly struct EquatableArray<T> : IEquatable<EquatableArray<T>>, IEnumerable<T>
{
    private readonly ImmutableArray<T> _items;

    internal EquatableArray(ImmutableArray<T> items) => _items = items;

    internal ImmutableArray<T> Items => _items.IsDefault ? [] : _items;

    public bool Equals(EquatableArray<T> other) => Items.SequenceEqual(other.Items);

    public override bool Equals(object? obj) => obj is EquatableArray<T> other && Equals(other);

    public override int GetHashCode()
    {
        int hash = 17;
        foreach (T item in Items)
        {
            hash = unchecked((hash * 31) + (item is null ? 0 : EqualityComparer<T>.Default.GetHashCode(item)));
        }

        return hash;
    }

    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)Items).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
