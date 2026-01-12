using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PECCoreSetContactResponse
    {
        public Meta meta { get; set; }
        public Datas data { get; set; }
        public List<object> errors { get; set; }
    }

    public class Meta
    {
        public long timestamp { get; set; }
        public string apiversion { get; set; }
    }

    public class Datas
    {
        public object accountCreationTs { get; set; }
        public string mail { get; set; }
        public string mailStatus { get; set; }
        public string mobile { get; set; }
        public string mobileStatus { get; set; }
        public object otpMailSentTs { get; set; }
        public object otpMobileSentTs { get; set; }
    }
   
}
