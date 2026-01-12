using System;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class Snippet
    {
        public int SnippetID { get; set; }
        public string SnippetName { get; set; }
        public string Description { get; set; }
        public bool Deleted { get; set; }
        public int Parameters { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public List<ActiveRelease> ActiveReleases { get; set; }
    }
}
