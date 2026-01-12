using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Common
{
    public class CheckOwnerDataResponse
    {
        public bool Success { get; set; }
        public MessageCode MessageCode {get; set; }
        public string ExceptionMessage { get; set; }
    }
}
