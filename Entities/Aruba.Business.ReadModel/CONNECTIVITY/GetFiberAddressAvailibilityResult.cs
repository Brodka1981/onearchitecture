using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel.CONNECTIVITY
{
    public class GetFiberAddressAvailibilityResult
    {
        // restore from trunk later

        public int CityIstatCode { get; set; }
        public string CityName { get; set; }
        public string AddressPlaceName { get; set; }
        public string AddressName { get; set; }
        public string AddressNumber { get; set; }
        public string AddressCompleteName { get; set; }
        public string BuildingId { get; set; }
        public int? BuildingStateId { get; set; }
        public int? NumDaysSLA { get; set; }
        public int AreaId { get; set; }
        public string AreaCode { get; set; }
        public string POP { get; set; }

        public FiberServiceProvider Provider { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }

        public bool IsAvailable { get; set; }
    }
}