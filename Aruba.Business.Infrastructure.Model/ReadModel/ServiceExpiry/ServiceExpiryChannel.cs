using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry
{
    public class ServiceExpiryChannel
    {
        public string ChannelType { get; set; }
        public string ProductCode { get; set; }
        public int AN2CompanyId { get; set; }
        public string AN2ServiceType { get; set; }
        public string AN2NotificationTypeSingle { get; set; }
        public string AN2NotificationTypeMultiple { get; set; }
        public string SendOnWeekDays { get; set; }
        public string SendBetweenHours { get; set; }
        public bool IsEnabled { get; set; }

    }
}
