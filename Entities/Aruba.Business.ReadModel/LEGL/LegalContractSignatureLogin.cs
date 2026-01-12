using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class LegalContractSignatureLogin
    {
        public string ContractCode { get; set; }
		public int? IdLoginTechnorail { get; set; }
        public int? IdAnagraficaTechnorail { get; set; }
		public string Language { get; set; }
		public int ContractVersion { get; set; }
		public bool IsSigned { get; set; }
		public string SignatureEmail { get; set; }
		public string SignatureIPAddress { get; set; }
		public string SignatureName { get; set; }
        public DateTime SignedOnUtc { get; set; }        
    }
}
