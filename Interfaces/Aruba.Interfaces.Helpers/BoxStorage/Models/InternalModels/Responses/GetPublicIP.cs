using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses
{
    internal class GetPublicIP
    {
        public int Id { get; set; }

        public string Ip {  get; set; }

        public string Status { get; set; }
        //created_date created_timestamp
        [JsonProperty(PropertyName = "created_date")]
        public DateTime CreatedDate { get; set; }
        //modify_timestamp
        [JsonProperty(PropertyName = "updated_date")]
        public DateTime UpdatedDate { get; set; }

        [JsonProperty(PropertyName = "netmask")]
        // mask_suffix
        public int Netmask { get; set; }
        public GetPublicIP() 
        { 
        }
    }
}
