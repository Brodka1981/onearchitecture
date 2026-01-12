using System;

namespace Aruba.Business.DTO
{
    public class WFSendOrdersOceanoTechnorail_Request
    {
        public int MaxOrdersToProcess { get; set; }
        public DateTime MinDateToProcess { get; set; }
        public int ProcessingLatencyDays { get; set; }
    }
}
