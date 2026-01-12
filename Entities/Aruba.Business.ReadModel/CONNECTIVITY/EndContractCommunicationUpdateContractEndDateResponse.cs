using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class EndContractCommunicationUpdateContractEndDateResponse
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }
        public List<EndContractCommunicationUpdateContractEndDateResponseDetail> Details { get; set; } = new List<EndContractCommunicationUpdateContractEndDateResponseDetail>();
    }

    public class EndContractCommunicationUpdateContractEndDateResponseDetail
    {
        public int ServiceId { get; set; }
        public bool IsProcessed { get; set; }
        public List<string> ProcessingErrors { get; set; } = new List<string>();
        public string ProcessingFail { get; set; }
    }
}
