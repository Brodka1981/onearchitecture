using System;

namespace Aruba.Business.DTO
{
    public class AlertExpiringContract
    {
        public string CompanyCode { get; set;  }
        public string BrandCode { get; set; }
        public int MaxMonthsBeforeExpiration { get; set; }
    }
}