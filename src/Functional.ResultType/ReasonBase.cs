using System.Collections.Generic;

namespace Functional.ResultType;

/// <summary>
/// Base class for reasons. Derive from it to create your own errors and successes.
/// </summary>
public abstract class ReasonBase : IReason
{
    /// <inheritdoc />
    public string Message { get; }
    /// <inheritdoc />
    public IDictionary<string, object> Metadata { get; }

    /// <summary>
    /// Initializes the reason.
    /// </summary>
    /// <param name="message">The text that describes the reason.</param>
    /// <param name="metadata">Additional data. An empty dictionary is used when it is null.</param>
    protected ReasonBase(string message, IDictionary<string, object>? metadata)
    {
        Message = message;
        Metadata = metadata ?? new Dictionary<string, object>();
    }
}
