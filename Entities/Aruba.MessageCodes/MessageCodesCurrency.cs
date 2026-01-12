using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class MessageCodesCurrency
    {
        public static MessageCode ERR_CURRENCY_GETALL_FAILED = new MessageCode("ERR_CURRENCY_GETALL_FAILED", "Error while getting all currencies", MessageCode.enMessageType.Error);
    }
}
