using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme.Models
{
    public class AskmeRequest
    {
        public int RequestId { get; set; }
        public DateTime RequestDate { get; set; }
        public string State { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string PriorityCode { get; set; }
        public int TicketId { get; set; }
        public string CompanyCode { get; set; }
        public string ServiceCode { get; set; }
        public string AssetCode { get; set; }
        public string RequestTypeCode { get; set; }
        public AskmeUser ClosedBy { get; set; }
        public AskmeUser SuspendedBy { get; set; }
        public AskmeUser CreatedBy { get; set; }
        public List<AskmeComment> Comments { get; set; }
        public List<AskmeFileInfo> Attachments { get; set; }
        public string ProductType { get; set; }
        public string ProductName { get; set; }
        public string AdvanceState { get; set; }
    }
}
