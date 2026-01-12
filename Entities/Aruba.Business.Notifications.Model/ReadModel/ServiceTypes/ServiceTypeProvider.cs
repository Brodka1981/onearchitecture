using System;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class ServiceTypeProvider
    {
        public int ServiceTypeProviderID { get; set; }
        public int ProviderID { get; set; }
        public string Sender { get; set; }
        public DateTime CreatedOnUTC { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUTC { get; set; }
        public string ModifiedBy { get; set; }
        public int LanguageID { get; set; }
        public List<ServiceTypeProviderSenders> ServiceTypeProviderSenders { get; set; }

    }
}
