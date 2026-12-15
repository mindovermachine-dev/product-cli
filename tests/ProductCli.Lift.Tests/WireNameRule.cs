using System.Linq;
using System.Text.RegularExpressions;

namespace ProductCli.Lift.Tests;

/// <summary>
/// The wire-name rule of ADR-0016 D7 (DDD-dec-125 R-5): the label split into
/// words at every run outside [A-Za-z0-9] and at camelCase boundaries,
/// lowercased, joined with '-' for commands, events, invariants and subject
/// kinds, and with '_' for fields and claims.
/// </summary>
internal static partial class WireNameRule
{
    internal static string Kebab(string label) => string.Join('-', Words(label));

    internal static string Snake(string label) => string.Join('_', Words(label));

    private static string[] Words(string label) =>
        [.. Word().Matches(label).Select(m => m.Value.ToLowerInvariant())];

    [GeneratedRegex("[A-Z]+(?![a-z])|[A-Z]?[a-z]+|[0-9]+", RegexOptions.CultureInvariant)]
    private static partial Regex Word();
}
