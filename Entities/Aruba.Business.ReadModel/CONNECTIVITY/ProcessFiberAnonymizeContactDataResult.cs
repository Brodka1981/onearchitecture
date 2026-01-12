using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberAnonymizeContactDataResult
    {
        public List<ProcessFiberAnonymizeContactDataDetail> Results { get; set; }
    }

    public class ProcessFiberAnonymizeContactDataDetail
    {
        public int ServiceId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}