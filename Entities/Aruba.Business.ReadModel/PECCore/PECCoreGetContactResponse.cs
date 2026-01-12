using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PECCoreGetContactResponseMeta
    {
        public long timestamp { get; set; }
        public string apiversion { get; set; }
    }

    public class PECCoreGetContactResponseData
    {
        public DateTime accountCreationTs { get; set; }
        public string mail { get; set; }
        public string mailStatus { get; set; }
        public object mobile { get; set; }
        public object mobileStatus { get; set; }
        public object otpMailSentTs { get; set; }
        public object otpMobileSentTs { get; set; }
        public bool status2fa { get; set; }
        public string type2fa { get; set; }
        public DateTime createTs { get; set; }
        public DateTime lastModifyTs { get; set; }
        public string creationBy { get; set; }
        public string lastModifyBy { get; set; }
        public DateTime mailLastModifyTs { get; set; }
        public string mailLastModifyBy { get; set; }
        public object mobileLastModifyTs { get; set; }
        public object mobileLastModifyBy { get; set; }
        public object status2faLastModifyTs { get; set; }
        public object status2faLastModifyBy { get; set; }
    }

    public class PECCoreGetContactResponseError
    {
        public string code { get; set; }
        public string message { get; set; }
        public object detailedMessage { get; set; }
    }

    public class PECCoreGetContactResponse
    {
        public PECCoreGetContactResponseMeta meta { get; set; }
        public PECCoreGetContactResponseData data { get; set; }
        public List<PECCoreGetContactResponseError> errors { get; set; }
    }


}
