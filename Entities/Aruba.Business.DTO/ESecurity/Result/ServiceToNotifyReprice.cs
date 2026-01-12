using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class ServiceToNotifyReprice
    {
        //public int OrderID { get; set; }
        public int ServiceID { get; set; }
        public int CustomerID { get; set; }
        public int Duration { get; set; }
        public int AutomaticRenewServiceID { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalPriceWithTax { get; set; }
        public string DeviceDescription { get; set; }
        public DeviceType Device { get; set; }
        public DateTime ExpireService { get; set; }
        public DateTime NextAttempRenew { get; set; }
        public string SendTo { get; set; }
    }

}
