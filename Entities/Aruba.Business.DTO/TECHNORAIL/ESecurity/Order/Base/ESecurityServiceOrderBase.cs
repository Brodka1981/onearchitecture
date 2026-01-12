using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.DTO
{
    public class ESecurityServiceOrderBase
    {
        public string RootProductCode { get; set; }        
        public List<ESecurityOrderItem> OrderItems { get; set; }
        public int? ServiceId { get; set; }
        public PricingType? PricingType { get; set; }

        public string ConventionCode { get; set; }
    }
}
