using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class WFCloudExpireDeviceNotificationResult
    {
        public WFCloudExpireDeviceNotificationResult()
        {
            Details = new List<WFCloudExpireDeviceNotificationDetail>();
        }
        public DateTime CheckDeviceFromDate { get; set; }
        public DateTime CheckDeviceToDate { get; set; }
        public int TotDeviceExaminated { get; set; }
        public int TotNotificationsSent { get; set; }
        public List<WFCloudExpireDeviceNotificationDetail> Details { get; set; }
    }

    public class WFCloudExpireDeviceNotificationDetail
    {
        public int CustomerId { get; set; }
        public int DeviceId { get; set; }
        public int DeviceTypeId { get; set; }
        public string NotificationSentToEmail { get; set; }
        public DateTime DeviceExpireDate { get; set; }
    }
}
