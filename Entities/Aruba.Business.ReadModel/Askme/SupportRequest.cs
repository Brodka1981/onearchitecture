using System;

namespace Aruba.Business.ReadModel
{
    public class SupportRequest
    {
        public int RequestId { get; set; }
        public SupportRequestStatus Status { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public DateTime Created { get; set; }
        public string AssetCode { get; set; }
        public string ProductType { get; set; }
        public string ProductName { get; set; }
        public string RequestTypeCode { get; set; }
        public string ServiceCode { get; set; }
        public int? TicketId { get; set; }
        public SupportRequestUser CreatedBy { get; set; }        

    }
}