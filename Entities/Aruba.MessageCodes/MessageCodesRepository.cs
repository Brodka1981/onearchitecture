using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesRepository<T>
    {
        private static Dictionary<string, T> MessageCodes = new Dictionary<string, T>();

        private static MessageCodesRepository<T> instance;
        public static MessageCodesRepository<T> Instance
        {
            get
            {
                if (instance == null)
                    instance = new MessageCodesRepository<T>();
                return instance;
            }
        }

        private MessageCodesRepository() { }


        public bool ContainsCode(string code)
        {
            return MessageCodes.ContainsKey(code);
        }

        public T Get(string key)
        {
            return MessageCodes[key];
        }

        //internal void Add(string code, T messageCode)
        //{
        //    MessageCodes.Add(code, messageCode);
        //}

        internal static T Add(string code, T messageCode)
        {
            MessageCodes.Add(code, messageCode);
            return messageCode;
        }
    }

    public static class MessageCodesRepositoryUtility
    {
        public static MessageCode AddToRepository(this MessageCode messageCode)
        {
            if (messageCode != null && !MessageCodesRepository<MessageCode>.Instance.ContainsCode(messageCode.Code))
            {
                MessageCodesRepository<MessageCode>.Add(messageCode.Code, messageCode);
            }

            return messageCode;
        }

        public static MessageCode AddToRepository(this MessageCode messageCode, IDictionary<string, MessageCode> repository)
        {
            if (messageCode != null && repository != null && !repository.ContainsKey(messageCode.Code))
            {
                repository.Add(messageCode.Code, messageCode);
            }

            return messageCode;
        }
    }
}
