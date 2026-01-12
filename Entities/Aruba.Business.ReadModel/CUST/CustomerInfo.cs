using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerInfo
    {
        [Obsolete("To replace with the list of the usernames")]
        public string Login { get; set; }
        public List<String> Usernames { get; set; }
        public string SsoToken { get; set; }
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public string BrandName { get; set; }
        public CustomerInfoContactData ContactData { get; set; }
        public CustomerInfoContactData LegaleRepresentative { get; set; }
        public bool HasDefaultPriceList { get; set; }
        public string PriceListCode { get; set; }
        public string PriceListName { get; set; }
        public List<CustomerInfoContactData> Addresses { get; set; }
        public string CustomerCode { get; set; }
        public string CommLanguage { get; set; }
        public bool? IsVatFree { get; set; }
        public bool? IsVatNumberNotAvailable { get; set; }
        public CustomerInfoContactData InvoiceData { get; set; }
        public DateTime? DataValidazioneFiscale { get; set; }
    }
}
