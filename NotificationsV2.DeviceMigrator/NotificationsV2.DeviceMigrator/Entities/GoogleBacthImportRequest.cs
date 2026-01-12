using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.DeviceMigrator.Entities
{
    public class GoogleBacthImportRequest
    {
        public string application { get; set; }
        public bool sandbox { get; set; }
        public string[] apns_tokens { get; set; }
    }
}
