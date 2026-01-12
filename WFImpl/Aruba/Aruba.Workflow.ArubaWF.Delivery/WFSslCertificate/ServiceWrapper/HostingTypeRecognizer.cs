using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class HostingTypeRecognizer
    {
        private readonly string classeWindows;
        private readonly string classeLinux;
        private readonly string classeLinuxNew;
        private readonly TECHNO_SERV_ReadModelInterface _readModelInterface;
        public Exception LastError { get; set; }

        public HostingTypeRecognizer()
        {
            try
            {
                classeWindows = ConfigurationManager.AppSettings["ClasseWindows"];
                classeLinux = ConfigurationManager.AppSettings["ClasseLinux"];
                classeLinuxNew = ConfigurationManager.AppSettings["ClasseLinuxNew"];
                _readModelInterface = new TECHNO_SERV_ReadModelInterface(null);

                if (string.IsNullOrEmpty(classeWindows) || string.IsNullOrEmpty(classeLinux) || string.IsNullOrEmpty(classeLinuxNew))
                    throw (new Exception("One of the config values is empty or null"));
            }
            catch(Exception ex) 
            {
                LastError = ex;
                throw (new Exception("HostingTypeRecognizer ---> Constructor Failed Please check config values " +
                    $"ClasseWindows;ClasseLinux;ClasseLinuxNew ERROR: {ex.Message}", ex));
            }
        }

        private bool CheckLinuxHostingTypeByIp(string domainName, string hostedName = null)
        {
            if(isLinuxInOrangeWhale(domainName))
                return true;
            var ipAddress = this.GetHostIpAddress(domainName, hostedName, SslCertificateInstallServiceHostingType.LinuxNew);
            if (classeLinuxNew.Split(';').Any(linIp => IsInIpClass(ipAddress, linIp)) || classeLinux.Split(';').Any(linIp => IsInIpClass(ipAddress, linIp)))
                return true;
            return false;
        }

        private bool CheckWindowsHostingTypeByIp(string domainName, string hostedName = null)
        {
            var ipAddress = this.GetHostIpAddress(domainName, hostedName, SslCertificateInstallServiceHostingType.Windows);
            if (classeWindows.Split(';').Any(winIp => IsInIpClass(ipAddress, winIp)))
                return true;
            return false;
        }

        // Validate hosting Type
        public SslCertificateInstallServiceHostingType GetSslCertificateInstallServiceHostingType(
            string domainName, string hostedName, SslCertificateInstallServiceHostingType hostingType)
        {
            switch (hostingType)
            {
                case SslCertificateInstallServiceHostingType.Windows:
                    if (CheckWindowsHostingTypeByIp(domainName, hostedName))
                        return SslCertificateInstallServiceHostingType.Windows;
                    throw (new Exception($"Incorrect HostingType Windows for domain:{domainName} hosted:{hostedName}"));
                case SslCertificateInstallServiceHostingType.Linux:
                case SslCertificateInstallServiceHostingType.LinuxNew:
                    if (new HostingLinuxNew_Provisioning_ServiceWrapper().Exists(domainName) 
                        || new HostingLinuxNew_Provisioning_ServiceWrapper().Exists(hostedName)
                        || CheckLinuxHostingTypeByIp(domainName, hostedName))
                        return SslCertificateInstallServiceHostingType.LinuxNew;
                    throw (new Exception($"Incorrect HostingType LinuxNew for domain:{domainName} hosted:{hostedName}"));
                case SslCertificateInstallServiceHostingType.ArubaDrive:
                    if (new ArubaDrive_Provisioning_ServiceWrapper().Exists(domainName).Result || new ArubaDrive_Provisioning_ServiceWrapper().Exists(hostedName).Result)
                        return SslCertificateInstallServiceHostingType.ArubaDrive;
                    throw (new Exception($"Incorrect HostingType ArubaDrive for domain:{domainName} hosted:{hostedName}"));
                case SslCertificateInstallServiceHostingType.Redirect: 
                    if (new Redirect_ServiceWrapper().Exist(domainName, true) || new Redirect_ServiceWrapper().Exist(hostedName, true))
                        return hostingType;
                    throw (new Exception($"Incorrect HostingType Redirect for domain:{domainName} hosted:{hostedName} "));
                case SslCertificateInstallServiceHostingType.HostingCDN:
                    if (new HostingCDN_ServiceWrapper().Exists(domainName) || new HostingCDN_ServiceWrapper().Exists(hostedName))
                        return SslCertificateInstallServiceHostingType.HostingCDN;
                    throw (new Exception($"Incorrect HostingType HostingCDN for domain:{domainName} hosted:{hostedName} "));
                // Just return the same type as no validation needed
                case SslCertificateInstallServiceHostingType.BaseKit:
                case SslCertificateInstallServiceHostingType.Epages: 
                case SslCertificateInstallServiceHostingType.Swite:
                case SslCertificateInstallServiceHostingType.Flazio:  
                default: return hostingType;
            }
        }

        public string GetHostIpAddress(string domainName, string hostedName, SslCertificateInstallServiceHostingType hostingType)
        {
            var trimmedHostedName = TrimHostedDomain(hostedName);
            var isThirdLevel = _readModelInterface.IsThirdLevelDomain(trimmedHostedName) || _readModelInterface.IsThirdLevelDomain(hostedName);

            using (var dnsResolve = new ServiceManager().GetDomainDnsResolveService())
            {
                var domainHostedDns = dnsResolve.GetDomainHostedDNS(isThirdLevel ? trimmedHostedName : domainName);
                if(domainHostedDns.Length == 0) // If nothing try to get with not trimmed domain name
                    domainHostedDns = dnsResolve.GetDomainHostedDNS(isThirdLevel ? domainName : trimmedHostedName);
                // Remove Nuke Key as invalid
                domainHostedDns = domainHostedDns.Where(a => !((string)a.Key).ToLower().Trim().Contains("nuke")).ToArray();
                // if no records found
                // using only for windows case
                if (domainHostedDns.Length == 0)
                    throw (new Exception($"HostingTypeRecognizer ---> GetHostIpAddress() DNS Service returns nothing result for " +
                        $"DomainName:{domainName} HostedName:{hostedName} Trimmed:{trimmedHostedName} IsThirdLevel:{isThirdLevel}"));
              
                ServiceReferences.webservice2.aruba.it.DomainDNSResolve.DictionaryEntry record;
                if (isThirdLevel)
                {
                    record = (hostedName != trimmedHostedName) ?
                        domainHostedDns.FirstOrDefault(p => $"{((string)p.Key == "" ? "www" : p.Key)}.{trimmedHostedName}".Equals(hostedName, StringComparison.InvariantCultureIgnoreCase)) :
                        domainHostedDns.FirstOrDefault(p => $"{((string)p.Key == "" ? "www" : p.Key)}.{trimmedHostedName}".Equals("www." + hostedName, StringComparison.InvariantCultureIgnoreCase));
                }
                else
                    record = domainHostedDns.FirstOrDefault(p => $"{p.Key}.{domainName}".Equals(hostedName, StringComparison.CurrentCultureIgnoreCase));
                var ipAddress = (record != null) ? record?.Value?.ToStringEx() : default(string);
                // if we got domain name insted of IPAddress
                if (string.IsNullOrEmpty(ipAddress))
                {
                    var keyName = "www"; // default
                    switch (hostingType)
                    {
                        case SslCertificateInstallServiceHostingType.Windows: keyName = "win"; break;
                        case SslCertificateInstallServiceHostingType.Linux: 
                        case SslCertificateInstallServiceHostingType.LinuxNew: keyName = "lnx"; break;
                    }
                    ipAddress = domainHostedDns.FirstOrDefault(a => ((string)a.Key).ToLower().Trim().StartsWith(keyName))?.Value?.ToStringEx() ?? "";
                }
                return ipAddress;
            }
        }

        public string GetHostedDomainIpAddress(string domainName)
        {
            using (var dnsResolve = new ServiceManager().GetDomainDnsResolveService())
                return dnsResolve.GetHostedDomainIpAddress(domainName);
        }

        public bool IsArubaHostedDomain(string domainName)
        {
            using (var dnsResolve = new ServiceManager().GetDomainDnsResolveService())
            {
                return dnsResolve.IsArubaHostedDomain(TrimHostedDomain(domainName)) || dnsResolve.IsArubaHostedDomain(domainName);
            }
        }

        private string TrimHostedDomain(string domain)
        {
            domain = domain.ToLower();
            return (domain.StartsWith("www.") || domain.StartsWith("lnx.") || domain.StartsWith("win.") 
                || domain.StartsWith("staging.") && !_readModelInterface.IsThirdLevelDomain(domain)) ?
                 domain.Substring(domain.IndexOf(".") + 1) : (string)domain.Clone();
        }

        private bool IsInIpClass(string ipAddress, string subnet)
        {
            var split = subnet.Split('/');
            var subnetTemp = split[0];
            var subnetMask = 32;
            var flag = split.Length > 1;
            checked
            {
                if (flag)
                {
                    var subnetMaskStr = split[1];
                    subnetMask = int.Parse(subnetMaskStr);
                }
                else
                {
                    var ottali = subnet.Split('.');
                    var i = 3;
                    do
                    {
                        var ottale = ottali[i];
                        var ottetto = int.Parse(ottale);
                        if (ottetto != 0)
                            break;
                        subnetMask -= 8;
                        i += -1;
                    }
                    while (i >= 0);
                }
                return this.IsInIpClass(ipAddress, subnetTemp, subnetMask);
            }
        }

        private bool IsInIpClass(string ipAddress, string subnet, int subnetMask)
        {
            var maskLong = 0xFFFFFFFF;
            checked
            {
                maskLong >>= (int)Math.Round(unchecked(32.0 - subnetMask));
                maskLong <<= (int)Math.Round(unchecked(32.0 - subnetMask));
                uint ipAdr = this.AddressConverter(ipAddress);
                uint subnetAdr = this.AddressConverter(subnet);
                uint maskLongSwapped = this.Swap(maskLong);
                uint result = ipAdr & maskLongSwapped;
                return subnetAdr == result;
            }
        }

        private uint AddressConverter(string address)
        {
            return this.AddressConverter(System.Net.IPAddress.Parse(address));
        }

        private uint AddressConverter(IPAddress address)
        {
            return BitConverter.ToUInt32(address.GetAddressBytes(), 0);
        }

        private uint Swap(uint value)
        {
            return checked((uint)(unchecked((0xFF & (ulong)(value >> 24)) | (0xFF00 & (ulong)(value >> 8)) | (0xFF0000 & (ulong)((ulong)value << 8)) | (ulong)(0xFF000000 & value << 24))));
        }

        private bool isLinuxInOrangeWhale(string domainName, bool isTL = false)
        {
            var response = new ServiceManager().GetAdminService().IsLinuxOW(domainName, isTL);
            return (response.Success && response.Value);
        }
    }    
}