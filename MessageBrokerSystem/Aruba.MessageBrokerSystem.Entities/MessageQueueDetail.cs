using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class MessageQueueDetail
    {
        public MessageQueue MessageQueue { get; set; }

        public int MessageID { get; set; }
        public int Step {get; set;}
        public string OperationClassName {get; set;}
        public string OperationParameters {get; set;}
        public bool? CanReverse {get; set;}
        public bool? CanRetry { get; set; }
        public int? CurrentAttemp { get; set; }
        public int? MaxAttemps {get; set;}
        public bool IsProcessed {get; set;}
        public bool IsRunning {get; set;}
        public bool IsReversing {get; set;}
        public bool? IsSuccess {get; set;}
        public bool? HasError {get; set;}
        public string Error {get; set;}
        public bool? HasReverseError {get; set;}
        public string ReverseError {get; set;}
        public bool? IsReversed { get; set; }
        public bool? IsToRetry { get; set; }
        public int? NextAttempDelaySec { get; set; }

        public DateTime InsertDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string Result { get; set; }
        public string ObjectState { get; set; }
    }
}
