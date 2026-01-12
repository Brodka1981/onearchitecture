using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels
{
    internal class PluginEnableRequest
    {
        [JsonProperty(PropertyName = "release_name")]
        string ReleaseName { get; set; }

        [JsonProperty(PropertyName = "scale_options")]
        ServiceScaleOptions ScaleOptions { get; set; }

        public PluginEnableRequest()
        {
            ReleaseName = "";
            ScaleOptions = new ServiceScaleOptions(1);
        }

        public PluginEnableRequest(string releaseName, int replicaCount)
        {
            ReleaseName = releaseName;
            ScaleOptions = new ServiceScaleOptions(replicaCount);
        }
    }

    internal class ServiceScaleOptions
    {
        [JsonProperty(PropertyName = "replica_count")]
        public int ReplicaCount { get; set; }

        public ServiceScaleOptions() 
        { 
            ReplicaCount = 1;
        }

        public ServiceScaleOptions(int replicaCount)
        {
            ReplicaCount = replicaCount;
        }
    }
}
