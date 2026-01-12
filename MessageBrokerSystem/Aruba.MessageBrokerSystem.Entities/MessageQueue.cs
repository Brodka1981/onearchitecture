using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class MessageQueue
    {
        public int MessageID { get; set; }
        public string WorkflowClassAssembly { get; set; }
        public string WorkflowClassName { get; set; }
        public string WorkflowParameters { get; set; }
        public string MessageBrokerRequest { get; set; }

        public bool IsAsync { get; set; }
        public bool? CanReverse { get; set; }
        public bool? CanRetry { get; set; }
        public int? CurrentAttemp { get; set; }
        public int? MaxAttemps { get; set; }
        public int? CurrentStep { get; set; }
        public int? TotalSteps { get; set; }
        public bool IsProcessed { get; set; }
        public bool IsRunning { get; set; }
        public bool IsReversing { get; set; }
        public bool? IsSuccess { get; set; }
        public bool? HasError { get; set; }
        public string Error { get; set; }
        public bool? HasReverseError { get; set; }
        public string ReverseError { get; set; }
        public bool? IsReversed { get; set; }
        public bool? IsToRetry { get; set; }
        public int? NextAttempDelaySec { get; set; }

        public DateTime InsertDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int? ReferenceId { get; set; }
        public string ReferenceValue { get; set; }
        public string ClientIP { get; set; }
        public string AppName { get; set; }
        public string Login { get; set; }
        public int? CompanyID { get; set; }
        public string SessionID { get; set; }
        public string RequestID { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Version { get; set; }

        public string Result { get; set; }
        public int? ParentMessageID { get; set; }

        public string InitialMsgProvider { get; set; }
        public string MsgProvider { get; set; }
        public string ServerIP { get; set; }
        public string ConsoleID { get; set; }
        public string CallerIP { get; set; }

        public int? LastUpdateSec { get; set; }
        public int? InsertedSec { get; set; }

        public string QueueConfigName { get; set; }
        public string SysError { get; set; }

        public List<MessageQueueDetail> MessageQueueDetails { get; set; }

        public MessageQueue()
        {
            MessageQueueDetails = new List<MessageQueueDetail>();
        }

        public bool CheckRunningEffective(int aliveSecond)
        {
            if (IsRunning && LastUpdateSec.HasValue && LastUpdateSec.Value < aliveSecond)
                return true;
            return false;
        }
    }
}
