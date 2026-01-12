using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CheckOtpRequest
    {
        public string AuthRequestId { get; set; }
        public string VerificationCode { get; set; }
        public string Username { get; set; }        
    }

    public class CheckOtpRequestInternal
    {        
        public string operationType { get; set; }
        public string verificationCode { get; set; }
        public bool consumed { get; set; }
        public string userId { get; set; }
    }
}
