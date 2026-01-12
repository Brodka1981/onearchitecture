using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ESecurityOrderNotification
    {
        public string                       BrandCode { get; set; }
        public int                          ChannelID { get; set; }
        public string                       CompanyCode { get; set; }
        public string                       Warning { get; set; }
        public int                          LanguageID { get; set; }
        public int                          NotificationTypeID { get; set; }
        public int                          OrderID { get; set; }
        public IDictionary<string, string>  Parameters { get; set; }
        public string                       Recipient { get; set; }
        public string                       Sender { get; set; }
        public int                          ServiceID { get; set; }
        public int                          UserID { get; set; }
        public string                       Username { get; set; }
    }
}