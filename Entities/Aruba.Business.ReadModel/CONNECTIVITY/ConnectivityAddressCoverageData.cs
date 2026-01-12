using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class ConnectivityAddressCoverageData
    {
        public long? EgonAddressNumberId { get; set; }
        public string BuildingId { get; set; }
        public int? NumDaysSla { get; set; }
        public string AreaCode { get; set; }
        public bool IsWhiteArea { get; set; }
        public string Pop { get; set; }
        public string ProvinceCode { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceTechnology Technology { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public FiberServiceConnectionTypeVariant? ConnectionTypeVariant { get; set; }
        public decimal? EstimatedDownloadMbps { get; set; }
        public decimal? EstimatedUploadMbps { get; set; }

        public AddressData Address { get; set; }

        public class AddressData
        {
            public string CityName { get; set; }
            public string StreetName { get; set; }
            public string HouseNumber { get; set; }
            public string ProvinceCode { get; set; }
        }
    }
}