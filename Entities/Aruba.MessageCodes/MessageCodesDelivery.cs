namespace Aruba
{
    public class MessageCodesDelivery
    {
        public static MessageCode VLD_DELIVERY_SERVICENOTE_GENERIC_INVALIDREQUEST = new MessageCode("VLD_DELIVERY_SERVICENOTE_GENERIC_INVALIDREQUEST", "Passed request is not valid.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DELIVERY_SERVICENOTE_COMMON_SERVICENOTSPECIFIED = new MessageCode("VLD_DELIVERY_SERVICENOTE_COMMON_SERVICENOTSPECIFIED", "No service specified.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DELIVERY_SERVICENOTE_COMMON_SERVICENOTEXIST = new MessageCode("VLD_DELIVERY_SERVICENOTE_COMMON_SERVICENOTEXIST", "Service does not exist.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DELIVERY_SERVICENOTE_NOTES_CONTENTNOTSPECIFIED = new MessageCode("VLD_DELIVERY_SERVICENOTE_NOTES_CONTENTNOTSPECIFIED", "No service note content specified.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DELIVERY_SERVICENOTE_NOTES_GETNOTESEXCEPTION = new MessageCode("ERR_DELIVERY_SERVICENOTE_NOTES_GETNOTESEXCEPTION", "Error encountered while getting service notes.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DELIVERY_SERVICENOTE_NOTES_INSERTIONEXCEPTION = new MessageCode("ERR_DELIVERY_SERVICENOTE_NOTES_INSERTIONEXCEPTION", "Error encountered while inserting service note.", MessageCode.enMessageType.Error);
    }
}