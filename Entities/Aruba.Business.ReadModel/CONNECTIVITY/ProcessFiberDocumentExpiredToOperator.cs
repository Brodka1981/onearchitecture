using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberDocumentExpiredToOperatorResult
    {
        public List<ProcessFiberDocumentExpiredToOperatorDetail> Results { get; set; }
    }

    public class ProcessFiberDocumentExpiredToOperatorDetail
    {
        public int ServiceId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}