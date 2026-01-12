using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class StopGoDetails
    {
        public bool IsStopGoAvailable { get; set; }
        public DateTime StartContractDate { get; set; }
        public DateTime StopContractDate { get; set; }
        public int? CurrentStopGoId { get; set; }
        public List<StopGo> HistoryStopGo { get; set; }
    }

    public class StopGo
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime StopDate { get; set; }
        public decimal? DiscountValue { get; set; }
        public DateTime CreationDate { get; set; }
        public StopGoRowStatus Status { get; set; }
        public int TotalDaysUsed { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? BilledDate { get; set; }
    }
}
