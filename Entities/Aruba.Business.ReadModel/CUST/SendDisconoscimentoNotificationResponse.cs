using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SendDisconoscimentoNotificationResponse
    {
        public bool NotificationSent { get; set; }
        public bool RequestExpired { get; set; }
    }
}
