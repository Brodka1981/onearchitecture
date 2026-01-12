using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class UsernameRemindRequest
    {
        public string HashedEmail { get; set; }
        public string Token { get; set; }
        public string BrandCode { get; set; }
        public string CompanyCode { get; set; }
    }
}
