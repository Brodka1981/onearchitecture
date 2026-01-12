using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PECOTPResponse
    {
        public OTPMeta meta { get; set; }
        public OTPDatas data { get; set; }
        public List<object> errors { get; set; }
    }

    public class OTPMeta
    {
        public long timestamp { get; set; }
        public string apiversion { get; set; }
    }

    public class OTPDatas
    {
        public bool? status2fa { get; set; }
        public string type2fa { get; set; }

    }
   
}
