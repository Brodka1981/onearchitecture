using System;

namespace Aruba.Business.DTO
{
    public class OrderPaymentRemind
    {

        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public int DayPeriod { get; set; }
    }
}