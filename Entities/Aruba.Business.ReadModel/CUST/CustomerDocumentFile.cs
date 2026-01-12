using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentFile
    {
        public int CustomerDocumentFileId { get; set; }        
        public string SourceFileName { get; set; }
        public Enums.CustomerDocumentFileStatus Status { get; set; }
        public Enums.CustomerDocumentFileType FileType { get; set; }
        public Enums.CustomerDocumentRejectionReason? RejectionReason { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
    }

    public class CustomerDocumentFileDetail : CustomerDocumentFile
    {
        public int CustomerDocumentId { get; set; }
        public string RepositoryFileName { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
    }
}
