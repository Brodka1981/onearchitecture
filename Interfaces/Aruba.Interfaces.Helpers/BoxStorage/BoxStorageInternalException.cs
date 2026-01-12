using Aruba.Interfaces.Helpers.BoxStorage.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace System
{
    [Serializable]
    public class BoxStorageInternalException : Exception
    {
        private ProxyResponseCode _code;

        public BoxStorageInternalException() { }

        protected BoxStorageInternalException(SerializationInfo info, StreamingContext context) : base(info, context) { }

        public BoxStorageInternalException(ProxyResponseCode code, string message) : base(message)
        {
            _code = code;
        }

        public ProxyResponseCode ErrorCode
        {
            get
            {
                return _code;
            }
        }
    }
}
