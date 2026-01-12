using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class GdprContractsRequestParameters
    {
        public string  LanguageIsoCode { get; set; }
        public SubjectLegalType SubjectLegalType { get; set; }
        public string ServiceCode { get; set; }
        public string CountryCode { get; set; }
    }
}
