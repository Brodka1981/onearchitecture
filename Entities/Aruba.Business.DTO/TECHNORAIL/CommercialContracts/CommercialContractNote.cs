using System;

namespace Aruba.Business.DTO
{
    public class CommercialContractNote
    {
        public bool IsAdded { get; set; }
        public bool IsChanged { get; set; }
        public bool IsDeleted { get; set; }
        public string Content { get; set; }
        public int NoteId { get; set; }
        public bool IsFromSAP  { get; set; }
        public string User { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}