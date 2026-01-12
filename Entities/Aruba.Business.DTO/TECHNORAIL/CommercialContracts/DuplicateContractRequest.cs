using System;

namespace Aruba.Business.DTO
{
    public class DuplicateContractRequest
    {
        public int ContractId { get; set; }
        public string NewContractCode { get; set; }
        public DateTime NewContractDate { get; set; }
        public bool CopyAttachments { get; set; }
    }
}