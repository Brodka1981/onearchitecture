using System.Configuration;

namespace Aruba
{
    public class MessageCodesNotification
    {
        public static MessageCode ERR_NOTIFICATION_GET_FAILED = new MessageCode("ERR_NOTIFICATION_GET_FAILED", "Error encountered while getting notifications.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_NOTIFICATION_PUT_READ_NOTIFICATION_EVENT_FAILED = new MessageCode("ERR_NOTIFICATION_PUT_READ_NOTIFICATION_EVENT_FAILED", "Error encountered while setting notification event as readed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_NOTIFICATION_POST_SEND_NOTIFICATION_EVENT_FAILED = new MessageCode("ERR_NOTIFICATION_POST_SEND_NOTIFICATION_EVENT_FAILED", "Error encountered while sending notification.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_NOTIFICATION_NOTIFICATIONEVENTID_GT_ZERO = new MessageCode("VLD_NOTIFICATION_NOTIFICATIONEVENTID_GT_ZERO", "NotificationEventID should be greater than zero.", MessageCode.enMessageType.Error);

        //public static MessageCode VLD_NOTIFICATION_NOTIFICATIONTYPEID_GT_ZERO = new MessageCode("VLD_NOTIFICATION_NOTIFICATIONTYPEID_GT_ZERO", "NotificationTypeID should be greater than zero.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_NOTIFICATIONTEMPLATE_GET_FAILED = new MessageCode("ERR_NOTIFICATIONTEMPLATE_GET_FAILED", "Error ecountered while getting NotificatioTemplate", MessageCode.enMessageType.Error);
        public static MessageCode ERR_NOTIFICATIONTEMPLATE_WRONG_MAILFORMAT = new MessageCode("ERR_NOTIFICATIONTEMPLATE_WRONG_MAILFORMAT", "Error encountered while getting NotificationTemplate because of wrong MailFormat '{0}' value", MessageCode.enMessageType.Error);

        public static MessageCode ERR_MISSING_MANDATORY_PARAMETERS = new MessageCode("ERR_MISSING_MANDATORY_PARAMETERS", "Some mandatory parameters are missing", MessageCode.enMessageType.Error);

        public static MessageCode ERR_INCORRECT_NUMBER_OF_PARAMETERS = new MessageCode("ERR_ICORRECT_NUMBER_OF_PARAMETERS", "Incorrect number of parameters", MessageCode.enMessageType.Error);

        public static MessageCode ERR_NOTIFICATIONPARAMETERS_NOT_EXIST = new MessageCode("ERR_NOTIFICATIONPARAMETERS_NOT_EXIST", "Notification has no parameters", MessageCode.enMessageType.Error);

        public static MessageCode ERR_NOTIFICATIONID_NOT_EXIST = new MessageCode("ERR_NOTIFICATIONID_NOT_EXIST", "Notification  ID not exists", MessageCode.enMessageType.Error);

        public static MessageCode ERR_POST_NOTIFICATION_EVENT = new MessageCode("ERR_POST_NOTIFICATION_EVENT", "Error in Post Notification Event", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTACT_INVALID_REQUEST_TYPE = new MessageCode("VLD_CONTACT_INVALID_REQUEST_TYPE", "Invalid RequestTypeId provider.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_POST_CONTACT_KO = new MessageCode("ERR_POST_CONTACT_KO", "Error ecountered while sending contact request.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_POST_ASKME_CONTACT_KO = new MessageCode("ERR_POST_ASKME_CONTACT_KO", "Error ecountered while sending contact request to askme.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CONTACT_INVALID_PARAMETERS = new MessageCode("VLD_CONTACT_INVALID_PARAMETERS", "Invalid parameters.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTACT_INVALID_CONTACT = new MessageCode("VLD_CONTACT_INVALID_CONTACT", "Invalid contact parameter, it must be at least 6 characters.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTACT_INVALID_REASON = new MessageCode("VLD_CONTACT_INVALID_REASON", "Invalid reason parameter, it must be at least 11 characters.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTACT_INVALID_EMAIL = new MessageCode("VLD_CONTACT_INVALID_EMAIL", "Invalid email parameter.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTACT_INVALID_PHONE = new MessageCode("VLD_CONTACT_INVALID_PHONE", "Invalid phone parameter.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTACT_INVALID_EMAILFIELDS = new MessageCode("VLD_CONTACT_INVALID_EMAILFIELDS", "Invalid email fields.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_NOT_CONFIGURED_DESTINATION = new MessageCode("ERR_NOT_CONFIGURED_DESTINATION",
            "Not configured destination", MessageCode.enMessageType.Error);

        public static MessageCode ERR_NOTIFICATION_NOT_EXIST = new MessageCode("ERR_NOTIFICATION_NOT_EXIST",
            "Notification not exists", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SENDING_SMS_FAILED = new MessageCode("ERR_SENDING_SMS_FAILED", "Error Sending Sms", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ASKMENOTIFICATION_APPSETTING = new MessageCode("ERR_ASKMENOTIFICATION_APPSETTING", "AppSetting '{0}' is required", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ASKMENOTIFICATION_REQUEST_FAILED = new MessageCode("ERR_ASKMENOTIFICATION_REQUEST_FAILED", "Error during request to ASKME Server", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ASKMEASSIGNMENT_REQUEST_FAILED = new MessageCode("ERR_ASKMEASSIGNMENT_REQUEST_FAILED", "Error during request to ASKME Server", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ASKMEADDCONTACT_REQUEST_FAILED = new MessageCode("ERR_ASKMEADDCONTACT_REQUEST_FAILED", "Error during request to ASKME Server", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ASKMEMESSAGEMISSING = new MessageCode("ERR_ASKMEMESSAGEMISSING", "Error Message Missing {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ASKMECLOSEREQUEST_REQUEST_FAILED = new MessageCode("ERR_ASKMECLOSEREQUEST_REQUEST_FAILED", "Error Closing Request ID: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ABUSE_SET_BLOCKVM_ERROR = new MessageCode("VLD_CLOUD_ABUSE_SET_BLOCKVM_ERROR", "Error Blocking VMID: {0}, AbuseID: {1}, ExtraMsg: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDABUSEERRORTEST = new MessageCode("ERR_CLOUDABUSEERRORTEST", "ERR_CLOUDABUSEERRORTEST ERRORE TEST ABUSI", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CREATE_TICKET_FAILED = new MessageCode("ERR_CREATE_TICKET_FAILED", "Error during creation of ticket", MessageCode.enMessageType.Error);

        public static MessageCode ERR_NV3_AUTHENTICATION_FAILED = new MessageCode("ERR_NV3_AUTHENTICATION_FAILED", "NV3 authentication endpoint return failure", MessageCode.enMessageType.Error);
        public static MessageCode ERR_NV3_REQUEST_ERROR = new MessageCode("ERR_NV3_REQUEST_ERROR", "NV3 request to endpoint '{0}' failed with error: {4}. CorrelationId: {1}, ConversationId: {2}, Request: {3}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_NV3_RESPONSE_ERROR = new MessageCode("ERR_NV3_RESPONSE_ERROR", "NV3 endpoint '{0}' returned status code {4} with error: {6}; CorrelationId: {1}, ConversationId: {2}; Request: {3}; Response: {5}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_NV3_PROCESSING_ERROR = new MessageCode("ERR_NV3_PROCESSING_ERROR", "NV3 processing error: ResultCode: {0}, ResultMessage: {1}", MessageCode.enMessageType.Error);
        public static MessageCode INFO_NV3_RESPONSE = new MessageCode("INFO_NV3_RESPONSE", "NV3 endpoint '{0}' received the data; CorrelationId: {1}, ConversationId: {2}; Request: {3}; Response: {4}", MessageCode.enMessageType.Info);
        public static bool CloudAbuseErrorTest()
        {
            bool RaiseError = false;
            string CloudAbuseErrorTest = ConfigurationManager.AppSettings["CloudAbuseErrorTest"];
            if (!string.IsNullOrEmpty(CloudAbuseErrorTest))
            {
                CloudAbuseErrorTest = CloudAbuseErrorTest.Trim().ToUpper();
                RaiseError = CloudAbuseErrorTest == "1" || CloudAbuseErrorTest == "TRUE";
            }
            return RaiseError;
        }
    }
}