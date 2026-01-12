using System;

namespace Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry
{
    public class ServiceExpiryNotificationSent
    {
        public int ServiceExpiryNotificationHistoryDetailID { get; set; }
        public int ServiceId { get; set; }
        public int ServiceTypeId { get; set; }
        public string ServiceTypeName { get; set; }
        public DateTime ExpireDate { get; set; }
        public string Address { get; set; }
        public DateTime? SentDate { get; set; }
        public string ProductCode { get; set; }
    }
}
