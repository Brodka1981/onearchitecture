using System;
using System.Collections.Generic;
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class CustomerGdprParameter
    {
        public string ReferenceId { get; set; }
        public string ReferenceType { get; set; }
        public string Operator { get; set; }
        public string IPAddress { get; set; }
        public string ServiceCode { get; set; }
        public string LanguageIsoCode { get; set; }
       public List<GdprContractSignature> GdprContractSignatures { get; set; }

    }
}