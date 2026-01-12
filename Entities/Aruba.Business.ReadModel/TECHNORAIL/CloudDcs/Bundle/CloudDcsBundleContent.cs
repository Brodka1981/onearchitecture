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
    public class CloudDcsBundleContent
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int NumServices { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public CloudDcsBundleStatus Status { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}
