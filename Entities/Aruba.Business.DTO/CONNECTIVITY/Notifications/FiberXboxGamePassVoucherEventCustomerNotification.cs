using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberXboxGamePassVoucherEventCustomerNotification
    {
        public int VoucherId { get; set; }
        public int OrderId { get; set; }
        public int ServiceId { get; set; }
        public FiberXboxGamePassVoucherStatus VoucherStatus { get; set; }
    }
}