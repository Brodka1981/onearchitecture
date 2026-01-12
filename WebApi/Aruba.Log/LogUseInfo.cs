using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Log
{

    public enum InfoLogLevel
    {
        TraceInit = 1,
        TraceEnd = 3,
        Exception = 4,
    }

    public class LogUseInfo
    {
        public string ClientIp { get; set; }
        public string WorkFlowId { get; set; }
        public string SessionId { get; set; }
        public string ServerIp { get; set; }
        public string Company { get; set; }
        public string Product { get; set; }

        public string UserLogin { get; set; }
        public string UserLang { get; set; }
        public string UserCurrency { get; set; }
        public string UserBrowser { get; set; }

        public object RequestId { get; set; }


        public static LogUseInfo GetUserInfo()
        {
            return new LogUseInfo
            {
                ClientIp = "127.0.0.1"

            };
        }
    }
}
