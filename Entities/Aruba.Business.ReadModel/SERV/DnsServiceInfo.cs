using System;

namespace Aruba.Business.ReadModel
{
    public class DnsServiceInfo : ServiceInfo
    {
        public string ZoneName { get; set; }
        public string AliasHost { get; set; }
    }
}