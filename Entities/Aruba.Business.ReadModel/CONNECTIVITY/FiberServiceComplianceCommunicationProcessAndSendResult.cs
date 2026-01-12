using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceComplianceCommunicationProcessAndSendResult
    {
        public FiberServiceComplianceCommunicationProcessResult Process { get; set; } = new FiberServiceComplianceCommunicationProcessResult();
        public FiberServiceComplianceCommunicationSendResult Send { get; set; } = new FiberServiceComplianceCommunicationSendResult();
    }

    public class FiberServiceComplianceCommunicationProcessResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }

        public List<FiberServiceComplianceCommunicationProcessDetail> Details { get; set; } = new List<FiberServiceComplianceCommunicationProcessDetail>();
    }

    public class FiberServiceComplianceCommunicationProcessDetail
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public Enums.FiberServiceComplianceCommunicationTypes CommunicationTypes { get; set; }
        public bool IsProcessed { get; set; }
        public List<string> ProcessingErrors { get; set; } = new List<string>();
        public string ProcessingFail { get; set; }
    }

    public class FiberServiceComplianceCommunicationSendResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }
        public List<FiberServiceComplianceCommunicationSendDetail> Details { get; set; } = new List<FiberServiceComplianceCommunicationSendDetail>();
    }

    public class FiberServiceComplianceCommunicationSendDetail
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public Enums.FiberServiceComplianceCommunicationTypes CommunicationTypes { get; set; }
        public bool IsProcessed { get; set; }
        public List<string> ProcessingErrors { get; set; } = new List<string>();
        public string ProcessingFail { get; set; }
        public int Sent { get; set; }
        public int SentWithError { get; set; }
    }
}