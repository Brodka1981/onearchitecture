using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using Aruba.Voucher.Domain;

namespace Aruba.Voucher.Domain
{
    public partial class VoucherService
    {
        public Discount CalculateDiscount(Order order)
        {
            var voucher = this.voucherRepository.GetVoucherByOrder(order);
            if (voucher == null)
            {
                throw new VoucherNotFoundException();
            }

            return voucher.ApplyDiscount(order);
        }             

        public Discount ApplyDiscount(Order order)
        {
            var voucher = this.voucherRepository.GetVoucherByOrder(order);
            if (voucher == null)
            {
                 throw new VoucherNotFoundException();
            }

            var discount = voucher.ApplyDiscount(order);

            if (useVoucher)
            {
                if (voucher.VoucherUses.Length == 0)
                {
                    throw new VoucherNotUsedException();
                }

                this.voucherRepository.AddVoucherUses(voucher);
            }

            return discount;
        }             
    }
}
