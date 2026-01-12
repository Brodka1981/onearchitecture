using System.Collections.Generic;
using System.Linq;

namespace Aruba
{
    public class MessageCode
    {
        public enum enMessageType
        {
            Info,
            Warning,
            Error
        }

        public string Code { get; set; }
        public string Message { get; set; }
        public List<string> MessageParameters { get; set; }
        public enMessageType MessageType { get; set; }

        public MessageCode()
        { }

        public MessageCode(string code, string message, enMessageType messageType)
        {
            Code = code;
            Message = message;
            MessageType = messageType;
        }

        public MessageCode AddPar(params object[] messageParameters)
        {
            var message = string.Format(Message, messageParameters);
            return new MessageCode(Code, message, MessageType) { MessageParameters = messageParameters.Select(x => x?.ToString()).ToList() };
        }
    }
}
