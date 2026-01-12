using System;

namespace Aruba.Business.DTO
{
    public class CommercialContractAttachmentInfo
    {
        public Guid? InternalId { get; set; }
        public int AttachmentId { get; set; }
        public string Filename { get; set; }
        public string InternalFilename { get; set; }
        public DateTime? UploadDate { get; set; }
    }
}