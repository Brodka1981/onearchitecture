using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SupportRequestComment
    {
        public SupportRequestComment()
        {
            Attachments = new List<SupportRequestFile>();
        }
        public SupportRequestUser CreatedBy { get; set; }
        public DateTime Created { get; set; }
        public string Note { get; set; }
        public SupportRequestCommentType Type { get; set; }
        public List<SupportRequestFile> Attachments { get; set; }
    }
}
