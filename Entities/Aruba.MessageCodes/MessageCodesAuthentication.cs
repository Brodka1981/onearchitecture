namespace Aruba
{
    public static class MessageCodesAuthentication
    {
        public static MessageCode ERR_AUTHENTICATION_PASSWORD_RESET_DETAILS_FETCH_FAILED = new MessageCode("ERR_AUTHENTICATION_PASSWORD_RESET_DETAILS_FETCH_FAILED", "Error encountered while retrieving password reset details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION_PASSWORD_CHANGE_DETAILS_FETCH_FAILED = new MessageCode("ERR_AUTHENTICATION_PASSWORD_CHANGE_DETAILS_FETCH_FAILED", "Error encountered while retrieving password change details.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_AUTHENTICATION_LOGIN_KO = new MessageCode("ERR_AUTHENTICATION_LOGIN_KO", "Authentication error", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION_RECAPTCHA_KO = new MessageCode("ERR_AUTHENTICATION_RECAPTCHA_KO", "Error in google recaptcha", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION_IDANAGRAFICA_AND_CUSTOMERID_MISMATCH = new MessageCode("ERR_AUTHENTICATION_IDANAGRAFICA_AND_CUSTOMERID_MISMATCH", "Error encountered while validate password reset detail. IdAnagrafica and CustomerID are mismatched", MessageCode.enMessageType.Error);

        public static MessageCode ERR_AUTHENTICATION_RESET_PASSWORD_FAILED = new MessageCode("ERR_AUTHENTICATION_RESET_PASSWORD_FAILED", "Error encountered while trying to reset password.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION_CHANGE_PASSWORD_FAILED = new MessageCode("ERR_AUTHENTICATION_CHANGE_PASSWORD_FAILED", "Error encountered while trying to change password.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_AUTHENTICATION_PASSWORD_CHANGE_DETAILS_REQUIRED = new MessageCode("VLD_AUTHENTICATION_PASSWORD_CHANGE_DETAILS_REQUIRED", "Password change details is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_AUTHENTICATION_PASSWORD_RESET_DETAILS_REQUIRED = new MessageCode("VLD_AUTHENTICATION_PASSWORD_RESET_DETAILS_REQUIRED", "Password reset details is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_AUTHENTICATION_CUSTOMERID_GT_ZERO = new MessageCode("VLD_AUTHENTICATION_CUSTOMERID_GT_ZERO", "CustomerID should be greater than zero.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_AUTHENTICATION_CHANGE_PASSWORD_SHOULD_DIFFER = new MessageCode("VLD_AUTHENTICATION_CHANGE_PASSWORD_SHOULD_DIFFER", "New password should be different than old password.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_AUTHENTICATION_USERNAME_NOT_PROVIDED = new MessageCode("VLD_AUTHENTICATION_USERNAME_NOT_PROVIDED", "UserName is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_AUTHENTICATION_PASSWORD_RESET_REQUEST_NOT_VALID = new MessageCode("VLD_AUTHENTICATION_PASSWORD_RESET_REQUEST_NOT_VALID", "Password reset request token is not valid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_AUTHENTICATION_TOKEN_NOT_PROVIDED = new MessageCode("VLD_AUTHENTICATION_TOKEN_NOT_PROVIDED", "Request Token is required.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_AUTHENTICATION_PASSWORD_REQUEST_ALREADY_IN_PROGRESS = new MessageCode("VLD_AUTHENTICATION_PASSWORD_REQUEST_ALREADY_IN_PROGRESS", "Password change fails because there is already a password change operation in progress or has been made recently (last 24 hours). Please try again later or if the problem persists, contact your technical riferinento.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_AUTHENTICATION_USERNAME_NOT_MATCH = new MessageCode("ERR_AUTHENTICATION_USERNAME_NOT_MATCH", "The caller username and password reset token username does not match.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_AUTHENTICATION_CHANGE_PWD_INVALID_PASSWORD_FORMAT = new MessageCode("ERR_AUTHENTICATION_CHANGE_PWD_INVALID_PASSWORD_FORMAT", "Change Password Failed because password format is invalid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION_CHANGE_PWD_INVALID_TOKEN = new MessageCode("ERR_AUTHENTICATION_CHANGE_PWD_INVALID_TOKEN", "Change Password Failed because token is invalid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION_CHANGE_PWD_SAME_OLD_PWD = new MessageCode("ERR_AUTHENTICATION_CHANGE_PWD_SAME_OLD_PWD", "Change Password Failed because password is the same of the old", MessageCode.enMessageType.Error);
        
    }
}