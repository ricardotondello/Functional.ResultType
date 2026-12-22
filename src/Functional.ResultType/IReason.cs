using System.Collections.Generic;

namespace Functional.ResultType;

/// <summary>
/// Explains the outcome of an operation.
/// </summary>
public interface IReason
{
    /// <summary>
    /// The text that describes the reason.
    /// </summary>
    string Message { get; }

    /// <summary>
    /// Additional data about the reason.
    /// </summary>
    IDictionary<string, object> Metadata { get; }
}
