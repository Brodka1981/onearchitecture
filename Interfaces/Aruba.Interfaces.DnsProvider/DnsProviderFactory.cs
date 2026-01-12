using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider
{
    /// <summary>
    /// Dns Provider class factory
    /// </summary>
    public static class DnsProviderFactory
    {
        /// <summary>
        /// Returns a new instance of Dns Provider class
        /// </summary>
        /// <returns>Dns Provider</returns>
        public static IDnsProvider CreateDnsProvider(string ipAddress = null, string userId = null)
        {
            //Create dns provider logic
            return new PowerDNS.PowerDNSProvider(ipAddress, userId);
        }
    }
}
