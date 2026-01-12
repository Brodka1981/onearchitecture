using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Infrastructure.Model.MessageCodes
{
    public class MessageCodesServiceExpiry
    {
        
        public static MessageCode ERR_SERVICEEXPIRY_GENERIC_ERROR = new MessageCode("ERR_SERVICEEXPIRY_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_INVALID_REQUEST = new MessageCode("VLD_SERVICEEXPIRY_INVALID_REQUEST", "Invalid request. Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_BODY_NULL = new MessageCode("VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_BODY_NULL", "Invalid request, body is null. Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_PRODUCTCODE_NULL = new MessageCode("VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_PRODUCTCODE_NULL", "Invalid delete request, product code is null. Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_LANGUAGECODE_NULL = new MessageCode("VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_LANGUAGECODE_NULL", "Invalid delete request, language code is null. Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_CHANNELTYPE_NULL = new MessageCode("VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_CHANNELTYPE_NULL", "Invalid delete request, channel type is null. Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_RECIPIENTCODE_NULL = new MessageCode("VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_RECIPIENTCODE_NULL", "Invalid delete request, recipient code is null. Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_WINDOWID_NULL = new MessageCode("VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_WINDOWID_NULL", "Invalid delete request, window id is null. Please check and retry again.", MessageCode.enMessageType.Error);


    }
}
