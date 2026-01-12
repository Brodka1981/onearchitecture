using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class OrderElement
    {
        public int ElementNumber { get; set; }
        public int? ParentElementNumber { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public int Periods { get; set; }
        public PeriodType PeriodType { get; set; }
        public int? ContractID { get; set; }
        public int? ContractElementID { get; set; }
        public string Description { get; set; }
        public List<OrderElementProvisioningParInfo> ProvisioningParamaters { get; set; }
        public string ProductVariantCode { get; set; }
        public List<OrderElementPrice> Prices { get; set; }
        
        public decimal TotalPriceBeforeVat
        {
            get
            {
                return Prices.Sum(p => p.PriceBeforeVat);
            }
        }

        public decimal TotalPriceWithVat
        {
            get
            {
                return Prices.Sum(p => p.PriceWithVat);
            }
        }        

    }
}
