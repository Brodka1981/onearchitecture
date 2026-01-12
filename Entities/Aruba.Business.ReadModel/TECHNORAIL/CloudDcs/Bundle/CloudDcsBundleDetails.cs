using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.Bundle
{
    public class CloudDcsBundleDetails
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int NumServices { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public CloudDcsBundleStatus Status { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate  { get; set; }
        public decimal MonthlyUnitPrice { get; set; }

        public bool AutoRenewEnabled { get; set; }
        public bool RenewAllowed { get; set; }

        public string ServerFarmCode { get; set; }

        public List<CloudDcsBundleService> BundleContent { get; set; }

        public CloudDcsBundleAutoRenewInfo AutoRenewInfo { get; set; }
    }

    public class CloudDcsBundleService
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public MyDatacenterModuleType ServiceType { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public CloudDcsModuleStatus ServiceStatus { get; set; }
    }

    public class CloudDcsBundleAutoRenewInfo 
    {
        public int? DeviceId { get; set; }
        public int? DeviceType { get; set; }
        public int? RenewMonths { get; set; }
    }
}
