using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudExistsResult
    {
        public bool flagExist { get; set; }
        public bool userHasOTP { get; set; }
        public string otpUser { get; set; }
    }
}
