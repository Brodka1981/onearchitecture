using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTest.Common
{
    public static class AssertEx
    {
        /// <summary>
        /// Execute <paramref name="action"/> and expect it throws exactly <typeparamref name="TException"/>.
        /// Test fails if <paramref name="action"/> does not throw any exception or throws any other exceptions.
        /// </summary>
        /// <typeparam name="TException">Expected excpetion to catch</typeparam>
        /// <param name="action">Action under test</param>
        public static void Throws<TException>(Action action) where TException : Exception
        {
            Throws(action, typeof(TException));
        }

        private static void Throws(Action action, Type exceptionType)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                if (ex.GetType() == exceptionType)
                {
                    Assert.IsTrue(true); // Pass
                    return;
                }

                Assert.Fail($"Expected {exceptionType}, received {ex.GetType().Name}. {ex}");
            }

            Assert.Fail($"Expected {exceptionType}, received nothing");
        }

        /// <summary>
        /// Execute <paramref name="action"/> and expect it throws <typeparamref name="TException"/> or any derivates.
        /// Test fails if <paramref name="action"/> does not throw any exception or throws any other exceptions (other than <typeparamref name="TException"/> and derivates).
        /// </summary>
        /// <typeparam name="TException">Expected excpetion to catch</typeparam>
        /// <param name="action">Action under test</param>
        public static void ThrowsAny<TException>(Action action) where TException : Exception
        {
            ThrowsAny(action, typeof(TException));
        }

        private static void ThrowsAny(Action action, Type exceptionType)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                if (exceptionType.IsAssignableFrom(ex.GetType()))
                {
                    Assert.IsTrue(true); // Pass
                    return;
                }

                Assert.Fail($"Expected {exceptionType}, received {ex.GetType().Name}. {ex}");
            }

            Assert.Fail($"Expected {exceptionType}, received nothing");
        }
    }
}
