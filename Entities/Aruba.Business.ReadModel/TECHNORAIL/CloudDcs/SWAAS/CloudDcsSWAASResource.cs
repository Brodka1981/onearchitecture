using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.SDN;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSWAASResourceDetails
    {
        public SwaasResourceDetail Resource { get; set; }
        public CloudDcsSWAASVirtualNetwork VirtualNetwork { get; set; }
    }


    public class SwaasResourceDetail
    {
        public CloudDcsServiceIdentifier ConnectedService { get; set; }
        public string ConnectedServiceName { get; set; }

        public string CreationUserId { get; set; }
        public string ResourceId { get; set; }
        public string ResourceName { get; set; }
        public string ResourcePod { get; set; }
        public int VlanId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public SDNResourceStatus Status { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime DeletedOn { get; set; }
    }
}
