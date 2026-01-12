using System;

namespace Aruba.ServiceReferences
{
    [Serializable]
    public class ServiceReferenceException : Exception
    {
        public ServiceReferenceException() : base()
        { }

        public ServiceReferenceException(string message) : base(message)
        { }

        public ServiceReferenceException(string message, Exception innerException) : base(message, innerException)
        { }
    }
}
