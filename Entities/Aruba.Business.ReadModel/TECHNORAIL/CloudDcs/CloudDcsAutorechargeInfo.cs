using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsAutorechargeInfo
    {
        public bool Enabled { get; set; }
        public int? DeviceId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public DeviceType? DeviceType { get; set; }
        public decimal? CreditToAutoRecharge { get; set; }
    }
}
