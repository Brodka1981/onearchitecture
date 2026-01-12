using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ProcessDocumentConservationResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }        
        public int ProcessedWithError { get; set; }
        public int Failed { get; set; }
        public List<DocumentConservationResultDetail> Details { get; set; }

        public ProcessDocumentConservationResult()
        {
            Details = new List<DocumentConservationResultDetail>();
        }
    }

    public class DocumentConservationResultDetail
    {
        public int CustomerDocumentId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }        
    }    
}
