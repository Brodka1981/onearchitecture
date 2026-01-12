using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberMessageQueueRetriesResult
    {
        public int MessagesToRetry { get; set; }
        public int EnqueuedRetries { get; set; }
        public Dictionary<int, string> FailedEnqueues { get; set; }
    }
}