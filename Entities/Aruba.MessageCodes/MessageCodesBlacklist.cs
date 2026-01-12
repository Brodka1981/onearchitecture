
using System.Collections.Generic;
namespace Aruba
{
    public class MessageCodesBlacklist
    {
        public static Dictionary<string, MessageCode> MessageCodes = new Dictionary<string, MessageCode>();

        public static MessageCode ERR_BLACKLIST_GENERIC_ERROR = NewMessageCode("ERR_BLACKLIST_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_GENERIC_ERROR = NewMessageCode("VLD_BLACKLIST_GENERIC_ERROR", "An error occurred. Invalid data. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_INVALID_REQUEST = NewMessageCode("VLD_BLACKLIST_INVALID_REQUEST", "Invalid request. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_ITEM_ALREADY_EXISTS = NewMessageCode("VLD_BLACKLIST_ITEM_ALREADY_EXISTS", "Item already exists. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_ITEM_ID_NOT_SPECIFIED = NewMessageCode("VLD_BLACKLIST_ITEM_ID_NOT_SPECIFIED", "Item ID is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_ITEM_NOT_SPECIFIED = NewMessageCode("VLD_BLACKLIST_ITEM_NOT_SPECIFIED", "Item is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_CREATED_BY_NOT_SPECIFIED = NewMessageCode("VLD_BLACKLIST_CREATED_BY_NOT_SPECIFIED", "CreatedBy is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_DESCRIPTION_NOT_SPECIFIED = NewMessageCode("VLD_BLACKLIST_DESCRIPTION_NOT_SPECIFIED", "Description is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_PHONE_NUMBER = NewMessageCode("VLD_BLACKLIST_PHONE_NUMBER", "Phone number is not properly formatted. Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_BLACKLIST_PHONE_NUMBER_UNKNOWN_PREFIX = NewMessageCode("VLD_BLACKLIST_PHONE_NUMBER_UNKNOWN_PREFIX", "Phone number is not properly formatted. Unknown prefix. Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_BLACKLIST_PHONE_NUMBER_WRONG_PREFIX = NewMessageCode("VLD_BLACKLIST_PHONE_NUMBER_WRONG_PREFIX", "Phone number is not properly formatted. We have detected {0} {1} ({2}). Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_STATUS_NOT_ALLOWED = NewMessageCode("VLD_BLACKLIST_STATUS_NOT_ALLOWED", "Specified status is not allowed. Current status is {0}. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_INVALID_EMAIL = NewMessageCode("VLD_BLACKLIST_INVALID_EMAIL", "Email address is not properly formatted. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_INVALID_IP_ADDRESS = NewMessageCode("VLD_BLACKLIST_INVALID_IP_ADDRESS", "IP address is not properly formatted. Please check and retry again.", MessageCode.enMessageType.Error);
        
        public static MessageCode VLD_BLACKLIST_INVALID_HOST_NAME = NewMessageCode("VLD_BLACKLIST_INVALID_HOST_NAME", "Host name is not properly formatted. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_INVALID_PAGING = NewMessageCode("VLD_BLACKLIST_INVALID_PAGING", "Invalid paging parameters: pageNum must be defined, pageSize must be defined and greater than zero. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_INVALID_SORT_FIELD = NewMessageCode("VLD_BLACKLIST_INVALID_SORT_FIELD", "The specified sort field does not exists. Allowed fields are ItemID, Item and ItemTypeID. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_INVALID_SORT_MODE = NewMessageCode("VLD_BLACKLIST_INVALID_SORT_MODE", "The specified sort mode is not valid. Allowed sort modes are ASC and DESC. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_UNKNOWN_ITEM_TYPE = NewMessageCode("VLD_BLACKLIST_UNKNOWN_ITEM_TYPE", "Unknown item type. Supported types are PhoneNumber (1), EMail (2), IPAddress (3) and Domain (4). Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_UNKNOWN_STATUS = NewMessageCode("VLD_BLACKLIST_UNKNOWN_STATUS", "Unknown status. Supported types are Enabled (1), Disabled (2), Deleted (3). Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_UNKNOWN_ENTRY_TYPE = NewMessageCode("VLD_BLACKLIST_UNKNOWN_ENTRY_TYPE", "Unknown entry type. Supported types are Manual (1), Auto (2). Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_INVALID_PARAMETER = NewMessageCode("VLD_BLACKLIST_INVALID_PARAMETER", "The input parameter is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_INVALID_OPERATION_ID = NewMessageCode("VLD_BLACKLIST_INVALID_OPERATION_ID", "OperationID is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_SERVICE_USER_NOT_SPECIFIED = NewMessageCode("VLD_BLACKLIST_SERVICE_USER_NOT_SPECIFIED", "ServiceUser is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BLACKLIST_INVALID_SERVICE_URL = NewMessageCode("VLD_BLACKLIST_INVALID_URL", "The url from which fetch blacklist items is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_BLACKLIST_OPERATION_ALREADY_RUNNING = NewMessageCode("ERR_BLACKLIST_OPERATION_ALREADY_RUNNING", "The import operation from {0} requested by {1} is already running.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_BLACKLIST_ITEMS_NOT_FOUND = NewMessageCode("ERR_BLACKLIST_ITEMS_NOT_FOUND", "Items not found at {0}.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_BLACKLIST_INVALID_KIND = NewMessageCode("ERR_BLACKLIST_INVALID_KIND", "Blacklist Kind must be either BLACKLIST_CLOUD_INT or BLACKLIST_LOGIN_CLOUD", MessageCode.enMessageType.Error);

        private static MessageCode NewMessageCode(string code, string message, MessageCode.enMessageType messageType)
        {
            var mc = new MessageCode(code, message, messageType);
            MessageCodes.Add(code, mc);
            return mc;
        }
    }
}