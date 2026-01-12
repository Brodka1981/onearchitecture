using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractMultiorder
    {
        public string ContractCode { get; set; }
        public int ContractId { get; set; }
        public int VersionId { get; set; }
        public CommContractsRequestSavingType RequestSavingType { get; set; }
        public List<int> Orders { get; set; }
    }
}
