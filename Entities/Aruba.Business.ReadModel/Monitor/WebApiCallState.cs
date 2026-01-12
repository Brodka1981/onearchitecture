using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Monitor
{
    public class WebApiCallState
    {
        public int? ResultMessageId { get; set; }

        public bool IsWebApiProcessed { get; set; }
        public bool IsWebApiSuccess { get; set; }
        public bool HasWebApiRequest { get; set; }
        public bool HasWebApiResponse { get; set; }

        public string WebApiResultCode { get; set; }
        public string WebApiResultMessage { get; set; }
        public string WebApiValidationResultSummary { get; set; }
        public string WebApiExceptionMessage { get; set; }

        public DateTime? RequestWebApiDate { get; set; }
        public DateTime? ResponseWebApiDate { get; set; }

        public bool IsMessageQueueEnqueued { get; set; }
        public bool IsMessageQueueProcessed { get; set; }
        public bool IsMessageQueueSuccess { get; set; }
        public string MessageQueueError { get; set; }

        public MessageQueueLogStack MessageQueueLogStack { get; set; }
    }

    public class MessageQueueLogStack
    {
        public int MessageId { get; set; }
        public string WorkFlow { get; set; }
        public bool IsProcessed { get; set; }
        public bool IsSuccess { get; set; }
        public string Error { get; set; }

        public List<MessageQueueLogStack> Children { get; set; }

        public override string ToString()
        {
            return string.Format("{0}: {1}", MessageId, WorkFlow);
        }
    }
}
