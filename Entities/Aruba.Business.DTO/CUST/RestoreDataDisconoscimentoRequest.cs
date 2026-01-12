using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RestoreDataDisconoscimentoRequest
    {
        public Guid GuidChange { get; set; }
        public string RequestApp { get; set; }
        public string RequestDevice { get; set; }
    }
}
