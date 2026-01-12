using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CreateCustomerDocumentFileRequest
    {
        public string SourceFileName { get; set; }
        public SecureBinary SecureContent { get; set; }
        public string Login { get; set; }
        public int LoginId { get; set; }
        public int CustomerDocumentId { get; set; }        
        public CustomerDocumentFileType CustomerDocumentFileType { get; set; }
    }
}
