using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Voucher
{
    public interface IVoucherRepository
    {
        void AddVoucher(Domain.Voucher voucher);

        //Domain.Voucher GetVoucherByCode(string voucherCode);

        Domain.Voucher GetVoucherByOrder(Domain.Order order);

        void AddVoucherUses(Domain.Voucher voucher);
    }
}
