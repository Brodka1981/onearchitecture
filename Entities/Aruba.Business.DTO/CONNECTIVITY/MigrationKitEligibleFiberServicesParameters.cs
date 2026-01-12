using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.DTO
{
    public class MigrationKitEligibleFiberServicesParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int ProviderId { get; set; }
        public int? ServiceId { get; set; }
        public int? ServiceStatus { get; set; }
        public int? RegionId { get; set; }
        public string ProvinceCode { get; set; }
        public MigrationKitPopFilterTypes PopFilterType { get; set; }
        public string PopFilter { get; set; }
        public string Kit { get; set; }
        public int? Svlan { get; set; }
        public int? Cvlan { get; set; }
    }
}
