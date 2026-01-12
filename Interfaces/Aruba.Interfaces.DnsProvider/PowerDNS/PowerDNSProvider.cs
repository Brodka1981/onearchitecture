using Aruba.Interfaces.DnsProvider.Extensions;
using DNS.Client;
using DNS.Protocol;
using DNS.Protocol.ResourceRecords;
using System;
using System.Configuration;
using System.Linq;
using System.Net;

namespace Aruba.Interfaces.DnsProvider.PowerDNS
{
    /// <summary>
    /// Dns Provider class for PowerDNS systems
    /// </summary>
    public class PowerDNSProvider : IDnsProvider
    {
        #region Configurations

        private const string DNS_SERVER_ADDRESSES_KEY = "PowerDNSProvider.DnsServerAddresses";
        private const string DNS_IPV4_DOMAIN_NAME_FORMAT_KEY = "PowerDNSProvider.IPv4DomainNameFormat";
        private const string DNS_IPV4_RRSET_NAME_FORMAT_KEY = "PowerDNSProvider.IPv4RRSetNameFormat";

        private static IPAddress[] _dnsServerAddresses;

        /// <summary>
        /// Returns Dns Server Addresses from App Setting "PowerDNSProvider.DnsServerAddresses"
        /// </summary>
        public static IPAddress[] DnsServerAddresses
        {
            get
            {
                if (_dnsServerAddresses == null && !string.IsNullOrEmpty(ConfigurationManager.AppSettings[DNS_SERVER_ADDRESSES_KEY]))
                {
                    var servers = ConfigurationManager.AppSettings[DNS_SERVER_ADDRESSES_KEY].Split(';');

                    _dnsServerAddresses = servers.SelectMany(dns =>
                    {
                        IPAddress ip;
                        if (IPAddress.TryParse(dns, out ip))
                            return new IPAddress[] { ip };

                        try
                        {
                            var hostEntry = System.Net.Dns.GetHostEntry(dns);
                            return hostEntry.AddressList;
                        }
                        catch (Exception ex)
                        {
                            throw new DnsServerConnectionException(string.Format("Cannot resolve '{0}' address. Please contact system administrator.", dns), ex);
                        }
                    }).ToArray();
                }

                if (_dnsServerAddresses == null)
                    throw new ConfigurationErrorsException("Missing DnsServerAddresses Key in appSettings");

                return _dnsServerAddresses;
            }
        }

        private static string _ipv4DomainNameFormat;

        /// <summary>
        /// Returns Domain Name Format for IPv4 IP Addresses from App Setting "PowerDNSProvider.DomainNameFormat"
        /// </summary>
        public static string IPv4DomainNameFormat
        {
            get
            {
                if (_ipv4DomainNameFormat == null)
                    _ipv4DomainNameFormat = ConfigurationManager.AppSettings[DNS_IPV4_DOMAIN_NAME_FORMAT_KEY];

                if (_ipv4DomainNameFormat == null)
                    throw new ConfigurationErrorsException("Missing IPv4DomainNameFormat Key in appSettings");

                return _ipv4DomainNameFormat;
            }
        }

        private static string _ipv4RRSetNameFormat;

        /// <summary>
        /// Returns Domain Name Format for IPv4 IP Addresses from App Setting "PowerDNSProvider.DomainNameFormat"
        /// </summary>
        public static string IPv4RRSetNameFormat
        {
            get
            {
                if (_ipv4RRSetNameFormat == null)
                    _ipv4RRSetNameFormat = ConfigurationManager.AppSettings[DNS_IPV4_RRSET_NAME_FORMAT_KEY];

                if (_ipv4RRSetNameFormat == null)
                    throw new ConfigurationErrorsException("Missing IPv4RRSetNameFormat Key in appSettings");

                return _ipv4RRSetNameFormat;
            }
        }

        #endregion Configurations

        #region IDnsProvider

        public string GetDomainID(string domain)
        {
            throw new NotImplementedException();
        }

        public Entities.ReverseDnsRecord GetReverseDns(string ipAddress, string[] hostFormats)
        {
            string[] hosts = null;
            var isOnline = false;

            foreach (var server in DnsServerAddresses)
            {
                try
                {
                    hosts = GetReverseDnsFromServer(server, ipAddress);
                    isOnline = true;
                    break;
                }
                catch (DnsServerConnectionException)
                { }
            }

            if (!isOnline)
                throw new DnsServerConnectionException("Dns Server is offline. Please contact system administrator.");

            var defaults = GetDefaultReverseDns(ipAddress, hostFormats);

            var isDefault = hosts.EqualsTo(defaults);

            return new Entities.ReverseDnsRecord(ipAddress, hosts) { IsDefault = isDefault };
        }

        public Enums.RecordStatuses CheckReverseDns(Entities.ReverseDnsRecord record)
        {
            //Founded in all dns
            if (CheckAllServers(record))
                return Enums.RecordStatuses.Ready;

            var domain = GetDomainNameByIPAddress(record.IPAddress, IPv4DomainNameFormat);
            var rrSetName = GetDomainNameByIPAddress(record.IPAddress, IPv4RRSetNameFormat);
            var currReverse = dnsHelper.GetReversDnsHosts(domain, rrSetName, record.IPAddress);

            if (currReverse == null)
                throw new MissingDomainException(string.Format("Domain not found for IP Address \'{0}\'. Please contact system administrator.", record.IPAddress));

            //if different from db return NotEqual
            if (!record.HostNames.EqualsTo(GetNormalizedHostName(currReverse.HostNames)))
                return Enums.RecordStatuses.NotEqual;

            if (currReverse.HasToBeUpdate)
                return Enums.RecordStatuses.Updating;

            //if mysql domain status is not equal to "M"
            //re-verify on all dns servers (after mysql query)
            if (CheckAllServers(record))
                return Enums.RecordStatuses.Ready;

            //probably propagating on all dns servers
            return Enums.RecordStatuses.Propagating;
        }

