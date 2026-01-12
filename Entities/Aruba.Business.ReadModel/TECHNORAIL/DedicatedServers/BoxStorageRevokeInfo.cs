using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.DedicatedServers
{
    public class BoxStorageRevokeInfo
    {
        [JsonProperty(PropertyName = "COMMERCIALE.ID_Servizio")]
        public string NomeServizio { get; set; }


        [JsonProperty(PropertyName = "CUSTOMER.LOGIN_ARUBA")]
        public string Login { get; set; }
    }
}
