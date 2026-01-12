using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Common.CloudDcs
{
    public class CloudDcsException : MessageCodeException
    {
        public CloudDcsException() : base() { }

        public CloudDcsException(MessageCode messageCode) : base(messageCode) { }

        public CloudDcsException(MessageCode messageCode, Exception systemException) : base(messageCode, systemException) { }

    }
}