using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesCustomerCommercialContract
    {
        public static MessageCode ERR_CONTRACTS_GET_CONTRACTS_FAILED = new MessageCode("ERR_CONTRACTS_GET_CONTRACTS_FAILED", "Error encountered while getting contracts.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACTS_GET_CONTRACT_FAILED = new MessageCode("ERR_CONTRACTS_GET_CONTRACT_FAILED", "Error encountered while getting contract.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTRACTS_POST_RENEW_CHECK_OWNER = new MessageCode("VLD_CONTRACTS_POST_RENEW_CHECK_OWNER", "Customer isn't owner of renewed contract.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTRACTS_POST_RENEW_NOT_ALLOWED = new MessageCode("VLD_CONTRACTS_POST_RENEW_NOT_ALLOWED", "Renew is not allowed in Customer Area.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CRC_GET_DOCUMENT_FAILED = new MessageCode("ERR_CRC_GET_DOCUMENT_FAILED", "Error encountered while getting contract. StatusCode: {0}, Request: {1}, Response: {2}", MessageCode.enMessageType.Error);
    }
}
