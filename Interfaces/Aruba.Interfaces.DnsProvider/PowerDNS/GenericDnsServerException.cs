using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider.PowerDNS
{
    [Serializable]
    public class GenericDnsServerException : Exception
    {
        public GenericDnsServerException() { }
        public GenericDnsServerException(string message) : base(message) { }
        public GenericDnsServerException(string message, Exception inner) : base(message, inner) { }
        protected GenericDnsServerException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }
}
