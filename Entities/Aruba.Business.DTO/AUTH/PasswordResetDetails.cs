using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PasswordResetDetails
    {
        public string RequestToken { get; set; }
        public string NewPassword { get; set; }
    }
}
