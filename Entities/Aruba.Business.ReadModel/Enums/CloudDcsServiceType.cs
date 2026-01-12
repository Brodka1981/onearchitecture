using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum CloudDcsServiceType
    {
        Server = 1,
        Switch = 2,
        Firewall = 3,
        CloudBackup = 4,
        SmartStorage = 5,
        SwitchSWAAS = 6,
        Housing = 99,
    }
}
