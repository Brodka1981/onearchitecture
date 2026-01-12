using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider
{
    /// <summary>
    /// Interface to expose for Dns Providers
    /// </summary>
    public interface IDnsProvider
    {

        string GetDomainID(string domain);

        /// <summary>
        /// Returns current Reverse Dns Record for specified IP Address by querying Dns Server
        /// </summary>
        /// <param name="ipAddress">IP Address</param>
        /// <returns>Reverse Dns Record</returns>
        Entities.ReverseDnsRecord GetReverseDns(string ipAddress, string[] hostFormats);

        /// <summary>
        /// Checks specified Reverse Dns Record Status on Dns Server
        /// </summary>
        /// <param name="record">Reverse Dns Record</param>
        /// <returns>Status of specified Record</returns>
        Enums.RecordStatuses CheckReverseDns(Entities.ReverseDnsRecord record);

        /// <summary>
        /// Returns default Reverse Dns Host Names for specified IP Address
        /// </summary>
        /// <param name="ipAddress">IP Address</param>
        /// <returns>Default Reverse Dns Host Names</returns>
        //string[] GetDefaultReverseDns(string ipAddress);

        string[] GetDefaultReverseDns(string ipAddress, string[] hostFormats);

        string GetDomainNameByIPAddress(string ipAddress);

        string GetZoneByIPAddress(string ipAddress);

        /// <summary>
        /// Sets a Reverse Dns Record (PTR)
        /// </summary>
        /// <param name="record">Reverse Dns Record</param>
        void SetReverseDns(Entities.ReverseDnsRecord record);

        /// <summary>
        /// Resets Reverse Dns record for specified IP Address to its defaults
        /// </summary>
        /// <param name="ipAddress">IP Address</param>
        void ResetReverseDns(string ipAddress, string[] hostFormats);
    }
}
