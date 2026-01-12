using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ProcessDocFlyRequestAttachmentsChangeDataNoAuthResult
    {
        public string CheckFlusso { get; set; }
        public int PositionsFound { get; set; }
        public List<ProcessDocFlyRequestAttachmentsChangeDataNoAuthResultDetail> Details { get; set; }
        public int PositionsProcessed {
            get {
                return Details != null ? Details.Count(d => d.Processed == true) : 0;
            }
        }
        public int PositionsError
        {
            get
            {
                return Details != null ? Details.Count(d => d.Processed == false) : 0;
            }
        }
    }

    public class ProcessDocFlyRequestAttachmentsChangeDataNoAuthResultDetail
    {
        public string PracticeId { get; set; }
        public bool Processed { get; set; }
        public string Error { get; set; }
    }
}
