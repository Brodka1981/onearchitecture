using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesCustomerContracts
    {        
        public static MessageCode ERR_CONTRACTS_GET_CONTRACTSCONSENSUS_FAILED = new MessageCode("ERR_CONTRACTS_GET_CONTRACTSCONSENSUS_FAILED", "Error encountered while getting contract consensus.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACTS_POST_CONTRACTSCONSENSUS_FAILED = new MessageCode("ERR_CONTRACTS_POST_CONTRACTSCONSENSUS_FAILED", "Error encountered while setting contract consensus.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACTS_GET_ACTIVESERVICECOUNT_FAILED = new MessageCode("ERR_CONTRACTS_GET_ACTIVESERVICECOUNT_FAILED", "Error encountered while getting active service count.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_GDPR_GET_PRIVACY_FAILED = new MessageCode("ERR_GET_GDPR_GET_PRIVACY_FAILED", "Error encountered while getting privacy contract.", MessageCode.enMessageType.Error);
    }
}
