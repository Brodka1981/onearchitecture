using System;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider.HMS
{
    /// <summary>
    /// Common error type for all exceptions raised by AGConnect APIs.
    /// </summary>
    [Serializable]
    public class AGConnectException : Exception
    {
        internal AGConnectException() {}

        internal AGConnectException(string message)
        : base(message) { }

        internal AGConnectException(string message, Exception inner)
        : base(message, inner) { }

        /// <inheritdoc/>
        protected AGConnectException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    }
}
