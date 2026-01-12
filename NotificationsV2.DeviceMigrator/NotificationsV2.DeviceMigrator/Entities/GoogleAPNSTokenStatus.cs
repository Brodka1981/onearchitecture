using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.DeviceMigrator.Entities
{
    public class GoogleAPNSTokenStatus
    {
        public string apns_token { get; set; }
        public string status { get; set; }
        public string registration_token { get; set; }

        public override string ToString()
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(this);
        }
    }
}
