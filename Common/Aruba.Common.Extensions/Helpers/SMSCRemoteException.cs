using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.Helpers
{
    public class SMSCRemoteException : Exception
    {
        private int code;
        public SMSCRemoteException(int code, string message) : base(message)
        {
            this.code = code;
        }
        public int ErrorCode
        {
            get
            {
                return this.code;
            }
        }
    }
}