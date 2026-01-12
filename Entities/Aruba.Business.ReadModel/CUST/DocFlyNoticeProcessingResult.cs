using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DocFlyNoticeProcessingResult
    {
        public string PdaId { get; set; }
        public int? CustomerDocumentId { get; set; }
        public string ResponseMessage { get; set; }
    }
}
