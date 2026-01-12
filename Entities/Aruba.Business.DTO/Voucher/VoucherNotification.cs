using System;

namespace Aruba.Business.DTO.Voucher
{
    public class VoucherNotification
    {
        public int NotificationTypeID { get; set; }
        public NotificationUser[] NotificationUsers { get; set; }
    }



    public class VoucherUserNotification
    {
        public Guid ID { get; set; }
        public int NotificationTypeID { get; set; }
        public int VoucherID { get; set; }
        public string VoucherCode { get; set; }
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public string Username { get; set; }
        public string UserEmail { get; set; }
        public string ExternalCode { get; set; }
        public int LanguageID { get; set; }
    }
}
