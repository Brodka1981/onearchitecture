using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class RequestChangeDataNoAuthDetail : RequestChangeDataNoAuth
    {        
        public string Country { get; set; }
        public string CountryCode { get; set; }
        public string Province { get; set; }
        public string ProvinceCode { get; set; }
        public string City { get; set; }
        public string CityCode { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string ReasonRefusal { get; set; }
        public string ClientUserAgent { get; set; }
        public string ClientIPAddress { get; set; }
        public DateTime? ValidOTPEmailInsDate { get; set; }
        public string ValidOTPEmailInsIP { get; set; }
        public DateTime? ValidOTPSMSInsDate { get; set; }
        public string ValidOTPSMSInsIP { get; set; }
        public List<RequestChangeDataNoAuthAttachment> Attachments { get; set; }
        public string PECContactActualEmail { get; set; }
        public string PECContactActualMobilePhoneNumber { get; set; }
        public bool IsPecPlus { get; set; } = false;
        public string SupervisorContactActualEmail { get; set; }
        public string SupervisorContactActualMobilePhoneNumber { get; set; }
        public DateTime? ValidOTPDisplayInsDate { get; set; }
        public string ValidOTPDisplayInsIP { get; set; }

    }
}
