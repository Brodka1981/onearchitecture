using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesServices
    {
        public static MessageCode ERR_SERVICES_GETEXPIRINGSERVICES_FAILED = new MessageCode("ERR_SERVICES_GETEXPIRINGSERVICES_FAILED", "Error encountered while getting expiring services.", MessageCode.enMessageType.Error);
    }
}
