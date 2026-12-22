using System.Collections.Generic;

namespace Functional.ResultType;

/// <summary>
/// Default implementation of <see cref="ISuccess"/>.
/// </summary>
public sealed class Success : ReasonBase, ISuccess
{
    private Success(string message, IDictionary<string, object>? metadata) : base(message, metadata)
    {
    }

    /// <summary>
    /// Creates a success.
    /// </summary>
    /// <param name="message">The text that describes the reason.</param>
    /// <param name="metadata">Additional data. An empty dictionary is used when it is null.</param>
    /// <returns>The new instance.</returns>
    public static Success Create(string message, IDictionary<string, object>? metadata = null) =>
        new(message, metadata);
}
