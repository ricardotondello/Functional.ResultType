using System.Collections.Generic;

namespace Functional.ResultType;

/// <summary>
/// Default implementation of <see cref="IError"/>.
/// </summary>
public sealed class Error : ReasonBase, IError
{
    private Error(string message, IDictionary<string, object>? metadata) : base(message, metadata)
    {
    }

    /// <summary>
    /// Creates an error.
    /// </summary>
    /// <param name="message">The text that describes the reason.</param>
    /// <param name="metadata">Additional data. An empty dictionary is used when it is null.</param>
    /// <returns>The new instance.</returns>
    public static Error Create(string message, IDictionary<string, object>? metadata = null) => new(message, metadata);
}
