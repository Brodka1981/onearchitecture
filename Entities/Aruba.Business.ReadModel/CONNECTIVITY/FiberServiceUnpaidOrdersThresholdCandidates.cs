using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceUnpaidOrdersThresholdCandidate
    {
        public int CustomerID { get; set; }
        public int? LoginID { get; set; }
        public string Login { get; set; }
        public int ServiceId { get; set; }
        public DateTime? LastAlertDate { get; set; }
    }
}
