using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SupportRequestDetails : SupportRequest
    {
        public SupportRequestDetails()
        {
            Attachments = new List<SupportRequestFile>();
            Comments = new List<SupportRequestComment>();
        }

        public SupportRequestDetails(SupportRequest supportRequest)
            : this()
        {
            this.AssetCode = supportRequest.AssetCode;
            this.Created = supportRequest.Created;
            this.CreatedBy = supportRequest.CreatedBy;
            this.Description = supportRequest.Description;
            this.ProductName = supportRequest.ProductName;
            this.ProductType = supportRequest.ProductType;
            this.RequestId = supportRequest.RequestId;
            this.RequestTypeCode = supportRequest.RequestTypeCode;
            this.ServiceCode = supportRequest.ServiceCode;
            this.TicketId = supportRequest.TicketId;
            this.Status = supportRequest.Status;
            this.Subject = supportRequest.Subject;
        }
        public List<SupportRequestComment> Comments { get; set; }
        public List<SupportRequestFile> Attachments { get; set; }
    }
}
