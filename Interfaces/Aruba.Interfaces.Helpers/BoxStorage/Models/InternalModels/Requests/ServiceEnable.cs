using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Requests
{
    internal class ServiceEnable
    {
        //remove
        //[JsonProperty(PropertyName = "enable")]
        //public bool Enable { get; set; }
        
        [JsonProperty(PropertyName = "service")]
        [JsonConverter(typeof(StringEnumConverter))]
        //Startup
        public ServiceStartupStatus Service { get; set; }

        public ServiceEnable() 
        { 
            //remove
            //Enable = true;

            Service = ServiceStartupStatus.start;
        }
        public ServiceEnable(bool enable)
        {
            //remove
            //Enable = enable;

            if (enable)
            {
                Service = ServiceStartupStatus.start;
            }
            else
            {
                Service = ServiceStartupStatus.stop;
            }
        }

    }

    internal enum ServiceStartupStatus
    {
        start,
        stop
    }
}
