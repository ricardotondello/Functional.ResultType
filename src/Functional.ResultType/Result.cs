using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Functional.ResultType;


/// <summary>
/// The outcome of an operation: a value, a status, and the reasons behind it.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
public record Result<T>
{
    private static readonly Result<T> FailDefaultResult = new(false, default!, Enumerable.Empty<IReason>());

    private static readonly Result<T> FailDefaultResultTypeMismatch = new(false, default!, new[] { Error.Create("Type mismatch") });

    /// <summary>
    /// Whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; }
    /// <summary>
    /// The value of the result. It is also available on a failed result, where it may be null.
    /// </summary>
    public T Value { get; }
    private IEnumerable<IReason>? Reasons { get; }
    /// <summary>
    /// The type of the value, <typeparamref name="T"/>.
    /// </summary>
    public Type Type => typeof(T);
    /// <summary>
    /// Whether <see cref="Errors"/> has any items. A failed result can have none.
    /// </summary>
    public bool HasErrors { get; }
    /// <summary>
    /// Whether <see cref="Successes"/> has any items. A successful result can have none.
    /// </summary>
    public bool HasSuccesses { get; }
    /// <summary>
    /// The errors attached to the result.
    /// </summary>
    public IReadOnlyList<IError> Errors { get; }
    /// <summary>
    /// The successes attached to the result.
    /// </summary>
    public IReadOnlyList<ISuccess> Successes { get; }

    private Result(bool isSuccess, T value, IEnumerable<IReason>? reasons)
    {
        IsSuccess = isSuccess;
        Value = value;
        Reasons = reasons ?? Enumerable.Empty<IReason>();

        var enumerable = Reasons as IReason[] ?? Reasons.ToArray();
        Errors = new ReadOnlyCollection<IError>(enumerable.OfType<IError>().ToArray());
        Successes = new ReadOnlyCollection<ISuccess>(enumerable.OfType<ISuccess>().ToArray());
        HasErrors = Errors.Count > 0;
        HasSuccesses = Successes.Count > 0;
    }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <param name="value">The value to hold.</param>
    /// <param name="successes">The successes to attach.</param>
    /// <returns>A successful result.</returns>
    public static Result<T> Success(T value, IEnumerable<ISuccess>? successes = null) => new(true, value, successes);
    /// <summary>
    /// Creates a failed result.
    /// </summary>
    /// <param name="value">The value to hold.</param>
    /// <param name="errors">The errors to attach.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Fail(T value, IEnumerable<IError>? errors = null) => new(false, value, errors);

    /// <summary>
    /// Creates a successful result when the object is a <typeparamref name="T"/>.
    /// </summary>
    /// <param name="obj">The object to wrap.</param>
    /// <param name="result">A successful result holding the object, or a failed result when it is null or of another type.</param>
    /// <returns><c>true</c> if the object is a <typeparamref name="T"/>, otherwise <c>false</c>.</returns>
    public static bool TryParse(object? obj, out Result<T> result)
    {
        switch (obj)
        {
            case null:
                result = FailDefaultResult;
                return false;
            case T castedValue:
                result = Success(castedValue);
                return true;
            default:
                result = FailDefaultResultTypeMismatch;
                return false;
        }
    }
}
