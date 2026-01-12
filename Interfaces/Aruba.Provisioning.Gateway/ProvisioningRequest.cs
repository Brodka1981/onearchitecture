using System;

namespace Aruba.Provisioning.Gateway
{
    public class ProvisioningRequest<TData>
    {
        public string ServiceName { get; set; }
        public string ExternalID { get; set; }
        public TData Data { get; set; }
    }
}