using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ProcessDocumentRemovalResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }        
        public int ProcessedWithError { get; set; }
        public int Failed { get; set; }
        public List<DocumentFileRemovalDetail> Details { get; set; }

        public ProcessDocumentRemovalResult()
        {
            Details = new List<DocumentFileRemovalDetail>();
        }
    }

    public class DocumentFileRemovalDetail
    {
        public int CustomerDocumentId { get; set; }
        public int CustomerDocumentFileId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }        
    }    
}
