namespace Aruba
{
    public class MessageCodesDedicatedServer
    {
        public static MessageCode ERR_DEDICATEDSERVER_GETDEDICATEDSERVERS_FAILED = new MessageCode("ERR_DEDICATEDSERVER_GETDEDICATEDSERVERS_FAILED", "Error encountered while getting dedicated servers.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DEDICATEDSERVER_GETSERVERDETAIL_FAILED = new MessageCode("ERR_DEDICATEDSERVER_GETSERVERDETAIL_FAILED", "Error encountered while getting server detail.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DEDICATEDSERVER_GETSERVERDETAIL_INACTIVE = new MessageCode("ERR_DEDICATEDSERVER_GETSERVERDETAIL_INACTIVE", "The requested server is not active or does not exist: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DEDICATEDSERVER_GET_SERVER_RENEW_INFO = new MessageCode("ERR_DEDICATEDSERVER_GET_SERVER_RENEW_INFO", "Error during get renew info", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DEDICATEDSERVER_GET_CUSTOMER_STATE_INFO = new MessageCode("ERR_DEDICATEDSERVER_GET_CUSTOMER_STATE_INFO", "Error during get customer state", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_FAILED = new MessageCode("ERR_REBOOT_SERVER_FAILED", "Error encountered while rebooting server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_NOT_BELONGS_TO_CUSTOMER = new MessageCode("ERR_REBOOT_SERVER_NOT_BELONGS_TO_CUSTOMER", "Server do not belongs to the customer.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_IS_MANAGED = new MessageCode("ERR_REBOOT_SERVER_IS_MANAGED", "Managed Server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_IS_WEBMATIX = new MessageCode("ERR_REBOOT_SERVER_IS_WEBMATIX", "WebMatrix Server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_IS_OFFLINE = new MessageCode("ERR_REBOOT_SERVER_IS_OFFLINE", "Offline Server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_IS_REBOOTING = new MessageCode("ERR_REBOOT_SERVER_IS_REBOOTING", "Server is already rebooting.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REBOOT_SERVER_SERVICE_EXPIRED = new MessageCode("ERR_REBOOT_SERVER_SERVICE_EXPIRED", "Expired server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DC_SERVICES_IS_RENEWABLE_KO = new MessageCode("ERR_DC_SERVICES_IS_RENEWABLE_KO", "Cannot get renewable info.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DC_SERVICES_IS_RENEWABLE_INVALID_SERVER = new MessageCode("VLD_DC_SERVICES_IS_RENEWABLE_INVALID_SERVER", "Server or group don't exists.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DC_SERVICES_IS_RENEWABLE_SERVER_INACTIVE = new MessageCode("VLD_DC_SERVICES_IS_RENEWABLE_SERVER_INACTIVE", "Server or group is inactive.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DC_SERVICES_IS_RENEWABLE_SERVER_INGROUP = new MessageCode("VLD_DC_SERVICES_IS_RENEWABLE_SERVER_INGROUP", "Server belongs to Group.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DC_SERVICES_IS_RENEWABLE_SERVER_UNPAID_ORDERS = new MessageCode("VLD_DC_SERVICES_IS_RENEWABLE_SERVER_UNPAID_ORDERS", "Server has unpaid orders.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DCSERVICE_AUTORENEW_DISABLED_OR_NOT_EXISTS = new MessageCode("ERR_DCSERVICE_AUTORENEW_DISABLED_OR_NOT_EXISTS", "Dedicated Server id:{0} has disabled or not exists AutoRenew system", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSERVICE_AUTORENEW_BLOCKED = new MessageCode("ERR_DCSERVICE_AUTORENEW_BLOCKED", "Dedicated Server id:{0} has blocked AutoRenew system", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSERVICE_AUTORENEW_VALIDATION_CBA_FAILED = new MessageCode("ERR_DCSERVICE_AUTORENEW_VALIDATION_CBA_FAILED", "CBA validation failed[OrderId:{0}, DedicatedServerId:{1}, Error:{2}]", MessageCode.enMessageType.Error);
        public static MessageCode SET_DCSERVICE_AUTORENEW_SERVICETYPE_NOT_ASSIGNED = new MessageCode("SET_DCSERVICE_AUTORENEW_SERVICETYPE_NOT_ASSIGNED", "SetAutorenew Failed, ServiceType not assigned", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSERVICE_AUTORENEW_SERVICE_NOTFOUND = new MessageCode("ERR_DCSERVICE_AUTORENEW_SERVICE_NOTFOUND", "AutoRenew Failed, ServiceType={0} ServiceId={1} not found or not active", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSERVICE_AUTORENEW_MAPPING_ERROR = new MessageCode("ERR_DCSERVICE_AUTORENEW_MAPPING_ERROR", "AutoRenew Failed, ServiceType={0} ServiceId={1} error in mapping: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSERVICE_AUTORENEW_ORDER_JUST_PAID = new MessageCode("ERR_DCSERVICE_AUTORENEW_ORDER_JUST_PAID", "AutoRenew Failed, ServiceType={0} ServiceId={1} error in mapping: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSERVICE_AUTORENEW_GENERIC_ERROR = new MessageCode("ERR_DCSERVICE_AUTORENEW_GENERIC_ERROR", "AutoRenew Failed, ServiceType={0} ServiceId={1} error: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSERVICE_AUTORENEW_USER_NOT_FOUND = new MessageCode("ERR_DCSERVICE_AUTORENEW_USER_NOT_FOUND", "AutoRenew Failed, User Not Found for LoginId:{0}", MessageCode.enMessageType.Error);
        public static MessageCode SET_DCSERVICE_AUTORENEW_OWNERINFO_NOTFOUND = new MessageCode("SET_DCSERVICE_AUTORENEW_OWNERINFO_NOTFOUND", "Set AutoRenew Failed, OwnerInfo not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSERVICE_CANCELORDER = new MessageCode("ERR_DCSERVICE_CANCELORDER", "Error when trying to canel order {0}: {1}", MessageCode.enMessageType.Error);

    }
}