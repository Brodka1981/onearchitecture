using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.NETUSG;
using Aruba.Interfaces.Common;
using Aruba.ServiceReferences;
using System;
using System.Linq;

namespace Aruba.Interfaces.ReadModel
{
    public class NETUSG_ReadModelInterface : ModelInterfaceBase
    {
        public NETUSG_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        private ServiceReferences.DedicatedServerService.DcServiceType Map(DcServiceType serviceType)
        {
            switch (serviceType)
            {
                case DcServiceType.DedicatedServer:
                    return ServiceReferences.DedicatedServerService.DcServiceType.DedicatedServer;

                case DcServiceType.Housing:
                    return ServiceReferences.DedicatedServerService.DcServiceType.Housing;

                default:
                    throw new ArgumentException();
            }
        }

        private ServiceReferences.DedicatedServerService.NetworkUsageDataType Map(NetworkUsageDataType networkUsageDataType)
        {
            switch (networkUsageDataType)
            {
                case NetworkUsageDataType.Band:
                    return ServiceReferences.DedicatedServerService.NetworkUsageDataType.Band;

                case NetworkUsageDataType.Package:
                    return ServiceReferences.DedicatedServerService.NetworkUsageDataType.Package;

                default:
                    throw new ArgumentException();
            }
        }

        private ServiceReferences.DedicatedServerService.NetworkUsageDensity Map(NetworkUsageDensity networkUsageDensity)
        {
            switch (networkUsageDensity)
            {
                case NetworkUsageDensity.High:
                    return ServiceReferences.DedicatedServerService.NetworkUsageDensity.High;

                case NetworkUsageDensity.Low:
                    return ServiceReferences.DedicatedServerService.NetworkUsageDensity.Low;

                default:
                    throw new ArgumentException();
            }
        }

        private NetworkUsageStatistics Map(ServiceReferences.DedicatedServerService.NetworkUsageStatistics networkUsageStatistics)
        {
            if (networkUsageStatistics == null)
                return null;

            NetworkUsageStatistics usageStatistics = new NetworkUsageStatistics();
            usageStatistics.Density = networkUsageStatistics.Density;
            usageStatistics.ItemCount = networkUsageStatistics.ItemCount;
            usageStatistics.Inbound = networkUsageStatistics.Inbound == null ? null : networkUsageStatistics.Inbound
                .Select(i => new Measurement
                {
                    Time = i.Time,
                    TotalUsage = i.TotalUsage,
                    Usage = i.Usage
                }).ToList();
            usageStatistics.Outbound = networkUsageStatistics.Outbound == null ? null : networkUsageStatistics.Outbound
                .Select(i => new Measurement
                {
                    Time = i.Time,
                    TotalUsage = i.TotalUsage,
                    Usage = i.Usage
                }).ToList();
            return usageStatistics;
        }

        public NetworkUsageStatistics GetNetworkUsageStatistics(GetSwitchNetworkUsageStatisticsParameter parameter)
        {
            var serviceManager = new ServiceManager();
            var dedicatedServerService = serviceManager.GetServerDedicatiService();
            var networkStatisticsResult = dedicatedServerService.GetNetworkUsageStatistics(parameter.ServerName, Map(parameter.ServiceType), parameter.From, parameter.To, Map(parameter.Density), Map(parameter.DataType));
            if (!networkStatisticsResult.Success)
            {
                // no data available for selected period
                if (networkStatisticsResult.ResultCode == 2 || networkStatisticsResult.ResultCode == 3)
                {
                    return null;
                }

                throw new InvalidOperationException(String.Format(
                    "Error while trying to retrieve statistic data from ServerDedicai.asmx: {0} - {1}",
                    networkStatisticsResult.ResultCode,
                    networkStatisticsResult.ResultMessage));
            }

            return Map(networkStatisticsResult.Value);
        }
    }
}