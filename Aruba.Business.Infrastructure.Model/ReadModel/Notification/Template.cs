using System;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Notification
{
    public class Template
    {
        public int NotificationID { get; set; }
        public string Description { get; set; }
        public int? CompanyID { get; set; }
        public int NotificationTypeID { get; set; }
        public int? ProductFamilyID { get; set; }
        public int? ProductID { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public int? ServiceTypeID { get; set; }
        public string ServiceTypeName { get; set; }
        public int BrandID { get; set; }
        public string DefaultSender { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
    }
}
