using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class EndContractCommunicationSendNotificationResponse
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }
        public List<EndContractCommunicationSendNotificationResponseDetail> Details { get; set; } = new List<EndContractCommunicationSendNotificationResponseDetail>();
    }

    public class EndContractCommunicationSendNotificationResponseDetail {
        public int ServiceId { get; set; }
        public int? NotificationId { get; set; }
        public bool IsProcessed { get; set; }
        public List<string> ProcessingErrors { get; set; } = new List<string>();
        public string ProcessingFail { get; set; }
    }
}
