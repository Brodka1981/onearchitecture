using System;

namespace Aruba.Business.DTO
{
    public class ChangeContractStatusRequest
    {
        public int ContractId { get; set; }
        public int StatusId { get; set; }
        public int? VersionId { get; set; }
        public bool? IsAutoRenew { get; set; }
        public DateTime? ChangeStatusDate { get; set; }
    }
}