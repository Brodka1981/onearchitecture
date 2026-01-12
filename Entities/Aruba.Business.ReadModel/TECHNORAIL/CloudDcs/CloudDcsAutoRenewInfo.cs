using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsAutoRenewInfo
    {
        public int DeviceId { get; set; }
        public DeviceType DeviceType { get; set; }

        public int RenewMonths { get; set; }
    }
}
