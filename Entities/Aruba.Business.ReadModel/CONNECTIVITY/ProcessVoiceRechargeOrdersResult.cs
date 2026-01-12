using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessVoiceRechargeOrdersResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }
        public List<ProcessVoiceRechargeOrdersResultDetail> Details { get; set; }
    }

    public class ProcessVoiceRechargeOrdersResultDetail
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public int? WorkOrderId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingFail { get; set; }
        public string ProcessingError { get; set; }
    }
}
