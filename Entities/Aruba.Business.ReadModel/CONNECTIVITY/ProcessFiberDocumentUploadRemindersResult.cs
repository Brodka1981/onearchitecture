using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberDocumentUploadRemindersResult
    {
        public int ToProcess { get; set; }
        public int Sent { get; set; }
        public int Skipped { get; set; }
        public int Failed { get; set; }
        public List<ProcessFiberDocumentUploadRemindersResultDetail> Details { get; set; }
    }

    public class ProcessFiberDocumentUploadRemindersResultDetail
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}