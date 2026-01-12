using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDebitUserAccountResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public CloudDebitUserAccountResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }
}
