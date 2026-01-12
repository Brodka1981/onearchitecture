using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Voucher.Domain
{
    public abstract class VoucherException : ApplicationException
    {
        public VoucherException(string message = null)
            : base(message)
        {
        }
    }

    public class VoucherNotFoundException : VoucherException
    {
        public VoucherNotFoundException(string message = null)
            : base(message)
        {
        }
    }



    public class VoucherNotUsedException : VoucherException
    {
        public VoucherNotUsedException(string message = null)
            : base(message)
        {
        }
    }

    public class VoucherNotAllowedException : VoucherException
    {
        public VoucherNotAllowedException(string message = null)
            : base(message)
        {
        }
    }

    public class VoucherMaxNumberOfUsesReachedException : VoucherException
    {
        public VoucherMaxNumberOfUsesReachedException(string message = null)
            : base(message)
        {

        }
    }

    public class VoucherMaxDiscountExceededException : VoucherException
    {
        public VoucherMaxDiscountExceededException(string message = null)
            : base(message)
        {

        }
    }

    public class VoucherMinDiscountedReachedException : VoucherException
    {
        public VoucherMinDiscountedReachedException(string message = null)
            : base(message)
        {

        }
    }

    public class VoucherDiscountLimitThresholdException : VoucherException
    {
        public readonly decimal Discount;
        public readonly decimal MaxDiscount;

        public VoucherDiscountLimitThresholdException(decimal discount, decimal maxDiscount, string message = null)
            : base(message)
        {
            this.Discount = discount;
            this.MaxDiscount = maxDiscount;
        }
    }

    public class VoucherMaxDiscountExceededLimitThresholdException : VoucherDiscountLimitThresholdException
    {
        public VoucherMaxDiscountExceededLimitThresholdException(decimal discount, decimal maxDiscount, string message = null)
            : base(discount, maxDiscount, message)
        {
        }
    }

    public class VoucherMinDiscountedReachedLimitThresholdException : VoucherDiscountLimitThresholdException
    {
        public readonly decimal MinDiscounted;

        public VoucherMinDiscountedReachedLimitThresholdException(decimal discount, decimal maxDiscount, decimal minDiscounted, string message = null)
            : base(discount, maxDiscount, message)
        {
            this.MinDiscounted = minDiscounted;
        }
    }
}
