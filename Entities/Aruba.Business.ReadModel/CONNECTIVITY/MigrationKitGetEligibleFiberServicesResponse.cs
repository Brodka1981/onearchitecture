using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitGetEligibleFiberServicesResponse
    {
        public int CurrentPage { get; set; }
        public int TotalServices { get; set; }
        public List<MigrationKitEligibleFiberService> Services { get; set; }
    }

    public class MigrationKitEligibleFiberService
    {
        public int ProviderId { get; set; }
        public int ServiceId { get; set; }
        public ConnectivityServiceStatus ServiceStatus { get; set; }
        public int RegionId { get; set; }
        public string ProvinceCode { get; set; }
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int Svlan { get; set; }
        public int Cvlan { get; set; }
        public string DefaultKit { get; set; }
    }
}
