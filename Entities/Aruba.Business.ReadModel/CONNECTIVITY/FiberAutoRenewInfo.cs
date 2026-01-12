using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberAutoRenewInfo
    {
        public int DeviceId { get; set; }
        public DeviceType DeviceType { get; set; }
        public bool Enabled { get; set; }
        public bool Blocked { get; set; }
        public int? OrderIdNotPaid { get; set; }
    }
}