using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider.Entities
{
    /// <summary>
    /// Represents a Reverse Dns Record (PTR)
    /// </summary>
    public class ReverseDnsRecord
    {
        /// <summary>
        /// IP Address
        /// </summary>
        public string IPAddress { get; private set; }

        /// <summary>
        /// Host names
        /// </summary>
        public string[] HostNames { get; private set; }

        /// <summary>
        /// If is a default Reverse Dns Record
        /// </summary>
        public bool IsDefault { get; internal set; }

        public ReverseDnsRecord(string ipAddress, string[] hostNames)
        {
            IPAddress = ipAddress;
            HostNames = hostNames;
            IsDefault = false;
        }
    }
}
