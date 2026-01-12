using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractAttachmentAndNoteInfo
    {
        public List<CommercialContractAttachmentInfo> Attachments { get; set; }
        public List<CommercialContractNoteInfo> Notes { get; set; }
        public string ContractStamp { get; set; }
    }
}