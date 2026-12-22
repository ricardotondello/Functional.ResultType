using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Functional.ResultType;

/// <summary>
/// Extension methods for creating, observing and chaining <see cref="Result{T}"/> instances.
/// </summary>
public static class ResultExtensions
{
    /// <summary>Extensions that wrap any object in a <see cref="Result{T}"/>.</summary>
    /// <param name="value">The object to wrap. It must be castable to the type of the result.</param>
    extension(object value)
    {
        /// <summary>
        /// Wraps the object in a successful result.
        /// </summary>
        /// <typeparam name="T">The type of the value held by the result.</typeparam>
        /// <returns>A successful result holding the object.</returns>
        /// <exception cref="InvalidCastException">The object cannot be cast to <typeparamref name="T"/>.</exception>
        public Result<T> ToResultSuccess<T>() => Result<T>.Success((T)value);

        /// <summary>
        /// Wraps the object in a successful result with the given successes.
        /// </summary>
        /// <typeparam name="T">The type of the value held by the result.</typeparam>
        /// <param name="successes">The successes to attach to the result.</param>
        /// <returns>A successful result holding the object.</returns>
        /// <exception cref="InvalidCastException">The object cannot be cast to <typeparamref name="T"/>.</exception>
        public Result<T> ToResultSuccess<T>(IEnumerable<ISuccess> successes) =>
            Result<T>.Success((T)value, successes);

        /// <summary>
        /// Wraps the object in a failed result.
        /// </summary>
        /// <typeparam name="T">The type of the value held by the result.</typeparam>
        /// <returns>A failed result holding the object.</returns>
        /// <exception cref="InvalidCastException">The object cannot be cast to <typeparamref name="T"/>.</exception>
        public Result<T> ToResultFail<T>() => Result<T>.Fail((T)value);

        /// <summary>
        /// Wraps the object in a failed result with the given errors.
        /// </summary>
        /// <typeparam name="T">The type of the value held by the result.</typeparam>
        /// <param name="errors">The errors to attach to the result.</param>
        /// <returns>A failed result holding the object.</returns>
        /// <exception cref="InvalidCastException">The object cannot be cast to <typeparamref name="T"/>.</exception>
        public Result<T> ToResultFail<T>(IEnumerable<IError> errors) =>
            Result<T>.Fail((T)value, errors);

        /// <summary>
        /// Wraps the object in a result whose status is derived from the reasons:
        /// successful when they are all <see cref="ISuccess"/>, failed when they are all <see cref="IError"/>.
        /// </summary>
        /// <typeparam name="T">The type of the value held by the result.</typeparam>
        /// <param name="reasons">The reasons to attach to the result.</param>
        /// <returns>A result holding the object and the reasons.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="reasons"/> is null.</exception>
        /// <exception cref="InvalidOperationException">The reasons contain neither successes nor errors, or contain both.</exception>
        /// <exception cref="InvalidCastException">The object cannot be cast to <typeparamref name="T"/>.</exception>
        public Result<T> FromReasons<T>(IEnumerable<IReason> reasons)
        {
            var reasonsList = reasons == null
                ? throw new ArgumentNullException(nameof(reasons), "is null")
                : reasons.ToArray();

            var errors = reasonsList.OfType<IError>().ToArray();
            var successes = reasonsList.OfType<ISuccess>().ToArray();

            if (errors.Length == 0 && successes.Length == 0)
            {
                throw new InvalidOperationException(
                    $"The status cannot be defined! Reason: {nameof(reasons)} has no {nameof(ISuccess)} or {nameof(IError)} items.");
            }

            if (successes.Length > 0 && errors.Length > 0)
            {
                throw new InvalidOperationException(
                    $"The status cannot be defined! Reason: {nameof(reasons)} has both {nameof(ISuccess)} and {nameof(IError)} items.");
            }

            return successes.Length > 0 ? Result<T>.Success((T)value, successes) : Result<T>.Fail((T)value, errors);
        }

