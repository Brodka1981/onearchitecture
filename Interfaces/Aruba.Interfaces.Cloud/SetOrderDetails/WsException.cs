using System;

namespace Aruba.Interfaces.Cloud.SetOrderDetails
{
    public class WsException : Exception
    {
        public int Code { get; set; }

        public WsException(int code, string msg)
            : base(msg)
        {
            Code = code;
        }
    }
}
