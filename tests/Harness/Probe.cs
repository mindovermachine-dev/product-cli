using System;
using System.Collections.Generic;
using System.IO;

namespace ProductCli.Testing;

/// <summary>
/// Builds a probe under tests/fixtures/ with `dotnet build`, under the
/// repository's real build files (Directory.Build.*, .globalconfig, the
/// analyzers' build props), and returns what the compiler wrote.
/// </summary>
/// <remarks>
/// The probe builds into its own temporary directory, against the outputs the
/// solution build already made (`--no-dependencies`, `RestoreRecursive=false`),
/// so probes run in parallel and write nothing under src/.
/// </remarks>
internal static class Probe
{
    /// <summary>The layering probe, declaring <paramref name="layer"/> (none if null) and referencing the <c>src/</c> project <paramref name="references"/> (none if null).</summary>
    internal static CommandResult Layering(int? layer, string? references)
    {
        Dictionary<string, string> properties = [];
        if (layer is int value)
        {
            properties["ProbeLayer"] = value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        if (references is not null)
        {
            string project = Repository.PathOf($"src/{references}/{references}.csproj");
            string assembly = Repository.PathOf($"src/{references}/bin/{Repository.Configuration}/net10.0/{references}.dll");
            if (!File.Exists(assembly))
            {
                throw new InvalidOperationException($"{assembly} is not built. Build the solution first: the probe builds against its outputs.");
            }

            properties["ProbeReference"] = project;
        }

        return Build("tests/fixtures/layering/ProductCli.Probe.csproj", properties);
    }

    /// <summary>The build-policy probe, with one plant (none if null).</summary>
    internal static CommandResult BuildPolicy(string? plant)
    {
        Dictionary<string, string> properties = [];
        if (plant is not null)
        {
            properties["ProbePlant"] = plant;
        }

        return Build("tests/fixtures/build-policy/ProductCli.PolicyProbe.csproj", properties);
    }

    /// <summary>
    /// The edition probe (ADR-0015 D5), checking the two edition files in
    /// <paramref name="directory"/> against the real pin, declared in hash
    /// order, or in the other order if <paramref name="reversed"/>.
    /// </summary>
    internal static CommandResult Edition(string directory, bool reversed)
    {
        Dictionary<string, string> properties = new()
        {
            ["ProbeEditionDirectory"] = directory,
            ["ProbeEditionOrder"] = reversed ? "reversed" : "pinned",
        };

        return Build("tests/fixtures/edition/ProductCli.EditionProbe.csproj", properties);
    }

    /// <summary>The node-kind probe (ADR-0018 D4): the real Vocabulary sources and generator, with one plant (none if null).</summary>
    internal static CommandResult Kinds(string? plant)
    {
        Dictionary<string, string> properties = [];
        if (plant is not null)
        {
            properties["ProbePlant"] = plant;
        }

        return Build("tests/fixtures/kinds/ProductCli.KindsProbe.csproj", properties);
    }

    private static CommandResult Build(string probe, Dictionary<string, string> properties)
    {
        string artifacts = Path.Combine(Path.GetTempPath(), "productcli-probe-" + Guid.NewGuid().ToString("N"));
        try
        {
            List<string> arguments =
            [
                "build", Repository.PathOf(probe),
                "-c", Repository.Configuration,
                "--no-dependencies",
                "-nologo",
                "-p:RestoreRecursive=false",
                $"-p:ProbeArtifacts={artifacts}",
            ];
            foreach (KeyValuePair<string, string> property in properties)
            {
                arguments.Add($"-p:{property.Key}={property.Value}");
            }

            return Command.Run("dotnet", arguments);
        }
        finally
        {
            if (Directory.Exists(artifacts))
            {
                Directory.Delete(artifacts, recursive: true);
            }
        }
    }
}
