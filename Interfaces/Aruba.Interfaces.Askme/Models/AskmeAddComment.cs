using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme.Models
{
    public class AskmeAddComment
    {
        public int RequestId { get; set; }
        public string Note { get; set; }
        public int UserId { get; set; }
        public string UploadId { get; set; }
        public List<string> Attachments { get; set; }
    }

}
