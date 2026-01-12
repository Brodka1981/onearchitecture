using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractToProcess
    {
        public string ContractCode { get; set; }
        public int? VersionId { get; set; }
        public CommContractsRequestSavingType SavingType { get; set; }
    }
}
