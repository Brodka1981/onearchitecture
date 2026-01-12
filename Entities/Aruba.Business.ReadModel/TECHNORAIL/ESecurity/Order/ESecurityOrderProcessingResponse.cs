using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ESecurityOrderProcessingResponse
        : IESecurityOrderProcessingResponse
    {
        public ESecurityOrderProcessingResponse()
        {
            this.Results = new List<ESecurityOrderProcessingResult>();
        }

        public List<ESecurityOrderProcessingResult> Results { get; set; }
        public int TotalAlreadyProcessed { get; set; }
        public int TotalRecordsProcessed { get; set; }
        public int TotalSkipped { get; set; }
        public int TotalSucceeded { get; set; }
        public int? ResultCode { get; set; }
        public string ResultMessage { get; set; }
    }
}
