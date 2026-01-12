using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentFileInternal
    {
        public int FileId { get; set; }
        public string RepositoryFileName { get; set; }
        public SecureBinary Content { get; set; }
        public int CustomerDocumentId { get; set; }        
        public DateTime? ModifiedOnUtc { get; set; }
        public string SourceFileName { get; set; }
        public Enums.CustomerDocumentFileStatus Status { get; set; }
        public Enums.CustomerDocumentFileType FileType { get; set; }
    }
}
