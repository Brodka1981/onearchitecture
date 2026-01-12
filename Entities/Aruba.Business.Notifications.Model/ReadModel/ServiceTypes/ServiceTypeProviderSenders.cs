using System;


namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class ServiceTypeProviderSenders
    {
        public int ServiceTypeProviderSenderID { get; set; }
        public int ServiceTypeProviderID { get; set; }
        public int LanguageID { get; set; }
        public string Sender { get; set; }
        public DateTime CreatedOnUTC { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUTC { get; set; }
        public string ModifiedBy { get; set; }
    }
}
