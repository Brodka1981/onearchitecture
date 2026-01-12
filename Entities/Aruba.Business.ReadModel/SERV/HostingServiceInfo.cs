using System;

namespace Aruba.Business.ReadModel
{
    public class HostingServiceInfo : ServiceInfo
    {
        public bool HasPlesk { get; set; }
        public bool HasFtp { get; set; }
    }
}