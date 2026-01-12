using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNShowFlatsResult
    {
        [JsonProperty("flats")]
        public List<MNUriFlat> Flats { get; set; }
    }
}
