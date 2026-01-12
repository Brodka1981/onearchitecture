using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServicesNetCoreResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServicesNetCoreInfo> FiberServices { get; set; }
    }

    public class FiberServicesNetCoreInfo
    {
        public int? OrderId { get; set; }
        public string OFServiceId { get; set; }
        public string OFResourceId { get; set; }
        public ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public string Provider { get; set; }
        public FiberServiceConnectionType? ConnectionType { get; set; }
        public string Profile { get; set; }
        public string RadiusProfile { get; set; }
        public string Kit { get; set; }
        public int? Svlan { get; set; }
        public int? Cvlan { get; set; }
        public bool HasRouter { get; set; }
        public bool HasStaticIPV4 { get; set; }
        public bool? IsCgnatEnabled { get; set; }
    }
}