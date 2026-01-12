namespace Aruba
{
    public class MessageCodesHousing
    {
        public static MessageCode ERR_HOUSING_GETHOUSINGSERVERS_FAILED = new MessageCode("ERR_HOUSING_GETHOUSINGSERVERS_FAILED", "Error encountered while getting housing servers.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_HOUSING_GETHOUSINGDETAIL_FAILED = new MessageCode("ERR_HOUSING_GETHOUSINGDETAIL_FAILED", "Error encountered while getting housing server detail.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_HOUSING_GETHOUSINGDETAIL_INACTIVE = new MessageCode("ERR_HOUSING_GETHOUSINGDETAIL_INACTIVE", "The requested housing server is not active or does not exist: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_FAILED = new MessageCode("ERR_REBOOT_SERVER_FAILED", "Error encountered while rebooting server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_NOT_BELONGS_TO_CUSTOMER = new MessageCode("ERR_REBOOT_SERVER_NOT_BELONGS_TO_CUSTOMER", "Server do not belongs to the customer.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_IS_MANAGED = new MessageCode("ERR_REBOOT_SERVER_IS_MANAGED", "Managed Server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_IS_WEBMATIX = new MessageCode("ERR_REBOOT_SERVER_IS_WEBMATIX", "WebMatrix Server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_IS_OFFLINE = new MessageCode("ERR_REBOOT_SERVER_IS_OFFLINE", "Offline Server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_IS_REBOOTING = new MessageCode("ERR_REBOOT_SERVER_IS_REBOOTING", "Server is already rebooting.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_SERVICE_EXPIRED = new MessageCode("ERR_REBOOT_SERVER_SERVICE_EXPIRED", "Expired server cannot be rebooted.", MessageCode.enMessageType.Error);
    }
}