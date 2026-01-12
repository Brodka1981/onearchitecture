using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ChangeFreeAdslPasswordRequest
    {
        public string Login { get; set; }
        public int CompanyId { get; set; }
    }
}
