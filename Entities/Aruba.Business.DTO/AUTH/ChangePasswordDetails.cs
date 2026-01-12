using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ChangePasswordDetails
    {
        public string CustomerCode { get; set; }

        public string OldPassword { get; set; }

        public string NewPassword { get; set; }
    }
}
