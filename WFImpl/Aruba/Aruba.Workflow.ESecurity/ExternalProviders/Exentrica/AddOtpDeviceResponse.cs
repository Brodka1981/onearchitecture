using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    public class AddOtpDeviceResponse
    {
        public bool     Success { get; set; }
        public string   ErrorMessage { get; set; }
        public string   ErrorCode { get; set; }
        public int?     DeviceId { get; internal set; }
    }
}
