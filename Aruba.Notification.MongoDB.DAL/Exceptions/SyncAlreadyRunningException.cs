using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Notification.MongoDB.DAL.Exceptions
{
    [Serializable]
    public class SyncAlreadyRunningException : Exception
    {
        public SyncAlreadyRunningException() { }
        public SyncAlreadyRunningException(string message) : base(message) { }
        public SyncAlreadyRunningException(string message, Exception inner) : base(message, inner) { }
        protected SyncAlreadyRunningException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    }
}
