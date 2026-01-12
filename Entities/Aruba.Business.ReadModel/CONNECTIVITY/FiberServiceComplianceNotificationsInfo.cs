using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceComplianceNotificationsInfo
    {
        public List<FiberServiceComplianceNotificationYearInfo> NotificationsInfoByYear { get; set; }
    }

    public class FiberServiceComplianceNotificationYearInfo
    {
        public int? Id { get; set; }
        public int Year { get; set; }
        public ServiceNotificationsStatuses Status { get; set; }
        public DateTime? SentAtUtc { get; set; }
        public FiberServiceComplianceCommunicationTypes CommunicationType { get; set; }
    }
}
