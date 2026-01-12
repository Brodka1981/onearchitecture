using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContractAttachmentAndNote
    {
        public int ContractId { get; set; }
        public int ContractVersionId { get; set; }
        public List<CommercialContractNote> Notes { get; set; }
        public string BillingNote { get; set; }
        public bool SendMailToCustomer { get; set; }
        public bool IsBillingBody { get; set; }
        public string OfferCode { get; set; }
        public string ContractEmail { get; set; }
        public bool NegotiationInProgress { get; set; }
        public bool RenewalFromCustomerArea { get; set; }
        public string IdDocumento { get; set; }
        public string CodiceCIG { get; set; }
        public bool IsBillingManually { get; set; }
        public List<CommercialContractAttachmentInfo> Attachments { get; set; }
        public int? SalesOperatorAddressId { get; set; }
        public string ContractStamp { get; set; }
    }
}