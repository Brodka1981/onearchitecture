using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PSAItem
    {
        public string TicketId { get; set; }
        public PSAProcessingStatuses PSAProcessingStatus { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public string ErrorDescription { get; set; }
        public System.DateTime TicketCreationDate { get; set; }
        public System.DateTime CreationDate { get; set; }
        public System.DateTime LastUpdateDate { get; set; }
        public Nullable<System.DateTime> ProcessingStartDate { get; set; }
        public Nullable<System.DateTime> ProcessingEndDate { get; set; }
        public System.DateTime ExpirationDate { get; set; }
    }
}
