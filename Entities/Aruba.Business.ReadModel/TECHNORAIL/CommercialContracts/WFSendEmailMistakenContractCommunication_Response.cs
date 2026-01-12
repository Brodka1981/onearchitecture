using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class WFSendEmailMistakenContractCommunication_Response
    {
           public List<WFSendEmailMistakenContractCommunication_Response_CommunicationProcessed> CommunicationsProcessed { get; set; }

            public WFSendEmailMistakenContractCommunication_Response()
            {
                CommunicationsProcessed = new List<WFSendEmailMistakenContractCommunication_Response_CommunicationProcessed>();
            }

    }

    public class WFSendEmailMistakenContractCommunication_Response_CommunicationProcessed
    {
        public int CommunicationId { get; set; }
        public int CommContractsId { get; set; }
        public string ContractCode { get; set; }
        public int CustomerID { get; set; }
        public int LoginID { get; set; }
        public int CompanyID { get; set; }
        public string LanguageISOCode { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public string Recipient { get; set; }
        public DateTime CommunicationDataOnUtc { get; set; }
        public string UniqueContextCode { get; set; }
        public int? CommContractsVersionID { get; set; }
        public string MultiOrdersID { get; set; }
        public int? RecipientType { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
}
