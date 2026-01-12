namespace Aruba.Interfaces.Infrastructure.Model.MessageCodes
{
    public static class MessageCodesOperator
    {
        public static MessageCode ERR_OPERATOR_CREATE_CERBERO_LOGIN_FAILED = NewMessageCode("ERR_OPERATOR_CREATE_CERBERO_LOGIN_FAILED", "Error encountered while creating login in Cerbero.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OPERATOR_ENABLE_CERBERO_LOGIN_FAILED = NewMessageCode("ERR_OPERATOR_ENABLE_CERBERO_LOGIN_FAILED", "Error encountered while enabling login in Cerbero.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OPERATOR_DISABLE_CERBERO_LOGIN_FAILED = NewMessageCode("ERR_OPERATOR_DISABLE_CERBERO_LOGIN_FAILED", "Error encountered while disabling login in Cerbero.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_OPERATOR_GENERIC_ERROR = NewMessageCode("ERR_OPERATOR_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_GENERIC_ERROR = NewMessageCode("VLD_OPERATOR_GENERIC_ERROR", "An error occurred. Invalid data. Please check and retry again.", MessageCode.enMessageType.Error);


        public static MessageCode VLD_OPERATOR_INVALID_REQUEST = NewMessageCode("VLD_OPERATOR_INVALID_REQUEST", "Invalid request. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_USER_ALREADY_EXISTS = NewMessageCode("VLD_OPERATOR_USER_ALREADY_EXISTS", "User already exists. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_USER_NOT_EXISTS = NewMessageCode("VLD_OPERATOR_USER_NOT_EXISTS", "Specified user does not exists. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_INVALID_ROLEIDS = NewMessageCode("VLD_OPERATOR_INVALID_ROLEIDS", "Role IDs list is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_MISSING_ROLE = NewMessageCode("VLD_OPERATOR_MISSING_ROLE", "Specified Role does not exists. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_NOT_USERDEFINED_ENTITY = NewMessageCode("VLD_OPERATOR_NOT_USERDEFINED_ENTITY", "Cannot modify non User Defined entities. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_INVALID_OPERATIONIDS = NewMessageCode("VLD_OPERATOR_INVALID_OPERATIONIDS", "OperationIDs parameter contains one or more non numeric IDs. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_MISSING_OPERATION = NewMessageCode("VLD_OPERATOR_MISSING_OPERATION", "One or more OperationIDs are missing on db. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_PERMISSION_ALREADY_EXISTS = NewMessageCode("VLD_OPERATOR_PERMISSION_ALREADY_EXISTS", "There is already a Permission with same Description. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_PERMISSION_NOT_FOUND = NewMessageCode("VLD_OPERATOR_PERMISSION_NOT_FOUND", "Specified Permission does not exists. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_INVALID_PERMISSIONIDS = NewMessageCode("VLD_OPERATOR_INVALID_PERMISSIONIDS", "PermissionIDs parameter contains one or more non numeric IDs. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_MISSING_PERMISSION = NewMessageCode("VLD_OPERATOR_MISSING_PERMISSION", "One or more PermissionIDs are missing on db. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_ROLE_ALREADY_EXISTS = NewMessageCode("VLD_OPERATOR_ROLE_ALREADY_EXISTS", "There is already a Role with same Description. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_ROLE_NOT_FOUND = NewMessageCode("VLD_OPERATOR_ROLE_NOT_FOUND", "Specified Role does not exists. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_INVALID_USER_ID = NewMessageCode("VLD_OPERATOR_INVALID_USER_ID", "User ID is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_INVALID_USERIDS = NewMessageCode("VLD_OPERATOR_INVALID_USERIDS", "UserIDs parameter contains one or more non numeric IDs. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_SUBJECT_ID_NOT_SPECIFIED = NewMessageCode("VLD_OPERATOR_SUBJECT_ID_NOT_SPECIFIED", "Company ID is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_USERNAME_NOT_SPECIFIED = NewMessageCode("VLD_OPERATOR_USERNAME_NOT_SPECIFIED", "Username is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_PASSWORD_NOT_SPECIFIED = NewMessageCode("VLD_OPERATOR_PASSWORD_NOT_SPECIFIED", "Password is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_INVALID_PASSWORD = NewMessageCode("VLD_OPERATOR_INVALID_PASSWORD", "Invalid password. Password must be between 10 and 50 characters and must contain at least one uppercase letter, one lowercase letter, one special character !#$@()+.-:?[]|*_) and one digit. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_SUBJECT_NOT_ALLOWED = NewMessageCode("VLD_OPERATOR_SUBJECT_NOT_ALLOWED", "Specified subject ({0}) is not allowed. Available subjects are {1}. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_USER_STATUS_NOT_ALLOWED = NewMessageCode("VLD_OPERATOR_USER_STATUS_NOT_ALLOWED", "Specified status is not allowed. Current status is {0}. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_UNKNOWN_STATUS = NewMessageCode("VLD_OPERATOR_UNKNOWN_STATUS", "Unknown status. Supported types are Creating (0), Active (1), Inactive (2), Activating (3), Importing (4), Deleted (99). Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_MISSING_ROLES = NewMessageCode("VLD_OPERATOR_MISSING_ROLES", "One or more roles does not exists. Please check and retry again.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_OPERATOR_CANNOT_GET_OPERATOR_SUBJECTS = NewMessageCode("ERR_OPERATOR_CANNOT_GET_OPERATOR_SUBJECTS", "Cannot get operator subjects. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OPERATOR_CANNOT_GET_ROLES = NewMessageCode("ERR_OPERATOR_CANNOT_GET_ROLES", "Cannot get roles. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OPERATOR_CANNOT_GET_PERMISSIONS = NewMessageCode("ERR_OPERATOR_CANNOT_GET_PERMISSIONS", "Cannot get permissions. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OPERATOR_INCONSISTENT_DATA = NewMessageCode("VLD_OPERATOR_INCONSISTENT_DATA", "Inconsistent data on db ArubaCommSys. Please contact a system administrator.", MessageCode.enMessageType.Error);
        
        public static MessageCode ERR_DELETE_TRANSACTION = NewMessageCode("ERR_DELETE_TRANSACTION", "Error in delete transaction.", MessageCode.enMessageType.Error);


        private static MessageCode NewMessageCode(string code, string message, MessageCode.enMessageType messageType)
        {
            var mc = new MessageCode(code, message, messageType);
            MessageCodesRepository.Instance.Add(code, mc);
            return mc;
        }
    }
}
