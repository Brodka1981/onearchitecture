using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba
{
    public static class SafeOperationHelper
    {
        /// <summary>
        /// Executes the code specified in the action parameter wrapped by a try/catch block.
        /// Logs the result of the operation in the return value.
        /// </summary>
        public static SafeOperationResult Safe(Action a)
        {
            try
            {
                a();
                return new SafeOperationResult(true);
            }
            catch (Exception ex)
            {
                return new SafeOperationResult(false, ex);
            }
        }

        public static bool AllSuccessful(params SafeOperationResult[] results)
        {
            return results.All(r => r.IsSuccess);
        }

        public static IEnumerable<Exception> GetExceptions(params SafeOperationResult[] results)
        {
            return results.Where(r => !r.IsSuccess).Select(r => r.MaybeThrownException).ToList();
        }

        public static void ThrowIfUnsuccessful(params SafeOperationResult[] results)
        {
            if (results == null)
                return;

            var unsuccessfulOperations = results.Where(r => !r.IsSuccess);
            var unsuccessfulOperationsCount = unsuccessfulOperations.Count();

            if (unsuccessfulOperationsCount == 1)
                throw unsuccessfulOperations.First().MaybeThrownException;

            if (unsuccessfulOperationsCount > 1)
                throw new AggregateException(unsuccessfulOperations.Select(uo => uo.MaybeThrownException));
        }
    }

    public sealed class SafeOperationResult
    {
        public bool IsSuccess { get; }
        public Exception MaybeThrownException { get; }

        public SafeOperationResult(bool isSuccess, Exception exception = null)
        {
            IsSuccess = isSuccess;
            MaybeThrownException = exception;
        }
    }
}
