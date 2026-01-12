using System;

namespace Aruba.Business.DTO
{
    public class WFSendEmailMistakenContractCommunication_Request
    {
        public string OperationType { get; set; }
        public int? MaxCommunicationsToProcess { get; set; }
        public DateTime? MinDateToProcess { get; set; }
        public DateTime? MaxDateToProcess { get; set; }
    }
}
