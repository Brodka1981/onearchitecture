using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Aruba.Business.ReadModel
{
    public class CloudDcsServiceInfo
    {
        public string Name { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public int AutoRenewFrequency { get; set; }
        public decimal Price { get; set; }
        public Enums.CloudDcsServiceType ServiceType { get; set; }
        public int Id { get; set; }
        
        [JsonConverter(typeof(StringEnumConverter))]
        public Enums.CloudDcsServiceStatus Status { get; set; }

        public DateTime? ExpiringDate { get; set; }
        public int? DeviceId { get; set; }
        public int? DeviceType { get; set; }
    }
}
