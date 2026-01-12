using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Common.Extensions.DTO;

namespace Aruba.Business.DTO
{
    public class DedicatedServerOrder
    {
        public int CustomerID { get; set; }
        public int Duration { get; set; }
        public int? PaymentID { get; set; }
        public bool IsRenewal { get; set; }
        public string ServerName { get; set; }
        public int? ServerID { get; set; }
        public int ServiceType { get; set; }
        //public decimal VatValue { get; set; }

        public int? HddSoInstallArticleId { get; set; }
        public string HddSoInstallArticleDesc { get; set; }


        public List<ProductInfo> ListOfProducts { get; set; }
        public List<AttributeInfo> LoginAttributes { get; set; }
        public List<AttributeInfo> OrderAttributes { get; set; }
        public LegalContractSignatureInternal[] Signatures { get; set; }
        public Dictionary<string, Aruba.Common.Extensions.DTO.AdditionalCostInfo> AdditionalCost { get; set; }
        public int AdditionalCostDuration { get; set; }
        public bool? SendMail { get; set; }
        public string PriceListCode { get; set; }
        public string CustomPriceListConfigurationCode { get; set; }
        public string VoucherCode { get; set; }
        public string RootServerCategory { get; set; }
        public int? LoginID { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
        public bool IsActive1MonthOffer { get; set; }
        public List<string> Notes { get; set; }
        public List<RaidConfiguration> RaidConfigurations { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public List<DcServiceAutoEvadeArticle> AutoEvadeArticles { get; set; }
        //public int OrderVatValue
        //{
        //    get
        //    {
        //        return Convert.ToInt32(this.OrderAttributes.Where(x => x.Key.Equals("AliquotaIVA")).Select(x => x.Value).SingleOrDefault());
        //    }
        //}
        public string FirewallModeSetting { get; set; }        
        public Nullable<int> ServerPositionArticleId { get; set; }
        public string CryptedVDSPwd { get; set; }
        public bool IsVDSServer { get; set; }

        public bool hasAIFrameworkOS { get; set; } = false;
    }
}