using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSmartStorage
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public CloudDcsSmartStorageStatus Status { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; } = null;

    }
}
