using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.Model.MessageCodes
{
    public sealed class MessageCodesRepository
    {
        private readonly Dictionary<string, MessageCode> _messageCodes;

        private static MessageCodesRepository instance;
        private static object instanceLock = new Object();

        public static MessageCodesRepository Instance
        {
            get
            {                
                if (instance == null)
                {
                    lock (instanceLock)
                    {
                        if (instance == null)
                        {
                            instance = new MessageCodesRepository();
                            MessageCodes.Initialize();
                        }
                    }
                }                    
                return instance;
            }
        }

        private MessageCodesRepository()
        {
            _messageCodes = new Dictionary<string, MessageCode>();
        }

        public bool ContainsCode(string code)
        {
            return _messageCodes.ContainsKey(code);
        }

        public MessageCode Get(string key)
        {
            return _messageCodes[key];
        }

        internal static MessageCode Add(string code, string message, MessageCode.enMessageType messageType)
        {
            var mc = new MessageCode(code, message, messageType);
            Instance._messageCodes.Add(code, mc);
            return mc;
        }
    }
}
