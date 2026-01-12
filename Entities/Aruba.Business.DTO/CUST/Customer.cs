using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class Customer
    {
        //public int CustomerTypeID { get; set; } 
        public CustomerContactData ContactData { get; set; }
        public CustomerContactData LegaleRepresentative { get; set; }
        public CustomerSecretAnswer SecretAnswer { get; set; }
        public string BrandCode { get; set; }
        public string CompanyCode { get; set; }
        public int? PaymentTypeId {get; set;}
        public bool AutomaticRenew {get; set;}
        public bool FullFillmentAutomaticRenew {get; set;}

        public int? ProvenienceType { get; set; }
        
        public GdprParameters GdprParameters { get; set; }

        public CustomerNewMailboxData NewMailbox { get; set; }
        public bool CreateNewMailbox { get; set; }

        public string CommLanguage { get; set; }
        public bool? IsVatFree { get; set; }
        public bool? IsVatNumberNotAvailable { get; set; }
        public string RequestDevice { get; set; }
}
}