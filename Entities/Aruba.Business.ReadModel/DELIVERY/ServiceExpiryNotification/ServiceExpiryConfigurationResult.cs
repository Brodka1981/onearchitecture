using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceExpiryConfigurationResult
    {
        public string ProductCode { get; set; }
        public int ProductType { get; set; }
        public string ProductTypeTag { get; set; }
        public string ChannelType { get; set; }
        public System.Guid WindowID { get; set; }
        public int UserDataSourceType { get; set; }
        public string UserDataSourceIdentifier { get; set; }
        public int ServiceDataSourceType { get; set; }
        public string ServiceDataSourceIdentifier { get; set; }
        public string DefaultLanguageCode { get; set; }
        public string SendOnWeekDays { get; set; }
        public string SendBetweenHours { get; set; }
        public int Threshold { get; set; }
        public Nullable<int> Duration { get; set; }
        public Nullable<System.DateTime> LastExecutionDate { get; set; }
        public IEnumerable<ServiceExpiryConfigurationRecipient> Recipients { get; set; }
    }
}
