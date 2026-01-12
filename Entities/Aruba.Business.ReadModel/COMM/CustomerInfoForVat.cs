using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerInfoForVat
    {
        public string FiscalCode { get; set; }
        public string VatNumber { get; set; }
        public int CustomerType { get; set; }
        public string NationIsoCode { get; set; }
    }
}
