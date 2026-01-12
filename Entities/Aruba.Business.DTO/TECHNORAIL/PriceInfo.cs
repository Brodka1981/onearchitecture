using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PriceInfo
    {
        public int Type { get; set; }
        public decimal Value { get; set; }
        public int? PriceForDuration { get; set; }
        public int? PriceForQuantity { get; set; }

        public PaymentTypes PaymentType
        {
            get
            {
                PaymentTypes ret;
                Enum.TryParse(Type.ToString(), out ret);

                return ret;
            }
        }
    }

    public enum PaymentTypes
    {
        Monthly = 0,
        OneTime = 1,
        /// <summary>
        /// Use this to add additional cost to total amount of product price for dedicated server renew.
        /// When customer renew dedicated server with upgrade, he must pay additional cost for upgraded products if old server expiration period hasn't passed.
        /// </summary>
        OneTimeRenewAdditionalCost = 2
    }
}
