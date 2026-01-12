using Aruba.Business.Infrastructure.Model.Common;
using System;

namespace Aruba.Business.Infrastructure.Model.DTO.MessageBroker
{
    public class PutScheduler
    {
        public int SchedulerID { get; set; }
        public bool? Enabled { get; set; }
        public int? ConsoleID { get; set; }
        public DateTime? NextDate { get; set; }
        public DateTime? InitialDate { get; set; }
        public int? NextQuantity { get; set; }
        public SchedulerUmTypes? UM { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