        /// <summary>
        /// Wraps the object in a failed result, with the exception text, including its stack trace, as the error message.
        /// </summary>
        /// <typeparam name="T">The type of the value held by the result.</typeparam>
        /// <param name="exception">The exception to convert to an error.</param>
        /// <returns>A failed result holding the object.</returns>
        /// <exception cref="InvalidCastException">The object cannot be cast to <typeparamref name="T"/>.</exception>
        public Result<T> FromException<T>(Exception exception)
        {
            var errors = new[] { Error.Create(exception.ToString()) };
            return Result<T>.Fail((T)value, errors);
        }

        /// <summary>
        /// Wraps the object in a result with the given status.
        /// Reasons that do not match the status are ignored.
        /// </summary>
        /// <typeparam name="T">The type of the value held by the result.</typeparam>
        /// <param name="isSuccess">Whether the result is successful.</param>
        /// <param name="reasons">The reasons to attach to the result.</param>
        /// <returns>A result holding the object.</returns>
        /// <exception cref="ArgumentNullException">The object is null.</exception>
        /// <exception cref="InvalidCastException">The object cannot be cast to <typeparamref name="T"/>.</exception>
        public Result<T> From<T>(bool isSuccess, IEnumerable<IReason>? reasons = null)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value), "is null");
            }

            // ReSharper disable once UseCollectionExpression
            var reasonsList = reasons == null ? Array.Empty<IReason>() : reasons.ToArray();

            return isSuccess
                ? value.ToResultSuccess<T>(reasonsList.OfType<ISuccess>().ToArray())
                : value.ToResultFail<T>(reasonsList.OfType<IError>().ToArray());
        }
    }

    /// <summary>Extensions for a <see cref="Result{T}"/>.</summary>
    /// <typeparam name="T">The type of the value held by the result.</typeparam>
    /// <param name="result">The source result.</param>
    extension<T>(Result<T> result)
    {
        /// <summary>
        /// Executes the action if the result is successful.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Result<T> WhenSuccess(Action action)
        {
            if (result.IsSuccess)
            {
                action();
            }

            return result;
        }

        /// <summary>
        /// Executes the action with the value of the result if the result is successful.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Result<T> WhenSuccess(Action<T> action)
        {
            if (result.IsSuccess)
            {
                action(result.Value);
            }

            return result;
        }

        /// <summary>
        /// Executes the action with the result if the result is successful.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Result<T> WhenSuccess(Action<Result<T>> action)
        {
            if (result.IsSuccess)
            {
                action(result);
            }

            return result;
        }

        /// <summary>
        /// Executes the action if the result is failed.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Result<T> WhenFail(Action action)
        {
            if (!result.IsSuccess)
            {
                action();
            }

            return result;
        }

        /// <summary>
        /// Executes the action with the value of the result if the result is failed.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Result<T> WhenFail(Action<T> action)
        {
            if (!result.IsSuccess)
            {
                action(result.Value);
            }

            return result;
        }

        /// <summary>
        /// Executes the action with the result if the result is failed.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Result<T> WhenFail(Action<Result<T>> action)
        {
            if (!result.IsSuccess)
            {
                action(result);
            }

            return result;
        }

        /// <summary>
        /// Executes one of two actions, depending on whether the result is successful or failed.
        /// </summary>
        /// <param name="actionSuccess">The action to execute on success.</param>
        /// <param name="actionFail">The action to execute on failure.</param>
        /// <returns>The original result.</returns>
        public Result<T> WhenMatch(Action actionSuccess, Action actionFail)
        {
            if (result.IsSuccess)
            {
                actionSuccess();
            }
            else
            {
                actionFail();
            }

            return result;
        }

        /// <summary>
        /// Executes one of two actions with the value of the result, depending on whether the result is successful or failed.
        /// </summary>
        /// <param name="actionSuccess">The action to execute on success.</param>
        /// <param name="actionFail">The action to execute on failure.</param>
        /// <returns>The original result.</returns>
        public Result<T> WhenMatch(Action<T> actionSuccess, Action<T> actionFail)
        {
            if (result.IsSuccess)
            {
                actionSuccess(result.Value);
            }
            else
            {
                actionFail(result.Value);
            }

            return result;
        }

        /// <summary>
        /// Executes one of two actions with the result, depending on whether the result is successful or failed.
        /// </summary>
        /// <param name="actionSuccess">The action to execute on success.</param>
        /// <param name="actionFail">The action to execute on failure.</param>
        /// <returns>The original result.</returns>
        public Result<T> WhenMatch(Action<Result<T>> actionSuccess,
            Action<Result<T>> actionFail)
        {
            if (result.IsSuccess)
            {
                actionSuccess(result);
            }
            else
            {
                actionFail(result);
            }

            return result;
        }

        /// <summary>
        /// Continues with the result of the function if the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public Result<T> OnSuccess(Func<Result<T>> fn) => result.IsSuccess ? fn() : result;

        /// <summary>
        /// Continues with the result of the function, called with the value of the result, if the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public Result<T> OnSuccess(Func<T, Result<T>> fn) =>
            result.IsSuccess ? fn(result.Value) : result;

        /// <summary>
        /// Continues with the result of the function, called with the result, if the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public Result<T> OnSuccess(Func<Result<T>, Result<T>> fn) =>
            result.IsSuccess ? fn(result) : result;

        /// <summary>
        /// Continues with the result of the function if the result is failed.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public Result<T> OnFail(Func<Result<T>> fn) => !result.IsSuccess ? fn() : result;

        /// <summary>
        /// Continues with the result of the function, called with the value of the result, if the result is failed.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public Result<T> OnFail(Func<T, Result<T>> fn) =>
            !result.IsSuccess ? fn(result.Value) : result;

        /// <summary>
        /// Continues with the result of the function, called with the result, if the result is failed.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public Result<T> OnFail(Func<Result<T>, Result<T>> fn) =>
            !result.IsSuccess ? fn(result) : result;

        /// <summary>
        /// Continues with the result of the function, called regardless of whether the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function.</returns>
        public Result<T> OnAny(Func<Result<T>> fn) => fn();

        /// <summary>
        /// Continues with the result of the function, called with the result regardless of whether the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function.</returns>
        public Result<T> OnAny(Func<Result<T>, Result<T>> fn) => fn(result);
    }

    /// <summary>Async extensions for a <see cref="Result{T}"/>.</summary>
    /// <typeparam name="T">The type of the value held by the result.</typeparam>
    /// <param name="result">The source result.</param>
    extension<T>(Result<T> result)
    {
        /// <summary>
        /// Executes the action if the result is successful.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Task<Result<T>> WhenSuccessAsync(Action action)
        {
            if (result.IsSuccess)
            {
                action();
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Executes the action with the value of the result if the result is successful.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Task<Result<T>> WhenSuccessAsync(Action<T> action)
        {
            if (result.IsSuccess)
            {
                action(result.Value);
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Executes the action with the result if the result is successful.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Task<Result<T>> WhenSuccessAsync(Action<Result<T>> action)
        {
            if (result.IsSuccess)
            {
                action(result);
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Executes the action if the result is failed.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Task<Result<T>> WhenFailAsync(Action action)
        {
            if (!result.IsSuccess)
            {
                action();
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Executes the action with the value of the result if the result is failed.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Task<Result<T>> WhenFailAsync(Action<T> action)
        {
            if (!result.IsSuccess)
            {
                action(result.Value);
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Executes the action with the result if the result is failed.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public Task<Result<T>> WhenFailAsync(Action<Result<T>> action)
        {
            if (!result.IsSuccess)
            {
                action(result);
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Executes one of two actions, depending on whether the result is successful or failed.
        /// </summary>
        /// <param name="actionSuccess">The action to execute on success.</param>
        /// <param name="actionFail">The action to execute on failure.</param>
        /// <returns>The original result.</returns>
        public Task<Result<T>> WhenMatchAsync(Action actionSuccess, Action actionFail)
        {
            if (result.IsSuccess)
            {
                actionSuccess();
            }
            else
            {
                actionFail();
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Executes one of two actions with the value of the result, depending on whether the result is successful or failed.
        /// </summary>
        /// <param name="actionSuccess">The action to execute on success.</param>
        /// <param name="actionFail">The action to execute on failure.</param>
        /// <returns>The original result.</returns>
        public Task<Result<T>> WhenMatchAsync(Action<T> actionSuccess,
            Action<T> actionFail)
        {
            if (result.IsSuccess)
            {
                actionSuccess(result.Value);
            }
            else
            {
                actionFail(result.Value);
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Executes one of two actions with the result, depending on whether the result is successful or failed.
        /// </summary>
        /// <param name="actionSuccess">The action to execute on success.</param>
        /// <param name="actionFail">The action to execute on failure.</param>
        /// <returns>The original result.</returns>
        public Task<Result<T>> WhenMatchAsync(Action<Result<T>> actionSuccess,
            Action<Result<T>> actionFail)
        {
            if (result.IsSuccess)
            {
                actionSuccess(result);
            }
            else
            {
                actionFail(result);
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Continues with the result of the function, called with the value of the result, if the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnSuccessAsync(Func<T, Task<Result<T>>> fn) =>
            result.IsSuccess ? await fn(result.Value) : result;

        /// <summary>
        /// Continues with the result of the function if the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnSuccessAsync(Func<Task<Result<T>>> fn) =>
            result.IsSuccess ? await fn() : result;

        /// <summary>
        /// Continues with the result of the function, called with the result, if the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnSuccessAsync(Func<Result<T>, Task<Result<T>>> fn) =>
            result.IsSuccess ? await fn(result) : result;

        /// <summary>
        /// Continues with the result of the function, called with the value of the result, if the result is failed.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnFailAsync(Func<T, Task<Result<T>>> fn) =>
            !result.IsSuccess ? await fn(result.Value) : result;

        /// <summary>
        /// Continues with the result of the function if the result is failed.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnFailAsync(Func<Task<Result<T>>> fn) =>
            !result.IsSuccess ? await fn() : result;

        /// <summary>
        /// Continues with the result of the function, called with the result, if the result is failed.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnFailAsync(Func<Result<T>, Task<Result<T>>> fn) =>
            !result.IsSuccess ? await fn(result) : result;

        /// <summary>
        /// Continues with the result of the function, called regardless of whether the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function.</returns>
        public async Task<Result<T>> OnAnyAsync(Func<Task<Result<T>>> fn) => await fn();

        /// <summary>
        /// Continues with the result of the function, called with the result regardless of whether the result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function.</returns>
        public async Task<Result<T>> OnAnyAsync(Func<Result<T>, Task<Result<T>>> fn) =>
            await fn(result);
    }

    /// <summary>Extensions for a task that produces a <see cref="Result{T}"/>, so async calls can be chained.</summary>
    /// <typeparam name="T">The type of the value held by the result.</typeparam>
    /// <param name="resultTask">The task that produces the result.</param>
    extension<T>(Task<Result<T>> resultTask)
    {
        /// <summary>
        /// Executes the action if the awaited result is successful.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public async Task<Result<T>> WhenSuccessAsync(Action action)
        {
            var result = await resultTask;
            if (result.IsSuccess)
            {
                action();
            }

            return result;
        }

        /// <summary>
        /// Executes the action with the value of the result if the awaited result is successful.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public async Task<Result<T>> WhenSuccessAsync(Action<T> action)
        {
            var result = await resultTask;
            if (result.IsSuccess)
            {
                action(result.Value);
            }

            return result;
        }

        /// <summary>
        /// Executes the action with the result if the awaited result is successful.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public async Task<Result<T>> WhenSuccessAsync(Action<Result<T>> action)
        {
            var result = await resultTask;
            if (result.IsSuccess)
            {
                action(result);
            }

            return result;
        }

        /// <summary>
        /// Executes the action if the awaited result is failed.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public async Task<Result<T>> WhenFailAsync(Action action)
        {
            var result = await resultTask;
            if (!result.IsSuccess)
            {
                action();
            }

            return result;
        }

        /// <summary>
        /// Executes the action with the value of the result if the awaited result is failed.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public async Task<Result<T>> WhenFailAsync(Action<T> action)
        {
            var result = await resultTask;
            if (!result.IsSuccess)
            {
                action(result.Value);
            }

            return result;
        }

        /// <summary>
        /// Executes the action with the result if the awaited result is failed.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <returns>The original result.</returns>
        public async Task<Result<T>> WhenFailAsync(Action<Result<T>> action)
        {
            var result = await resultTask;
            if (!result.IsSuccess)
            {
                action(result);
            }

            return result;
        }

        /// <summary>
        /// Executes one of two actions, depending on whether the awaited result is successful or failed.
        /// </summary>
        /// <param name="actionSuccess">The action to execute on success.</param>
        /// <param name="actionFail">The action to execute on failure.</param>
        /// <returns>The original result.</returns>
        public async Task<Result<T>> WhenMatchAsync(Action actionSuccess,
            Action actionFail)
        {
            var result = await resultTask;
            if (result.IsSuccess)
            {
                actionSuccess();
            }
            else
            {
                actionFail();
            }

            return result;
        }

        /// <summary>
        /// Executes one of two actions with the value of the result, depending on whether the awaited result is successful or failed.
        /// </summary>
        /// <param name="actionSuccess">The action to execute on success.</param>
        /// <param name="actionFail">The action to execute on failure.</param>
        /// <returns>The original result.</returns>
        public async Task<Result<T>> WhenMatchAsync(Action<T> actionSuccess,
            Action<T> actionFail)
        {
            var result = await resultTask;
            if (result.IsSuccess)
            {
                actionSuccess(result.Value);
            }
            else
            {
                actionFail(result.Value);
            }

            return result;
        }

        /// <summary>
        /// Executes one of two actions with the result, depending on whether the awaited result is successful or failed.
        /// </summary>
        /// <param name="actionSuccess">The action to execute on success.</param>
        /// <param name="actionFail">The action to execute on failure.</param>
        /// <returns>The original result.</returns>
        public async Task<Result<T>> WhenMatchAsync(Action<Result<T>> actionSuccess, Action<Result<T>> actionFail)
        {
            var result = await resultTask;
            if (result.IsSuccess)
            {
                actionSuccess(result);
            }
            else
            {
                actionFail(result);
            }

            return result;
        }

        /// <summary>
        /// Continues with the result of the function, called with the value of the result, if the awaited result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnSuccessAsync(Func<T, Task<Result<T>>> fn)
        {
            var result = await resultTask;
            return result.IsSuccess ? await fn(result.Value) : result;
        }

        /// <summary>
        /// Continues with the result of the function if the awaited result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnSuccessAsync(Func<Task<Result<T>>> fn)
        {
            var result = await resultTask;
            return result.IsSuccess ? await fn() : result;
        }

        /// <summary>
        /// Continues with the result of the function, called with the result, if the awaited result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnSuccessAsync(Func<Result<T>, Task<Result<T>>> fn)
        {
            var result = await resultTask;
            return result.IsSuccess ? await fn(result) : result;
        }

        /// <summary>
        /// Continues with the result of the function, called with the value of the result, if the awaited result is failed.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnFailAsync(Func<T, Task<Result<T>>> fn)
        {
            var result = await resultTask;
            return !result.IsSuccess ? await fn(result.Value) : result;
        }

        /// <summary>
        /// Continues with the result of the function if the awaited result is failed.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnFailAsync(Func<Task<Result<T>>> fn)
        {
            var result = await resultTask;
            return !result.IsSuccess ? await fn() : result;
        }

        /// <summary>
        /// Continues with the result of the function, called with the result, if the awaited result is failed.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function, or the original result if the function was not called.</returns>
        public async Task<Result<T>> OnFailAsync(Func<Result<T>, Task<Result<T>>> fn)
        {
            var result = await resultTask;
            return !result.IsSuccess ? await fn(result) : result;
        }

        /// <summary>
        /// Continues with the result of the function, regardless of the source.
        /// The source task is not awaited, so its result and any exception it throws are ignored.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function.</returns>
        public async Task<Result<T>> OnAnyAsync(Func<Task<Result<T>>> fn) =>
            await fn();

        /// <summary>
        /// Continues with the result of the function, called with the result regardless of whether the awaited result is successful.
        /// </summary>
        /// <param name="fn">The function to call.</param>
        /// <returns>The result of the function.</returns>
        public async Task<Result<T>> OnAnyAsync(Func<Result<T>, Task<Result<T>>> fn)
        {
            var result = await resultTask;
            return await fn(result);
        }
    }
}
