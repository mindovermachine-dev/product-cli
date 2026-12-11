using System;

namespace ProductCli.Vocabulary;

/// <summary>
/// A graph that the kind records cannot read: a term of the wrong kind, more
/// values than a property takes, a triple no kind carries, or a typed subject
/// of no kind (ADR-0018 D4). Reading never drops a triple or guesses a value.
/// </summary>
public sealed class NodeReadException : Exception
{
    /// <summary>A read failure, described for a person.</summary>
    public NodeReadException()
    {
    }

    /// <summary>A read failure, described for a person.</summary>
    /// <param name="message">What was found, and what the kind takes.</param>
    public NodeReadException(string message)
        : base(message)
    {
    }

    /// <summary>A read failure, described for a person.</summary>
    /// <param name="message">What was found, and what the kind takes.</param>
    /// <param name="innerException">The failure underneath.</param>
    public NodeReadException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
