using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace Aruba.Business.DTO.TECHNORAIL.NetworkUsage
{
    public class GetNetworkUsageStatisticsParameter
    {
        public int ServerId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public DcServiceType ServiceType { get; set; }

        public DateTime From { get; set; }

        public DateTime To { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public NetworkUsageDensity Density { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public NetworkUsageDataType DataType { get; set; }
    }
}
