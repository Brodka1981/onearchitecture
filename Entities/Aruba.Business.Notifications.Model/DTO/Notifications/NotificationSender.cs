using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class NotificationSender
    {
        public int ProviderTypeID { get; set; }
        public string Sender { get; set; }
        public int LanguageID { get; set; }
    }
}
