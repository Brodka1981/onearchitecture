using System;

namespace Aruba.Business.ReadModel.Voucher
{
    public class UsedVoucherDiscount
    {
        public VoucherOrder Order { get; set; }

        public int VoucherID { get; set; }
        public int VoucherVersion { get; set; }

        public Guid? UseID { get; set; }

    }
}
