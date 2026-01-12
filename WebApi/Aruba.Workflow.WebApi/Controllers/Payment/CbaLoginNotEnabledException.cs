using System;
using System.Runtime.Serialization;

namespace Aruba.Workflow.WebApi.Controllers.Payment
{
    [Serializable]
    public class CbaLoginNotEnabledException : Exception
    {
        public CbaLoginNotEnabledException()
            : base()
        {
        }

        public CbaLoginNotEnabledException(string message)
            : base(message)
        {
        }

        public CbaLoginNotEnabledException(string message, Exception inner)
            : base(message, inner)
        {
        }

        protected CbaLoginNotEnabledException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}