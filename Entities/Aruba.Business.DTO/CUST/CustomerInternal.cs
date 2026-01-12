using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CustomerInternal
    {
        public string CustomerCode { get; set; }
        public string CustomerCodeCI { get { return CustomerCode.ToUpperInvariantSmart(); } }
        //public int CustomerID { get; set; }
        //public int CustomerTypeID { get; set; }
        public CustomerContactData ContactData { get; set; }
        public CustomerContactData LegaleRepresentative { get; set; }
        public CustomerSecretAnswer SecretAnswer { get; set; }

        // Added data
        //public int? BrandID { get; set; }
        public string BrandCode { get; set; }
        public string BrandCodeCI { get { return BrandCode.ToUpperInvariantSmart(); } }
        public string CompanyCode { get; set; }
        public string CompanyCodeCI { get { return CompanyCode.ToUpperInvariantSmart(); } }
        public int? PaymentTypeId { get; set; }
        public bool AutomaticRenew { get; set; }
        public bool FullFillmentAutomaticRenew { get; set; }
        public int? ProvenienceType { get; set; }
        
        public GdprParameters GdprParameters { get; set; }
        public string GdprServiceCode { get; set; }

        public CustomerNewMailboxData NewMailbox { get; set; }
        public bool CreateNewMailbox { get; set; }

        public string CommLanguage { get; set; }
        public bool? IsFreeVat { get; set; }
        public bool? IsVatNumberNotAvailable { get; set; }
        public Nullable<bool> SkipNotification { get; set; }
        public Nullable<bool> UseImportTemplateForNotification { get; set; }
        public string RequestAppName { get; set; }
        public string RequestDevice { get; set; }
        public bool IsInternalProcedure { get; set; }
        public bool UpdateNotEditableFields { get; set; }
    }
}