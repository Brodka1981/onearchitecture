using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SmsResetPassword
    {
        public string UserName { get; set; }
        public string SmsLogin { get; set; }
        public SecureString NewPassword { get; set; }
    }
}
