using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ValidationVatNumberVIES
    {
        public string Operator { get; set; }
        public string CountryCode { get; set; }
        public string VatNumber { get; set; }
        public ValidationVatNumberVIESState State { get; set; }                        
    }
}
