using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractPaymentInfo
    {
        public string ContractCode { get; set; }
        public CommContractsEvasionStatus ActualEvasionStatus { get; set; }
        public bool IsAllOrdersPayed { get; set; }
    }
}
