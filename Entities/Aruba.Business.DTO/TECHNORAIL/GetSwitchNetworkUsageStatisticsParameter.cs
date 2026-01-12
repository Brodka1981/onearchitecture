using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.DTO.TECHNORAIL
{
    public class GetSwitchNetworkUsageStatisticsParameter
    {
        public string ServerName { get; set; }

        public DcServiceType ServiceType { get; set; }

        public DateTime From { get; set; }

        public DateTime To { get; set; }

        public NetworkUsageDensity Density { get; set; }

        public NetworkUsageDataType DataType { get; set; }
    }
}
