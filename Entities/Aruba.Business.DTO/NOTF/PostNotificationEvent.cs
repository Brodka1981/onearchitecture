using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class PostNotificationEvent
    {
        public int NotificationTypeID { get; set; }

        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }

        public int? ProductID { get; set; }
        public int? ProductFamilyID { get; set; }

        public string Username { get; set; }
        public int UserID { get; set; }
        public int? ServiceTypeID { get; set; }
        public int? ServiceID { get; set; }
        public int? OrderID { get; set; }

        public bool IsExpired { get; set; }

        public bool UseCidAttachments { get; set; }

        public int? LanguageID { get; set; }

        public string ContractCode { get; set; }
        public string UniqueContextCode { get; set; }

        public IEnumerable<PostNotificationEventParameter> NotificationEventParameters { get; set; }

        public IEnumerable<PostDeliveryData> DeliveryData { get; set; }

        public List<string> AdditionalAttachAbsoluteFileNames { get; set; }

    }

}
