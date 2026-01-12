using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models
{
    public class TrueNasServiceRequest
    {
        public string service { get; set; }

        [JsonProperty(PropertyName = "service-control")]
        public TrueNasServiceControl serviceControl { get; set; }

        public TrueNasServiceRequest(string service, bool isSilent)
        {
            this.service = service;
            this.serviceControl = new TrueNasServiceControl(isSilent);
        }
    }

    public class TrueNasServiceControl
    {
        public bool silent { get; set; }

        public TrueNasServiceControl(bool silent)
        {
            this.silent = silent;
        }
    }

}
