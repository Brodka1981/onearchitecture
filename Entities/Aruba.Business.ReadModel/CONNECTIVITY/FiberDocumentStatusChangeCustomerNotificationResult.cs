using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberDocumentStatusChangeCustomerNotificationResult
    {
        public List<FiberDocumentStatusChangeCustomerNotificationResultDetail> Details { get; set; }
    }

    public class FiberDocumentStatusChangeCustomerNotificationResultDetail
    {
        public int ServiceId { get; set; }
        public int CustomerDocumentId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}