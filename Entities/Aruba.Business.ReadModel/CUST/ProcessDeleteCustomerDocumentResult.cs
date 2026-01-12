using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ProcessDeleteCustomerDocumentResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }        
        public int Skipped { get; set; }
        public int PreviousProcessed { get; set; }
        public int Failed { get; set; }
        public List<ProcessDeleteCustomerDocumentResultDetail> Details { get; set; }

        public ProcessDeleteCustomerDocumentResult()
        {
            Details = new List<ProcessDeleteCustomerDocumentResultDetail>();
        }
    }

    public class ProcessDeleteCustomerDocumentResultDetail
    {
        public int CustomerDocumentId { get; set; }
        public bool Skipped { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }        
    }    
}
