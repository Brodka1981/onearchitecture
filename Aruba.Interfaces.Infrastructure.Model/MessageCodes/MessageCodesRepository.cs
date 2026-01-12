using System.Collections.Generic;

namespace Aruba.Interfaces.Infrastructure.Model.MessageCodes
{
    public class MessageCodesRepository
    {
        private static Dictionary<string, MessageCode> MessageCodes = new Dictionary<string, MessageCode>();

        private static MessageCodesRepository instance;
        public static MessageCodesRepository Instance
        {
            get
            {
                if (instance == null)
                    instance = new MessageCodesRepository();
                return instance;
            }
        }

        private MessageCodesRepository() { }


        public bool ContainsCode(string code)
        {
            return MessageCodes.ContainsKey(code);
        }
        
        public MessageCode Get(string key)
        {
            return MessageCodes[key];
        }

        internal void Add(string code, MessageCode messageCode)
        {
            MessageCodes.Add(code, messageCode);
        }
    }
}
