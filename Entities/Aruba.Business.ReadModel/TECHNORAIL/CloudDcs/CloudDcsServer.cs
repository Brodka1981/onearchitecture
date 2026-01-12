using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsServer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public CloudDcsServerStatus Status { get; set; }
        public string Model { get; set; }
        public string ModelTypeCode { get; set; }
        public string CPU { get; set; }
        public string GPU { get; set; }
        public string RAM { get; set; }
        public string OS { get; set; }
        public string HDD { get; set; }
        public string IpAddress { get; set; }
        public string ServerFarmCode { get; set; }
        //public List<string> IncludedInFolders { get; set; } = null;
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; } = null;

    }
}
