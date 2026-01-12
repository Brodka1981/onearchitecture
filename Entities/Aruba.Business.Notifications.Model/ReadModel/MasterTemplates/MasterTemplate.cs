using System;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class MasterTemplate : MasterTemplateBase
    {
        public string Description { get; set; }
        public int StatusID { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public bool WrongResources { get; set; }
        public bool WrongSnippets { get; set; }
        public List<ActiveRelease> ActiveReleases { get; set; }
    }
}
