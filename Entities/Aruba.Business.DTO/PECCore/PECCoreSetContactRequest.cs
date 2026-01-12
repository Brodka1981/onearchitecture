using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PECCoreSetContactRequest
    {
        public string username { get; set; }
        public string mail { get; set; }
        public object otpMailSentTs { get; set; }
        public string mobile { get; set; }
        public object otpMobileSentTs { get; set; }
    }
}
