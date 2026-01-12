using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider.PowerDNS
{
    [Serializable]
    public class DnsServerConnectionException : Exception
    {
        public DnsServerConnectionException() { }
        public DnsServerConnectionException(string message) : base(message) { }
        public DnsServerConnectionException(string message, Exception inner) : base(message, inner) { }
        protected DnsServerConnectionException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }
}
