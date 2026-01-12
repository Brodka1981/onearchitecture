using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesTuxCare
    {
        public static MessageCode MSG_COST_TOO_HIGH = new MessageCode("MSG_COST_TOO_HIGH", "Cost exceedes TuxCare License Treshold.", MessageCode.enMessageType.Info);
        public static MessageCode MSG_OPERATION_SUCCESS = new MessageCode("MSG_OPERATION_SUCCESS", "Operation was succesful.", MessageCode.enMessageType.Info);
        public static MessageCode MSG_SERVER_INACTIVE = new MessageCode("MSG_SERVER_INACTIVE", "Server {0} is inactive.", MessageCode.enMessageType.Info);
        
        public static MessageCode ERR_OPERATION_GENERIC_ERROR = new MessageCode("ERR_OPERATION_GENERIC_ERROR", "Operation failed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATION_ORDER_ERROR = new MessageCode("ERR_OPERATION_ORDER_ERROR", "Error creating order: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATION_MULTIORDER_ERROR = new MessageCode("ERR_OPERATION_MULTIORDER_ERROR", "Error creating multiorder.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATION_PAYMENT_ERROR = new MessageCode("ERR_OPERATION_PAYMENT_ERROR", "Error paying order: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATION_EVASION_ERROR = new MessageCode("ERR_OPERATION_EVASION_ERROR", "Error evading order: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATION_QUEUE_ERROR = new MessageCode("ERR_OPERATION_QUEUE_ERROR", "Error updating queue: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATION_SERVERSCHEDA_ERROR = new MessageCode("ERR_OPERATION_SERVERSCHEDA_ERROR", "Error deleting license {0} for server: {1}", MessageCode.enMessageType.Error);
    }
}
