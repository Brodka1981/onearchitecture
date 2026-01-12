using System;
using System.Collections.Generic;


namespace Aruba.Business.DTO
{
    public class CommercialContractCommunicationSendEmailRequest
    {
        public int ContractId { get; set; }
        public int? ContractVersionId { get; set; }
        public string MultiOrderID { get; set; }
        public string OperationType { get; set; }
    }
}