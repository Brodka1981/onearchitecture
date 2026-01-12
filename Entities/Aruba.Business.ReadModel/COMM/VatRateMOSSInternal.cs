using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class VatRateMOSSInternal
    {        
        public string VatRateCode { get; set; }
        public decimal Rate { get; set; }
        public Guid Token { get; set; }
    }
}
