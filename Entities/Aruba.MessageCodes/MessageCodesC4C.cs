using System.Collections.Generic;

namespace Aruba
{
    public class MessageCodesC4C
    {
        
        public static MessageCode ERR_C4C_GETACCESSTOKEN_FAILED = new MessageCode("ERR_C4C_GETACCESSTOKEN_FAILED", "Error encountered while getting access token.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_C4C_GETACCESSTOKEN_APIREQUESTFAILURE = new MessageCode("ERR_C4C_GETACCESSTOKEN_APIREQUESTFAILURE", "Unable to send request to OAuth service. See details: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_C4C_APIREQUESTFAILURE = new MessageCode("ERR_C4C_APIREQUESTFAILURE", "Unable to send request to C4C service. See Details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_C4C_GETACCESSTOKEN_NULLOREMPTY = new MessageCode("ERR_C4C_GETACCESSTOKEN_NULLOREMPTY", "Access token null or empty", MessageCode.enMessageType.Error);

    }
}
