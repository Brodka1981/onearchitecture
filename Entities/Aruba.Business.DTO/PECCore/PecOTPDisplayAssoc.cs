using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PecOTPDisplayAssoc
    {
        public string username { get; set; }
        public bool status2fa { get; set; }
        public string type2fa { get; set; }
        public string deviceName { get; set; }

        public Data[] data { get; set; }  
    }

    public class Data
    {
        public string key { get; set; }
        public string value { get; set; }

    }
}
