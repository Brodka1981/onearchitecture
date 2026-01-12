using Aruba.Business.Infrastructure.Model.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker
{
    public class Scheduler
    {
        public int SchedulerID { get; set; }
        public string Name { get; set; }
        public int ConsoleID { get; set; }
        public int CompanyID { get; set; }
        public int BrandID { get; set; }
        public string Login  { get; set; }
        public string WorkflowClassAssembly { get; set; }
        public string WorkflowClassName { get; set; }
        public string MessageBrokerRequest { get; set; }
        public bool Enabled { get; set; }
        public DateTime? InitialDate { get; set; }
        public DateTime? NextDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? LastExecutionDate { get; set; }
        public SchedulerUmTypes? UM { get; set; }
        public int NextQuantity { get; set; }
        public bool? IsRunning { get; set; }
        public int? CurrentSchedulerExecutionsID { get; set; }
        public int? DeltaTryExecutionQuantity { get; set; }
        public SchedulerUmTypes? DeltaTryExecutionUM { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
