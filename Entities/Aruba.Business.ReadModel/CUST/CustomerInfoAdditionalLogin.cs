using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerInfoAdditionalLogin : CustomerInfo
    {
        public string AdditionalLogin { get; set; }
        public int? OrderId { get; set; }
        public int LanguageId { get; set; }

        public CustomerInfoAdditionalLogin(CustomerInfo customerInfo)
        {
            this.Addresses = customerInfo.Addresses;
            this.BrandCode = customerInfo.BrandCode;
            this.BrandName = customerInfo.BrandName;
            this.CompanyCode = customerInfo.CompanyCode;
            this.ContactData = customerInfo.ContactData;
            this.CustomerCode = customerInfo.CustomerCode;
            this.HasDefaultPriceList = customerInfo.HasDefaultPriceList;
            this.LegaleRepresentative = customerInfo.LegaleRepresentative;            
            this.PriceListCode = customerInfo.PriceListCode;
            this.PriceListName = customerInfo.PriceListName;
            this.SsoToken = customerInfo.SsoToken;
            this.Usernames = customerInfo.Usernames;
        }
    }
}
