using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class NotificheCredito
    {
        public int NotificheCreditoID { get; set; }
        public int IDCloudComputing { get; set; }
        public bool FlagNotificationTwoDays { get; set; }
        public bool FlagNotificationFiveDays { get; set; }
        public bool FlagNotificationOneDay { get; set; }
    }
}
