using System.Collections.Generic;

namespace Aruba.Interfaces.Infrastructure.Model.MessageCodes
{
    public class MessageCodesPermission
    {
        public static MessageCode ERR_PERMISSION_GENERIC_ERROR = NewMessageCode("ERR_PERMISSION_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_GENERIC_ERROR = NewMessageCode("VLD_PERMISSION_GENERIC_ERROR", "An error occurred. Invalid data. Please check and retry again.", MessageCode.enMessageType.Error);


        public static MessageCode VLD_PERMISSION_INVALID_REQUEST = NewMessageCode("VLD_PERMISSION_INVALID_REQUEST", "Invalid request. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_INVALID_PERMISSION_ID = NewMessageCode("VLD_PERMISSION_INVALID_PERMISSION_ID", "Permission ID is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_INVALID_OPERATION_ID = NewMessageCode("VLD_PERMISSION_INVALID_OPERATION_ID", "Operation ID is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_INVALID_ROLE_ID = NewMessageCode("VLD_PERMISSION_INVALID_ROLE_ID", "Role ID is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_OPERATION_ID_NOT_SPECIFIED = NewMessageCode("VLD_PERMISSION_OPERATION_ID_NOT_SPECIFIED", "Operation ID is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_PERMISSION_ID_NOT_SPECIFIED = NewMessageCode("VLD_PERMISSION_PERMISSION_ID_NOT_SPECIFIED", "Permission ID is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_ROLE_ID_NOT_SPECIFIED = NewMessageCode("VLD_PERMISSION_ROLE_ID_NOT_SPECIFIED", "Role ID is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_DESCRIPTION_NOT_SPECIFIED = NewMessageCode("VLD_PERMISSION_DESCRIPTION_NOT_SPECIFIED", "Description is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_PERMISSIONS_NOT_SPECIFIED = NewMessageCode("VLD_PERMISSION_PERMISSION_PERMISSIONS_NOT_SPECIFIED", "Permissions list is not specified or is empty. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_OPERATIONS_NOT_SPECIFIED = NewMessageCode("VLD_PERMISSION_PERMISSION_OPERATIONS_NOT_SPECIFIED", "Operations list is not specified or is empty. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_INVALID_OPERATIONIDS = NewMessageCode("VLD_PERMISSION_INVALID_OPERATIONIDS", "OperationIDs parameter contains one or more non numeric IDs. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_MISSING_OPERATION = NewMessageCode("VLD_PERMISSION_MISSING_OPERATION", "One or more OperationIDs are missing on db. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_ALREADY_EXISTS = NewMessageCode("VLD_PERMISSION_ALREADY_EXISTS", "There is already a Permission with same Description. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_PERMISSION_NOT_FOUND = NewMessageCode("VLD_PERMISSION_PERMISSION_NOT_FOUND", "Specified Permission does not exists. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_OPERATION_NOT_FOUND = NewMessageCode("VLD_PERMISSION_OPERATION_NOT_FOUND", "Specified Operation does not exists. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_INVALID_PERMISSIONIDS = NewMessageCode("VLD_PERMISSION_INVALID_PERMISSIONIDS", "PermissionIDs parameter contains one or more non numeric IDs. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_MISSING_PERMISSION = NewMessageCode("VLD_PERMISSION_MISSING_PERMISSION", "One or more PermissionIDs are missing on db. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_ROLE_ALREADY_EXISTS = NewMessageCode("VLD_PERMISSION_ROLE_ALREADY_EXISTS", "There is already a Role with same Description. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PERMISSION_ROLE_NOT_FOUND = NewMessageCode("VLD_PERMISSION_ROLE_NOT_FOUND", "Specified Role does not exists. Please check and retry again.", MessageCode.enMessageType.Error);

        private static MessageCode NewMessageCode(string code, string message, MessageCode.enMessageType messageType)
        {
            var mc = new MessageCode(code, message, messageType);
            MessageCodesRepository.Instance.Add(code, mc);
            return mc;
        }
    }
}
