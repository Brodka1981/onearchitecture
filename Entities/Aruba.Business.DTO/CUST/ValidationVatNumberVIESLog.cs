using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ValidationVatNumberVIESLog
    {
        public string CountryCode { get; set; }
        public string VatNumber { get; set; }
        public string Message { get; set; }
    }
}
