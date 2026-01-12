using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractCommunication
    {
        public int CommunicationId { get; set; }
        public int? CommContractsId { get; set; }
        public int? CustomerId { get; set; }
        public int? LoginId { get; set; }
        public string LanguageISOCode { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public string Recipient { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public Nullable<System.DateTime> CommunicationDataOnUtc { get; set; }
        public string UniqueContextCode { get; set; }
        public bool? DeliveryFailed { get; set; }
        public string DeliveryError { get; set; }
        public int? CommContractsVersionID { get; set; }
        public string MultiOrdersID { get; set; }
        public int? RecipientType { get; set; }

    }
}