using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SendOtpResponse
    {        
        public string AuthRequestId { get; set; }
        public int ExpireIn { get; set; }
        public int Interval { get; set; }        
    }

    public class SendOtpResponseInternal
    {
        public string authRequestId { get; set; }
        public int expireIn { get; set; }
        public int interval { get; set; }
        public string channel { get; set; }
        public string channelInfo { get; set; }
        public string code { get; set; }
        public string message { get; set; }
    }
}
