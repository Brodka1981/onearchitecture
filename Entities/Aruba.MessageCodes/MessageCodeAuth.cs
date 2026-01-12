namespace Aruba
{
    public static class MessageCodeAuth
    {
        public static MessageCode AUTH_LOGIN_KO = new MessageCode("AUTH-LOGIN-KO", "Authentication error", MessageCode.enMessageType.Error);
        public static MessageCode AUTH_LOGIN_KO_ACCOUNT_SUSPENDED = new MessageCode("AUTH_LOGIN_KO_ACCOUNT_SUSPENDED", "Authentication error, account suspended", MessageCode.enMessageType.Error);
        public static MessageCode AUTH_TOKEN_KO = new MessageCode("AUTH_TOKEN_KO", "Authentication error, invalid token", MessageCode.enMessageType.Error);
        public static MessageCode AUTH_FORBIDDEN = new MessageCode("AUTH_FORBIDDEN", "Authorization error, insufficient permissions", MessageCode.enMessageType.Error);
        public static MessageCode ACCESS_FORBIDDEN = new MessageCode("ACCESS_FORBIDDEN", "Access error, insufficient permissions", MessageCode.enMessageType.Error);

        public static MessageCode VLD_AUTH_USER_AUTH_DATA_REQUIRED = new MessageCode("VLD_AUTH_USER_AUTH_DATA_REQUIRED", "User authentication data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_AUTH_USER_CREDENTIALS_REQUIRED = new MessageCode("VLD_AUTH_USER_CREDENTIALS_REQUIRED", "User credentials are required.", MessageCode.enMessageType.Error);
    }
}
