using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudRechargeResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ResultCode { get; set; }

        public CloudRechargeResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
        public CloudRechargeResult(bool success, string message, int resultCode)
        {
            Success = success;
            Message = message;
            ResultCode = resultCode;
        }
    }
}
