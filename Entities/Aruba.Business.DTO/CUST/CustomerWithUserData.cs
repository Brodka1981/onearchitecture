using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CustomerWithUserData :CustomerInternal
    {
        public string SsoToken { get; set; }
        public string CerberoToken { get; set; }
        public string ResetToken { get; set; }
        public string UserName { get; set; }
        public int UserId { get; set; }

        public CustomerWithUserData(CustomerInternal customer)
        {
            this.AutomaticRenew = customer.AutomaticRenew;
            this.BrandCode = customer.BrandCode;
            this.CompanyCode = customer.CompanyCode;
            this.ContactData = customer.ContactData;
            this.CustomerCode = customer.CustomerCode;
            //this.CustomerTypeID = customer.CustomerTypeID;
            this.FullFillmentAutomaticRenew = customer.FullFillmentAutomaticRenew;
            this.LegaleRepresentative = customer.LegaleRepresentative;
            this.PaymentTypeId = customer.PaymentTypeId;
        }
    }
}
