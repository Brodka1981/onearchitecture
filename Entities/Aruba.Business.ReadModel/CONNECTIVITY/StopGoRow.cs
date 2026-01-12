using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class StopGoRow
    {
        public int Id { get; set; }
        public int ServiceID { get; set; }
        public int RadiusProfileId { get; set; }
        public int TotalDaysUsed { get; set; }
        public decimal? Discount { get; set; }
        public int? IDOrder { get; set; }
        public StopGoRowStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime StopDate { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? CancellationDate { get; set; }
        public DateTime? RadiusProcessedDate { get; set; }
        public DateTime? BilledDate { get; set; }
    }
}
