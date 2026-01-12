using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ProcessFiberMessageQueueRetriesParameter
    {
        public List<int> MessageIds { get; set; }
        public bool EnqueueAsyncRetries { get; set; }
    }
}