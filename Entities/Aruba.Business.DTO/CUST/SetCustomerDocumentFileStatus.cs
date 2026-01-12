using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SetCustomerDocumentFileStatus
    {
        public int CustomerDocumentId { get; set; }
        public int CustomerDocumentFileId { get; set; }
        public CustomerDocumentFileStatus ValidationStatus { get; set; }
        public CustomerDocumentRejectionReason? RejectionReason { get; set; }
        public string OperatorName { get; set; }
        public DateTime ValidationByDateTime { get; set; }
        public int? ModifiedEventLogId { get; set; }
        public bool SendNotification { get; set; }

    }
}
