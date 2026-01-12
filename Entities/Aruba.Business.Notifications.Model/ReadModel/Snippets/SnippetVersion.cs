using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class SnippetVersion
    {
        public int SnippetHistoryID { get; set; }
        public int SnippetID { get; set; }
        public string SnippetName { get; set; }
        public string Description { get; set; }
        public bool Deleted { get; set; }
        public string Note { get; set; }
        public DateTime CreatedOnUtc {get;set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
    }
}
