using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DcServiceCloudBackupCheckAvailableSpaceResult
    {
        public double PercetualThreshold { get; set; }
        public int ServicesFound { get; set; }
        public List<DcServiceCloudBackupCheckAvailableSpaceDetail> Details { get; set; }
    }

    public class DcServiceCloudBackupCheckAvailableSpaceDetail
    {
        public int ServiceId { get; set; }
        public int BackupAccountId { get; set; }
        public double CurrentQuote { get; set; }
        public string NotificationTypeSent { get; set; }
        public string Errors { get; set; }
    }
}
