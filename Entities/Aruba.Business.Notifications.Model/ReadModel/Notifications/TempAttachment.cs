using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class TempAttachment
    {
        public int TempAttachmentID { get; set; }
        public Guid FileID { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public long? NotificationEventID { get; set; }
    }
}
