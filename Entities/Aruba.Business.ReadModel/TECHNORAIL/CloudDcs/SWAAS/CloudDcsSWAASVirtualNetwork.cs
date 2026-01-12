using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.SDN;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSWAASVirtualNetwork
    {
        public string OwnerUserId { get; set; }
        public string FriendlyName { get; set; }
        public string Region { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public SDNVirtualNetworkStatus Status { get; set; }
        public string VirtualNetworkId { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
