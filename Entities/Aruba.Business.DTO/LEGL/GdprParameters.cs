using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class GdprParameters
    {
        public GdprContractsRequestParameters GdprContractsRequestParameters { get; set; }
        public List<GdprContractSignature> GdprContractSignatures { get; set; }
    }
}
