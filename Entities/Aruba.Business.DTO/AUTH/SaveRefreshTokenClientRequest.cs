using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SaveRefreshTokenClientRequest
    {
        public Guid guid { get; set; }
        public string code { get; set; }
    }
}
