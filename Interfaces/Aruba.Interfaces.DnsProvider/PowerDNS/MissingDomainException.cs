using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider.PowerDNS
{
    [Serializable]
    public class MissingDomainException : Exception
    {
        public MissingDomainException() { }
        public MissingDomainException(string message) : base(message) { }
        public MissingDomainException(string message, Exception inner) : base(message, inner) { }
        protected MissingDomainException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }
}
