using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class GetAddressNumberAvailabilityResult
    {
        public bool IsAvailable { get; set; }
        public long? EgonAddressNumberId { get; set; }
        public string BuildingId { get; set; }
        public string AreaCode { get; set; }
        public bool IsWhiteArea { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceTechnology Technology { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public FiberServiceConnectionTypeVariant? ConnectionTypeVariant { get; set; }

        // the below fields are used only by intranet coverage search - this functionality should be moved to a separate operation (cart and intranet should use separate coverage check actions)
        public int? BuildingState { get; set; }
        public string BuildingStreet { get; set; }
        public string BuildingHouseNumber { get; set; }
        public string BuildingPop { get; set; }
        public List<int> Svlans { get; set; }
    }
}