using System;

namespace Aruba.Business.ReadModel
{
    public class CustomerCommercialContractCommunicationInfo
    {
        public int CommunicationId { get; set; }

        public string Recipient { get; set; }

        public string Subject { get; set; }

        public DateTime CommunicationDataOnUtc { get; set; }

        public int Status { get; set; }
    }
}
