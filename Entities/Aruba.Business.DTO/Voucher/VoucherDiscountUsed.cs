using System;

namespace Aruba.Business.DTO.Voucher
{
    public class VoucherDiscountUsed
    {
        public Order Order { get; set; }

        public int VoucherID { get; set; }
        public int VoucherVersion { get; set; }

        public Guid? UseID { get; set; }

    }
}
