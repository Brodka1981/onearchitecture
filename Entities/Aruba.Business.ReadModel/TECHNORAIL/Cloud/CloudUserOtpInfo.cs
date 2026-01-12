using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudUserOtpInfo : CloudUser
    {
        public bool OTPActive { get; set; }
    }
}
