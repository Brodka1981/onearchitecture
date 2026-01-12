using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ChangePasswordRequestInternal : ChangePasswordRequest
    {
        public int CompanyId { get; set; }
        public string UserName { get; set; }          
    }
       
    
}
