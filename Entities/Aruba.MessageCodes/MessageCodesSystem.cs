namespace Aruba
{
    public static class MessageCodesSystem
    {
        public static MessageCode ERR_SYS = new MessageCode("ERR_SYS", "System error.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SYS_WEBAPI = new MessageCode("ERR_SYS_WEBAPI", "System webapi error: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SYS_SERVER_TEMPORAL_PROBLEM = new MessageCode("ERR_SYS_SERVER_TEMPORAL_PROBLEM", "Server is unable to process your request at the moment. Please try again later.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SYS_WEBAPI_CLIENT = new MessageCode("ERR_SYS_WEBAPI_CLIENT", "An error occurred in our server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SYS_WEBAPI_CLIENT_TIMEOUT = new MessageCode("ERR_SYS_WEBAPI_CLIENT_TIMEOUT", "Timeout occurred in our server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SYS_MSGBROKER_SERVER = new MessageCode("ERR_SYS_MSGBROKER_SERVER", "An error occured in our server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SYS_MSGBROKER_CLIENT = new MessageCode("ERR_SYS_MSGBROKER_CLIENT", "An error occured in our server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SYS_MSGBROKER_CLIENT_RESPONSE_TIMEOUT = new MessageCode("ERR_SYS_MSGBROKER_CLIENT_RESPONSE_TIMEOUT", "An error occured in our server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SYS_MSGBROKER_CLIENT_RESPONSE_TIMEOUT_ABORTED = new MessageCode("ERR_SYS_MSGBROKER_CLIENT_RESPONSE_TIMEOUT_ABORTED", "An error occured in our server.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SYS_SENDEVENT = new MessageCode("ERR_SYS_SENDEVENT", "An error occured in our server sending event.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_SYS_WEBAPI_VALIDATION_FAILED = new MessageCode("VLD_SYS_WEBAPI_VALIDATION_FAILED", "Validation failed.", MessageCode.enMessageType.Error);
    }
}
