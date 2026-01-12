using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.TECHNORAIL.Cloud.XmlParameters
{
    public class CloudCouponRequestHistoryParameter
    {
        public DateTime RD { get; set; }
        public string RCPC { get; set; }
        public string AP { get; set; }
        public string VNTI { get; set; }
        public string MN { get; set; }
        public string EA { get; set; }
        public string VC { get; set; }
        public string OP { get; set; }
        public bool VS { get; set; }
        public string RM { get; set; }
    }
}
