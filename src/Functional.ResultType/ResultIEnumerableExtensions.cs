using System;
using System.Collections.Generic;
using System.Linq;

namespace Functional.ResultType;

/// <summary>
/// Extension methods for sequences of <see cref="Result{T}"/>.
/// </summary>
public static class ResultIEnumerableExtensions
{
    /// <summary>Extensions for a sequence of results.</summary>
    /// <typeparam name="T">The type of the value held by the result.</typeparam>
    /// <param name="list">The results to read.</param>
    extension<T>(IEnumerable<Result<T>> list)
    {
        /// <summary>
        /// Returns the values of the successful results.
        /// </summary>
        /// <returns>The values, in the order of the source.</returns>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        public IEnumerable<T> CollectSuccess() => list.Collect(true);

        /// <summary>
        /// Returns the values of the failed results.
        /// </summary>
        /// <returns>The values, in the order of the source.</returns>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        public IEnumerable<T> CollectFails() => list.Collect(false);

        private IEnumerable<T> Collect(bool isSuccess)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list), "is null");
            }

            var collected = list.Where(w => w.IsSuccess == isSuccess).Select(s => s.Value);
            return collected;
        }
    }
}
