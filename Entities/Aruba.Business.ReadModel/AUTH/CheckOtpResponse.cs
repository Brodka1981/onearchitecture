using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CheckOtpResponse
    {
        public bool IsValid { get; set; }
    }

    public class CheckOtpResponseInternal
    {        
        public bool success { get; set; }     
        public string code { get; set; }
        public string message { get; set; }
    }
}
