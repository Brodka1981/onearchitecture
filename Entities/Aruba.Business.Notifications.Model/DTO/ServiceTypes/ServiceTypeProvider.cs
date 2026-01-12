using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class ServiceTypeProvider
    {
        public int ProviderID { get; set; }
        public string Sender { get; set; }

        public List<ServiceTypeProviderSender> ServiceTypeProviderSenders { get; set; }
    }
}
