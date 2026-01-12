namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class SentAttachment
    {
        public int SentAttachmentType { get; set; }
        public string FilePath { get; set; }
        public string TenantID { get; set; }
        public string ObjectID { get; set; }
    }
}
