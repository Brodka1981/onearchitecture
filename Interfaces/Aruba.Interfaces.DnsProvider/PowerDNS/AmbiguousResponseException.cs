using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider.PowerDNS
{
    [Serializable]
    public class AmbiguousResponseException : Exception
    {
        public AmbiguousResponseException() { }
        public AmbiguousResponseException(string message) : base(message) { }
        public AmbiguousResponseException(string message, Exception inner) : base(message, inner) { }
        protected AmbiguousResponseException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }
}
