using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesDns
    {
        public static MessageCode ERR_DNS_GETAUTHORITATIVEDNS_FAILED = new MessageCode("ERR_DNS_GETAUTHORITATIVEDNS_FAILED", "Error encountered while getting authoritative DNS.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DNS_GETAUTHORITATIVEDNS_FAILED_BRAND_AND_COMPANY_NOT_MATCH = new MessageCode("ERR_DNS_GETAUTHORITATIVEDNS_FAILED_BRAND_AND_COMPANY_NOT_MATCH", "Error encountered while getting authoritative DNS, brand and company doesn't match.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DNS_GETAUTHORITATIVEDNS_FAILED_BRANDID_IS_MANDATORY_FOR_CUSTOMER = new MessageCode("ERR_DNS_GETAUTHORITATIVEDNS_FAILED_BRANDID_IS_MANDATORY_FOR_CUSTOMER", "Error encountered while getting authoritative DNS, brandId is mandatory for customer.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DNSLOOKUP_GET_FAILED = new MessageCode("ERR_DNSLOOKUP_GET_FAILED", "Error encountered while getting a DNS Lookup.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DNSLOOKUP_GET_FAILED_DOMAIN_NOT_FOUND = new MessageCode("ERR_DNSLOOKUP_GET_FAILED_DOMAIN_NOT_FOUND", "Error encountered while getting a DNS Lookup, Domain (top and second level) not exist.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DNSLOOKUP_GET_FAILED_SUBDOMAIN_NOT_GOOD = new MessageCode("ERR_DNSLOOKUP_GET_FAILED_SUBDOMAIN_NOT_GOOD", "Error encountered while getting a DNS Lookup. Subdomain not well-formed, use only chars A-Z or -, max 50. ", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DNSPROVIDERAPI_REQUESTFAILURE = new MessageCode("ERR_DNSPROVIDERAPI_REQUESTFAILURE", "Unable to send request to DnsProvider endpoint '{0}'. See Details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DNSPROVIDERAPI_RESPONSEERROR = new MessageCode("ERR_DNSPROVIDERAPI_RESPONSEERROR", "DnsProvider endpoint '{0}' returned status code {2} with error: {4}; Request: {1}; Response: {3}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DNSPROVIDERAPI_POOLING_OPERATION_ERROR = new MessageCode("ERR_DNSPROVIDERAPI_POOLING_OPERATION_ERROR", "Pooling operation to DnsProvider endpoint '{0}' return false. Attempts number: {1}; Status: {2}; Response: {3}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DNSPROVIDERAPI_KEYCLOAKREQUESTFAILURE = new MessageCode("ERR_DNSPROVIDERAPI_KEYCLOAKREQUESTFAILURE", "Unable to get token from KeyCloak. See Details.", MessageCode.enMessageType.Error);
    }
}
