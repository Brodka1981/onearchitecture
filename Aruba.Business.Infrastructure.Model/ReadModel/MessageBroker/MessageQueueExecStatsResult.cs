using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker
{
    public class MessageQueueExecStatsResult
    {
        public IEnumerable<MessageQueueExecStat> Items { get; set; }
        public int PageNum { get; set; }
        public int TotalItems { get; set; }
    }
}
