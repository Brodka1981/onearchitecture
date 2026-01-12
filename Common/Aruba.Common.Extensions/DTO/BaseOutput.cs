using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.DTO
{
    public class BaseOutput
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public MessageCode ErrorCode { get; set; }

    }
}
