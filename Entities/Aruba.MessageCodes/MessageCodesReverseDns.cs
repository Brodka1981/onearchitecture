namespace Aruba
{
    public class MessageCodesReverseDns
    {
        public static MessageCode ERR_REVERSE_DNS_GENERIC_ERROR = new MessageCode("ERR_REVERSE_DNS_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_DNS_IP_EDITING_IN_PROGRESS = new MessageCode("ERR_REVERSE_DNS_IP_EDITING_IN_PROGRESS", "An error occurred. IP address editing already in progress.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_DNS_AMBIGUOUS_RESPONSE = new MessageCode("ERR_REVERSE_DNS_AMBIGUOUS_RESPONSE", "Ambiguous response from Dns Servers.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_DNS_UNABLE_TO_CONNECT = new MessageCode("ERR_REVERSE_DNS_UNABLE_TO_CONNECT", "Unable to establish connection with one or more DNS Servers.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_DNS_MISSING_DOMAIN = new MessageCode("ERR_REVERSE_DNS_MISSING_DOMAIN", "IP class not managed by the DNS server. Please contact the tech support.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_DNS_NOT_EQUALS_TO_SET = new MessageCode("ERR_REVERSE_DNS_NOT_EQUALS_TO_SET", "The Reverse DNS record set is different from that expected.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_DNS_RECORD_IN_ERROR = new MessageCode("ERR_REVERSE_DNS_RECORD_IN_ERROR", "The Reverse DNS record caused an error on server. It will be reset.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_DNS_CHECKING_QUEUE = new MessageCode("ERR_REVERSE_DNS_CHECKING_QUEUE", "Checking Reverse Dns Queue has thrown exceptions. See inner exception.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_GET_REVERSE_DNS_LIST = new MessageCode("ERR_REVERSE_GET_REVERSE_DNS_LIST", "Error encountered while trying to get reverse dns list", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_GET_REVERSE_DNS_DETAIL = new MessageCode("ERR_REVERSE_GET_REVERSE_DNS_DETAIL", "Error encountered while trying to get reverse dns detail", MessageCode.enMessageType.Error);
		public static MessageCode ERR_REVERSE_DNS_SET_REVERSE_DNS = new MessageCode("ERR_REVERSE_DNS_SET_REVERSE_DNS", "Error encountered while trying to set reverse dns for current ip", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REVERSE_DNS_RETRY_SET = new MessageCode("ERR_REVERSE_DNS_RETRY_SET", "Error encountered while trying to set reverse dns. Try again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_REVERSE_DNS_MISSING_IP_ADDRESS = new MessageCode("VLD_REVERSE_DNS_MISSING_IP_ADDRESS", "Invalid input. You must specify at least one IP address. Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_REVERSE_DNS_INVALID_IPV4_ADDRESS = new MessageCode("VLD_REVERSE_DNS_INVALID_IPV4_ADDRESS", "Some IP addresses are not properly formatted or in the IPv6 format (not supported). Please check and retry again.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_REVERSE_DNS_INVALID_HOST_NAME = new MessageCode("VLD_REVERSE_DNS_INVALID_HOST_NAME", "Some Host Names are not valid. Please check and retry again.", MessageCode.enMessageType.Error);
    }
}