using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class UpdateFiberParentalControlSettingRequest
    {
        public int ServiceId { get; set; }
        public List<int> FilterIds { get; set; }
        public string Operator { get; set; }
        public bool ForceUpdate { get; set; }
        public bool ApplyImmediately { get; set; }
    }
}