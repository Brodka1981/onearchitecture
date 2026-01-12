using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.SDN
{
    public class SDNError
    {
        public string Type { get; set; }
        public string Title { get; set; }
        public int Status { get; set; }
        public string Detail { get; set; }
        public string Instance { get; set; }
        public string TraceId { get; set; }
        public string ErrorInfo
        {
            get
            {
                return Errors == null ? "" : JsonConvert.SerializeObject(Errors);
            }
        }
        public object Errors { get; set; }
    }
}
