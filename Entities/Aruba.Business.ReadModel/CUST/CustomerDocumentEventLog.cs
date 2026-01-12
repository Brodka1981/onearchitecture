using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentEventLog
    {
        public int CustomerDocumentLogId { get; set; }
        public int CustomerDocumentId { get; set; }
        public Enums.CustomerDocumentLogEventTypes CustomerDocumentLogEventType { get; set; }
        public string Username { get; set; }
        public DateTime EventDate { get; set; }
        public string Description { get; set; }
    }
}
