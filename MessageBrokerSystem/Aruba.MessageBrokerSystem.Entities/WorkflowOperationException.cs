using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    [Serializable]
    public class WorkflowOperationException : Exception
    {
        private MessageCode _messageCode;
        public MessageCode MessageCode
        {
            get
            {
                if (_messageCode == null)
                    _messageCode = new MessageCode();
                return _messageCode;
            }
            set
            {
                _messageCode = value;
            }
        }
        public override string Message
        {
            get
            {
                return MessageCode != null ? MessageCode.Message : base.Message;
            }
        }
        public string MethodName { get; set; }
        public Exception SystemException { get; set; }
        
        public WorkflowOperationException()
            : base()
        { }

        public WorkflowOperationException(MessageCode messageCode)
            : base(messageCode.Message)
        {
            MessageCode = messageCode;
            MethodName = GetExecutingMethodName();
        }

        public WorkflowOperationException(MessageCode messageCode, Exception systemException)
            : base(messageCode.Message)
        {
            MessageCode = messageCode;
            SystemException = systemException;
            MethodName = GetExecutingMethodName();
        }

        public WorkflowOperationException(MessageCode messageCode, string systemException, params object[] args)
            : base(messageCode.Message)
        {
            MessageCode = messageCode;
            SystemException = new Exception(systemException.FormatEx(args));
            MethodName = GetExecutingMethodName();
        }

        //public WorkflowOperationException(string code, string message, params object[] args)
        //    : base(string.Format(message, args))
        //{
        //    Code = code;
        //    MethodName = GetExecutingMethodName();
        //}

        //protected WorkflowOperationException(Exception systemException, string code, string message, params object[] args)
        //    : base(string.Format(message, args))
        //{
        //    Code = code;
        //    SystemException = systemException;
        //    MethodName = GetExecutingMethodName();
        //}

        protected WorkflowOperationException(SerializationInfo info, StreamingContext context)
            : base(info, context) 
        {
            if (info == null)
                return;

            try
            {   
                this.MessageCode = (MessageCode)info.GetValue("MessageCode", typeof(MessageCode));
                this.MethodName = info.GetString("MethodName");
                this.SystemException = (Exception)info.GetValue("SystemException", typeof(Exception));
            }
            catch { }
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null)
                return;

            info.AddValue("MessageCode", this.MessageCode);

            info.AddValue("MethodName", this.MethodName);

            info.AddValue("SystemException", this.SystemException, typeof(Exception));

            // MUST call through to the base class to let it save its own state
            base.GetObjectData(info, context);
        }

        public string GetJson()
        {
            return JsonSerializer.ObjectToString(this);
        }

        public string GetDescription()
        {
            return string.Format("[Code]: {0}, [Message]: {1}, [Source]: {2}, [Method]: {3} [Stack]: {4}, [System Exception]: {5}, [System Exception Stack]: {6}", MessageCode.Code, Message, Source, MethodName, StackTrace, SystemException != null ? SystemException.Message : "", SystemException != null ? SystemException.StackTrace : "");
        }

        private string GetExecutingMethodName()
        {
            string result = "Unknown";
            StackTrace trace = new StackTrace(false);
            Type type = GetType();

            for (int index = 0; index < trace.FrameCount; ++index)
            {
                StackFrame frame = trace.GetFrame(index);
                MethodBase method = frame.GetMethod();

                if (method.DeclaringType != type && !type.IsAssignableFrom(method.DeclaringType))
                {
                    result = string.Concat(method.DeclaringType.FullName, ".", method.Name);
                    break;
                }
            }

            return result;
        }

        public override string ToString()
        {
            var s = base.ToString();
            if (SystemException != null)
                s = s + "\r\n      SystemException: " + SystemException.ToString();
            return s;
        }
    }

}
