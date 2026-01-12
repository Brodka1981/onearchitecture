using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractOrderFinalize
    {
        public CommContractsRequestSavingType SavingType { get; set; }
        public DateTime? ActualNextRenewServiceDate { get; set; }
        public int ContractId { get; set; }
        public string ContractCode { get; set; }
        public int VersionId { get; set; }
        public int Duration { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatRate { get; set; }
        public List<int> OrderIds { get; set; }
        public List<CommercialContractOrderItem> OrderItems { get; set; }
        public List<CommercialContractAssignedService> AssignedServices { get; set; }
        public List<CommercialContractOrderPayment> OrderPayments { get; set; }
        public bool IsEvadedConfiguration { get; set; }
        public string MultiOrder { get; set; }
        public bool IsDummyContract { get; set; }
        public int LastCommContractsVersionID { get; set; }
        public bool SendMailToCustomer { get; set; }
    }
}
