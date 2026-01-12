using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.Services.ESecurity
{
    public class GetServiceOrdersToProcessResult
    {
        public int? ServiceID { get; set; }
        public int? OrderID { get; set; }
        public bool InProcessing { get; set; }
        public DateTime? ProcessingStartedOn { get; set; }
        public bool Processed { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public DateTime? LastPeekedOn { get; set; }
        public int PeekedRetries { get; set; }
        public int FailedRetries { get; set; }
        public bool Success { get; set; }
    }
}
