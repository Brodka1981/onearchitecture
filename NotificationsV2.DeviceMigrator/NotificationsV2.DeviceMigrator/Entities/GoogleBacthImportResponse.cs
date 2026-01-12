using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.DeviceMigrator.Entities
{
    public class GoogleBacthImportResponse
    {
        public GoogleAPNSTokenStatus[] results { get; set; }
    }
}
