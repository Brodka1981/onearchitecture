using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Billing.DTO
{
    public class ContractSignature
    {
        public int? ContractSignatureID { get; set; }
        public string ContractCode { get; set; }
        public int Version { get; set; }
        public bool IsSigned { get; set; }
        public string SignatureContent { get; set; }

        public string WorkflowID { get; set; }
        public int? StepID { get; set; }
        public int? ProductFamilyID { get; set; }
        public int? ProductID { get; set; }
        public int? ArticleID { get; set; }

        public int? OrderID { get; set; }
    }
}
