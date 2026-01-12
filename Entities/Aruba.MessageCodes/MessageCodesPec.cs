
namespace Aruba
{
    public static class MessageCodesPec
    {
        public static MessageCode ERR_PEC_GET_DOMAIN_CERTIFIABILITY_FAILED = new MessageCode("ERR_PEC_GET_DOMAIN_CERTIFIABILITY_FAILED", "Error encountered while getting domain certifiability.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PEC_GET_PECMAILBOX_AVAILABILITY_FAILED = new MessageCode("ERR_PEC_GET_PECMAILBOX_AVAILABILITY_FAILED", "Error encountered while getting PEC Mailbox availability.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PEC_GET_DOMAINS_FAILED = new MessageCode("ERR_PEC_GET_DOMAINS_FAILED", "Error encountered while getting domains.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_SUBCONSERVATION_GET_SERVICE_DETAILS_FAILED = new MessageCode("ERR_CUSTOMER_SUBCONSERVATION_GET_SERVICE_DETAILS_FAILED", "Error get Sub Conservation service details.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED = new MessageCode("ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED", "Error get Spid service details. Exception message: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_SPID_GET_CGN_LIST_FAILED = new MessageCode("ERR_CUSTOMER_SPID_GET_CGN_LIST_FAILED", "Error get CGN window list", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND = new MessageCode("ERR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND", "No conservation service found for customer", MessageCode.enMessageType.Error);

        public static MessageCode WAR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND = new MessageCode("WAR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND", "No conservation service found for customer", MessageCode.enMessageType.Warning);

        public static MessageCode WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_ALREADY_PRESENT = new MessageCode("WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_ALREADY_PRESENT", "Renew or upgrade order not dispatched already present.", MessageCode.enMessageType.Warning);

        public static MessageCode WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_ALREADY_PRESENT_AND_AUTORENEW_ENABLED = new MessageCode("WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_ALREADY_PRESENT_AND_AUTORENEW_ENABLED", "Renew or upgrade order not dispatched already present and autorenew enebled.", MessageCode.enMessageType.Warning);

        public static MessageCode WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_INVALID_STATUS = new MessageCode("WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_INVALID_STATUS", "Renew or upgrade order not pobbible due to invalid status.", MessageCode.enMessageType.Warning);

        public static MessageCode WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_AUTORENEW_ENABLED = new MessageCode("WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_AUTORENEW_ENABLED", "Renew or upgrade order not pobbible due to auto renew enabled.", MessageCode.enMessageType.Warning);

        public static MessageCode ERR_SPID_ORDER_STATS_NOT_FOUND = new MessageCode("ERR_SPID_ORDER_STATS_NOT_FOUND", "Error while retrieving SPID order statistics", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_IDENTIFICATION_TYPE_STATS_NOT_FOUND = new MessageCode("ERR_SPID_IDENTIFICATION_TYPE_STATS_NOT_FOUND", "Error while retrieving SPID Identification type statistics", MessageCode.enMessageType.Error);
        
        public static MessageCode ERR_SPID_AIDPSTAT_NOT_FOUND = new MessageCode("ERR_SPID_AIDPSTAT_NOT_FOUND", "Error while retrieving SPID Aidp Orders type statistics", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_CONVENTIONS_NOT_FOUND = new MessageCode("ERR_SPID_CONVENTIONS_NOT_FOUND", "Error while retrieving SPID CONVENTIONS", MessageCode.enMessageType.Error);
    }
}
