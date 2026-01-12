using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractCommunicationMistakenData
    {
        public int CommunicationID { get; set; }
        public int CommContractsID { get; set; }
        public int CommContractsVersionID { get; set; }
        public string MultiOrdersID { get; set; }
        public string Recipient { get; set; }
        public int RecipientType { get; set; }
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public int LoginID { get; set; }
        public string ContractCode { get; set; }
        public DateTime? CommunicationDataOnUtc { get; set; }
        public string NotificationTypeCode { get; set; }
        public DateTime? ContractEffectiveDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Stato { get; set; }
    }
}