        public string[] GetDefaultReverseDns(string ipAddress, string[] hostFormats)
        {
            var ip = GetIpAddress(ipAddress);
            var octets = ip.GetAddressBytes();

            return GetNormalizedHostName(hostFormats)
                .Select(f => string.Format(f, octets[0], octets[1], octets[2], octets[3]))
                .ToArray();
        }

        public string GetDomainNameByIPAddress(string ipAddress)
        {
            var ip = GetIpAddress(ipAddress);
            var octets = ip.GetAddressBytes();
            return GetDomainNameByIPAddress(ipAddress, IPv4DomainNameFormat);
        }

        public void SetReverseDns(Entities.ReverseDnsRecord record)
        {
            if (record == null)
                throw new ArgumentNullException("Missing Reverse Dns Record argument.");

            SetReverseDns(record.IPAddress, record.HostNames);
        }

        public void ResetReverseDns(string ipAddress, string[] hostFormats)
        {
            var defHosts = GetDefaultReverseDns(ipAddress, hostFormats);
            SetReverseDns(ipAddress, defHosts);
        }

        public string GetZoneByIPAddress(string ipAddress)
        {
            var domainName = GetDomainNameByIPAddress(ipAddress, IPv4DomainNameFormat);
            return DnsUtils.ConvertDomainNameToZoneId(domainName);
        }

        #endregion IDnsProvider

        private DnsHelper dnsHelper;

        public PowerDNSProvider(string clientIp, string applicationId)
        {
            dnsHelper = new DnsHelper(clientIp, applicationId);
        }

        /// <summary>
        /// Returns True if all Dns Servers have specified record
        /// </summary>
        /// <param name="record">Reverse DNS to check</param>
        /// <returns></returns>
        private bool CheckAllServers(Entities.ReverseDnsRecord record)
        {
            foreach (var dns in DnsServerAddresses)
            {
                var hosts = GetReverseDnsFromServer(dns, record.IPAddress);
                if (!record.HostNames.EqualsTo(hosts))
                {
                    return false;
                }
            }

            return true;
        }

        private void SetReverseDns(string ipAddress, string[] hostNames)
        {
            var domain = GetDomainNameByIPAddress(ipAddress, IPv4DomainNameFormat);
            var rrSetName = GetDomainNameByIPAddress(ipAddress, IPv4RRSetNameFormat);

            dnsHelper.CheckDomainExistenceForIPAddress(domain);

            //Conventionally PowerDNS must has final dot for hostnames
            var hosts = hostNames.Select(h => h.EndsWith(".") ? h : h + ".").ToArray();

            dnsHelper.SetReverseDns(domain, rrSetName, hosts);
        }

        private string GetDomainNameByIPAddress(string ipAddress, string format)
        {
            var ip = GetIpAddress(ipAddress);
            switch (ip.AddressFamily)
            {
                //IPv4
                case System.Net.Sockets.AddressFamily.InterNetwork:
                    var octets = ip.GetAddressBytes();
                    return string.Format(format, octets[0], octets[1], octets[2], octets[3]);

                default:
                    throw new NotSupportedException("Unsupported IP Addresses Family.");
            }
        }

        private string[] GetReverseDnsFromServer(IPAddress server, string ipAddress)
        {
            try
            {
                var client = new DnsClient(server);
                var domain = Domain.PointerName(GetIpAddress(ipAddress));

                var request = client.Create();
                request.Questions.Add(new Question(domain, RecordType.PTR, RecordClass.IN));

                var result = request.Resolve();
                return result.AnswerRecords
                    .Where(ar => ar is PointerResourceRecord)
                    .Cast<PointerResourceRecord>()
                    .Select(ptr => ptr.PointerDomainName.ToString())
                    .ToArray();
            }
            catch (System.Net.Sockets.SocketException sckex)
            {
                throw new DnsServerConnectionException("Dns Server is offline. Please contact system administrator.", sckex);
            }
            catch (Exception ex)
            {
                throw new GenericDnsServerException(ex.Message);
            }
        }

        private IPAddress GetIpAddress(string ipAddress)
        {
            if (string.IsNullOrEmpty(ipAddress))
                throw new Exception("Invalid IP Address.");

            IPAddress ip;
            if (!IPAddress.TryParse(ipAddress, out ip))
                throw new Exception("Invalid IP Address.");

            if (ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
                throw new NotSupportedException("Unsupported IP Addresses Family.");

            return ip;
        }

        /// <summary>
        /// Returns HostNames without final dot
        /// </summary>
        /// <param name="hosts"></param>
        /// <returns></returns>
        private string[] GetNormalizedHostName(string[] hosts)
        {
            return hosts.Select(h =>
            {
                //Conventionally PowerDNS must has final dot for hostnames
                if (h.EndsWith("."))
                    return h.Substring(0, h.Length - 1);
                return h;
            }).ToArray();
        }
    }
}