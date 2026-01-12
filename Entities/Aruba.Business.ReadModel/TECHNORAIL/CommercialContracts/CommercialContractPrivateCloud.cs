using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractNoteInfo
    {
        public string Content { get; set; }
        public string LastChangeAuthor { get; set; }
        public DateTime LastChangeDate { get; set; }
        public int NoteId { get; set; }
    }
}