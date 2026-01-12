using System;

namespace Aruba.Business.ReadModel
{
    public class UserServiceNote
    {
        public int UserServiceNoteID { get; set; }
        public int ServiceID { get; set; }
        public int ServiceTypeID { get; set; }
        public string NoteType { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? DeletionDate { get; set; }
        public DateTime? LastUpdateDate { get; set; }
        public string Note { get; set; }
        public string ServiceType { get; set; }
    }
}
