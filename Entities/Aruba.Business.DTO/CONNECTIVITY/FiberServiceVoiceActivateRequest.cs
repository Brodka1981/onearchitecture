using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FiberServiceVoiceActivateRequest
    {
        public int ServiceId { get; set; }
        public string OperatorName { get; set; }
    }
}
