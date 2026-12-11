using System;
using System.IO;
using System.Text;

namespace ProductCli.Vocabulary.TermIndex;

/// <summary>
/// Writes the term table of an <c>sdlc:</c> edition (ADR-0018 D3).
/// Arguments: the table to write, the edition's <c>ontology.ttl</c>, its <c>shapes.ttl</c>.
/// </summary>
internal static class Program
{
    private static int Main(string[] arguments)
    {
        if (arguments.Length != 3)
        {
            Console.Error.WriteLine("usage: ProductCli.Vocabulary.TermIndex <table> <ontology.ttl> <shapes.ttl>");
            return 2;
        }

        try
        {
            Edition edition = new();
            edition.Read(arguments[1]);
            edition.Read(arguments[2]);
            string table = TermTable.Write(edition);

            string? directory = Path.GetDirectoryName(Path.GetFullPath(arguments[0]));
            if (directory is not null)
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(arguments[0], table, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            return 0;
        }
        catch (InvalidDataException failure)
        {
            Console.Error.WriteLine($"error PCLI0100: {failure.Message}");
            return 1;
        }
    }
}
