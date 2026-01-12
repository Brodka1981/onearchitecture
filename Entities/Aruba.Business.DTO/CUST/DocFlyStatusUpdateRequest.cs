using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class DocFlyStatusUpdateRequest
    {
        public long Timestamp { get; set; }
        public string Type { get; set; }
        public JObject Payload { get; set; }
        public string Version { get; set; }
    }
}
