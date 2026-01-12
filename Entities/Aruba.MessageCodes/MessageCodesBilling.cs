using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class MessageCodesBilling
    {
        public static MessageCode ERR_BILLING_PROVIDER_INSERT_ORDER = new MessageCode("ERR_BILLING_PROVIDER_INSERT_ORDER", "Error during call billing provider insert order", MessageCode.enMessageType.Error);
        public static MessageCode ERR_BILLING_PROVIDER_INSERT_ORDER_PAYMENT = new MessageCode("ERR_BILLING_INSERT_ORDER_PAYMENT", "Error during call billing provider insert order payment", MessageCode.enMessageType.Error);

        public static MessageCode ERR_BILLING_RAISE_INSERT_ORDER = new MessageCode("ERR_BILLING_RAISE_INSERT_ORDER", "Error during raise billing  insert order event", MessageCode.enMessageType.Error);
        public static MessageCode ERR_BILLING_RAISE_INSERT_ORDER_PAYMENT = new MessageCode("ERR_BILLING_RAISE_INSERT_ORDER_PAYMENT", "Error during raise billing  insert order payment event", MessageCode.enMessageType.Error);
    }
}
