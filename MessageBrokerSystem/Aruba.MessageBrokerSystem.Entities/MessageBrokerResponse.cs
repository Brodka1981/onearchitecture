using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class MessageBrokerResponse
    {   
        public int? MessageId { get; set; }

        public bool IsAsync { get; set; }

        public bool Success { get; set; }
        public WorkflowOperationException Error { get; set; }

        public string ResultCode
        { 
            get
            {
                if (Error != null)
                    return Error.MessageCode.Code;
                return "";
            }
        }

        public string ResultMessage
        {
            get
            {
                if (Error != null)
                    return Error.Message;
                return null;
            }
        }

        public string ResultSystemMessage
        {
            get
            {
                if (Error != null && Error.SystemException != null)
                    return Error.SystemException.ToString();
                return null;
            }
        }

        public string ResultValue { get; set; }

        public string MsgProvider { get; set; }

        public MessageBrokerResponse()
        { }

        public MessageBrokerResponse(WorkflowOperationException error)
        {
            Error = error;
        }

        public Tobj GetResultValue<Tobj>()
        {
            return JsonSerializer.StringToObject<Tobj>(ResultValue);
        }
        
    }
}
