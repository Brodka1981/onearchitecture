namespace Aruba
{
    public class MessageCodesNetworkUsage
    {
        public static MessageCode ERR_NETWORKUSAGE_GETNETWORKUSAGESTATISTICS_FAILED = new MessageCode("ERR_NETWORKUSAGE_GETNETWORKUSAGESTATISTICS_FAILED", "Error encountered while getting network usage statistics.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_NETWORKUSAGE_INVALID_SERVER_ID = new MessageCode("VLD_NETWORKUSAGE_INVALID_SERVER_ID", "Server id must be positive integer.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_NETWORKUSAGE_SERVER_NOT_EXISTS = new MessageCode("VLD_NETWORKUSAGE_SERVER_NOT_EXISTS", "Server not exists.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_NETWORKUSAGE_CURRENT_USER_IS_NOT_SERVER_OWNER = new MessageCode("VLD_NETWORKUSAGE_CURRENT_USER_IS_NOT_SERVER_OWNER", "Server doesn't belong to current user.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_NETWORKUSAGE_INVALID_FROM_DATE = new MessageCode("VLD_NETWORKUSAGE_INVALID_FROM_DATE", "Invalid from date.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_NETWORKUSAGE_INVALID_TO_DATE = new MessageCode("VLD_NETWORKUSAGE_INVALID_TO_DATE", "Invalid to date.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_NETWORKUSAGE_INVALID_FROM_TO_DATES_RANGE = new MessageCode("VLD_NETWORKUSAGE_INVALID_FROM_TO_DATES_RANGE", "To date must be greater than from date.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_NETWORKUSAGE_UNAVAILABLE_FROM_TO_DATES_RANGE = new MessageCode("VLD_NETWORKUSAGE_UNAVAILABLE_FROM_TO_DATES_RANGE", "No data available for selected period.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_NETWORKUSAGE_OBSERVIUM_VALIDATION_ERROR = new MessageCode("VLD_NETWORKUSAGE_OBSERVIUM_VALIDATION_ERROR", "Validation error occured.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_NETWORKUSAGE_INVALID_SWITCH_DATES_RANGE = new MessageCode("VLD_NETWORKUSAGE_INVALID_SWITCH_DATES_RANGE", "Invalid switch dates range.", MessageCode.enMessageType.Error);
    }
}
