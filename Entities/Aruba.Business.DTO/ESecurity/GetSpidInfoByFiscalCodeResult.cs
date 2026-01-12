using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity
{
   public class GetSpidInfoByFiscalCodeResult
    {
        public string idspid { get; set; }
        public string IdentityType { get; set; } //personal, business, professional
        public string FiscalCode { get; set; }
        public int CredentialLevel { get; set; }
        public string Status { get; set; }
        public List<string> Channels { get; set; }
        public bool IdentityIsActive { get; set; }
    }
}
