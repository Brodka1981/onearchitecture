using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceProcessMetricsResponse
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }
        public List<FiberServiceProcessMetricsResponseDetail> Details { get; set; } = new List<FiberServiceProcessMetricsResponseDetail>();
    }

    public class FiberServiceProcessMetricsResponseDetail
    {
        public int ServiceId { get; set; }
        //public int? ProviderId { get; set; }
        //public string AcsId { get; set; }
        //public int? WorkOrderId { get; set; }
        //public DateTime? ArubaOrderDateStart { get; set; }
        //public DateTime? ArubaOrderDateEnd { get; set; }
        //public int? ProviderActivationDelayDays { get; set; }
        //public int? ArubaActivationDelay { get; set; }
        //public string AreaCode { get; set; }

        public bool IsProcessed { get; set; }
        public List<string> ProcessingErrors { get; set; } = new List<string>();
        public string ProcessingFail { get; set; }
    }
}
