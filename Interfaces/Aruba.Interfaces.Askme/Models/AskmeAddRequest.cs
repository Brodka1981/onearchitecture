using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme.Models
{
    public class AskmeAddRequest
    {
        public AskmeAddRequest()
        {
            Canal = "WEB";
        }        
        public int CompanyId { get; set; }
        public int ContactId { get; set; }
        public string ServiceCode { get; set; }
        public string ParentCode { get; set; }
        public string RequestTypeCode { get; set; }
        public string PriorityCode { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }        
        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public string Canal { get; set; }
        public string UploadId { get; set; }
        public string NotificationEmail { get; set; }
        public List<string> Attachments { get; set; }
    }
}
