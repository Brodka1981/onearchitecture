using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class PostSupportRequestComment
    {
        public int RequestId { get; set; }
        public string Note { get; set; }
        public List<PostSupportRequestFile> Attachments { get; set; }

    }
}