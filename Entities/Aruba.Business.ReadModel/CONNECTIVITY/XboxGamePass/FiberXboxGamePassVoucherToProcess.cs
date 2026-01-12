using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberXboxGamePassVoucherToProcess
    {
        public int VoucherId { get; set; }
        public int OrderId { get; set; }
        public FiberXboxGamePassVoucherStatus VoucherStatus { get; set; }
        public string OFResourceId { get; set; }
    }
}