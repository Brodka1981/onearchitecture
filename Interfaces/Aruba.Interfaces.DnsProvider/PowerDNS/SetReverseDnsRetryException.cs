using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider.PowerDNS
{
    [Serializable]
    public class SetReverseDnsRetryException : Exception
    {
        public SetReverseDnsRetryException() { }
        public SetReverseDnsRetryException(string message) : base(message) { }
        public SetReverseDnsRetryException(string message, Exception inner) : base(message, inner) { }
        protected SetReverseDnsRetryException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    }
}
