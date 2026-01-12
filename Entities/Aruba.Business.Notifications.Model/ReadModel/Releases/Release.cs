using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class Release
    {
        public int ReleaseId { get; set; }
        public string ReleaseName { get; set; }
        public string ReleaseCode { get; set; }
        public string Description { get; set; }
        public string ExternalUrl { get; set; }
        public DateTime? ReleasedOnUtc { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public int StatusId { get; set; }
        public int ScriptVersion { get; set; }
    }
}
