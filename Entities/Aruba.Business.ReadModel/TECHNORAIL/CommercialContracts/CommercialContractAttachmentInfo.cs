using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractAttachmentInfo
    {
        public int AttachmentId { get; set; }
        public string Filename { get; set; }
        public string InternalFilename { get; set; }
        public DateTime? UploadDate { get; set; }
    }
}