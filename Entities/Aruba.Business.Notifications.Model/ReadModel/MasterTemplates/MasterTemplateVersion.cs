using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class MasterTemplateVersion
    {
        public int MasterTemplateHistoryID { get; set; }
        public int MasterTemplateID { get; set; }
        public string MasterTemplateName { get; set; }
        public string Description { get; set; }
        public int StatusID { get; set; }
        public string Note { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
    }
}
