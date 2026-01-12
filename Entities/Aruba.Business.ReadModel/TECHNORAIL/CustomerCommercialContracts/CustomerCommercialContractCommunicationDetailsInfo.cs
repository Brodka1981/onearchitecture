using System;

namespace Aruba.Business.ReadModel
{
    public class CustomerCommercialContractCommunicationDetailsInfo
    {
        public int CommunicationId { get; set; }

        public string Recipient { get; set; }

        public string Subject { get; set; }

        public string Content { get; set; }

        public DateTime CommunicationDataOnUtc { get; set; }
    }
}
