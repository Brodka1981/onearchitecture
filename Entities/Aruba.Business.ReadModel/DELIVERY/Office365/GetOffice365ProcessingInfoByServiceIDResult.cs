using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class GetOffice365ProcessingInfoByServiceIDResult
    {
        public int ServiceId { get; set; }
        public Nullable<int> OrderId { get; set; }
        public int ServiceStatusID { get; set; }
        public Nullable<System.DateTime> ProcessingStartedOn { get; set; }
        public Nullable<bool> Processed { get; set; }
        public Nullable<bool> InProcessing { get; set; }
        public Nullable<System.DateTime> ProcessedDate { get; set; }
        public Nullable<System.DateTime> LastPeekedOn { get; set; }
        public Nullable<int> PeekedRetries { get; set; }
        public Nullable<int> FailedRetries { get; set; }
        public Nullable<bool> Success { get; set; }
    }
}
