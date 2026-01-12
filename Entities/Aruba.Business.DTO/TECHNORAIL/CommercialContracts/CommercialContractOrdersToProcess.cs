using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractOrdersToProcess
    {
        public int CustomerId { get; set; }
        public int? AnagraphicCode { get; set; }
        public int ContractId { get; set; }
        public string ContractCode { get; set; }
        public int VersionId { get; set; }
        public int Duration { get; set; }
        public int LoginId { get; set; }
        public string Login { get; set; }
        public List<CommercialContractServiceOrder> Orders { get; set; }
        public DateTime? ActualNextRenewServiceDate { get; set; }
        public bool IsEvadedConfiguration { get; set; }
        public string MultiOrder { get; set; }
        public string FirstMultiOrder { get; set; }
        public bool SendMailToCustomer { get; set; }
        public bool IsDummyContract { get; set; }
        public int LastCommContractsVersionID { get; set; }
        public string VatRateCode { get; set; }
        public decimal VatRate { get; set; }
    }
}
