using System;

namespace Aruba.Workflow.Services.Payment
{
    [Serializable]
    public class CBAException : Exception
    {
        public CBAException() : base()
        { }

        public CBAException(string message) : base(message)
        { }

        public CBAException(string message, Exception innerException) : base(message, innerException)
        { }
    }
}
