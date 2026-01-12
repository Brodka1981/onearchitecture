using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesVpsServer
    {
        public static MessageCode ERR_VPS_SERVER_GETSERVERS = new MessageCode("ERR_VPS_SERVER_GETSERVERS", "Error encountered while getting data.", MessageCode.enMessageType.Error);
    }
}
