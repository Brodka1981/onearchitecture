using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractCommunicationInfo
    {
        public int CommunicationId { get; set; }
        public string Recipient { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public DateTime? CommunicationDataOnUtc { get; set; }
        public string DeliveryError { get; set; }
        public int? CommContractsVersionID { get; set; }
        public string MultiOrdersID { get; set; }
        public int? RecipientType { get; set; }
    }
}