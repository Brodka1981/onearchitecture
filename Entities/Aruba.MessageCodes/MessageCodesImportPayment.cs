using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesImportPayment
    {
        public static MessageCode ERR_IMPORTPAYMENT_PROVIDER_NOT_IMPLEMENTED = new MessageCode("ERR_IMPORTPAYMENT_PROVIDER_NOT_IMPLEMENTED", "Provider not implemented.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_IMPORTPAYMENT_PROVIDER_NOT_SPECIFIED = new MessageCode("ERR_IMPORTPAYMENT_PROVIDER_NOT_SPECIFIED", "Provider not specified.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_IMPORTPAYMENT_FILETYPE_NOT_EXIST = new MessageCode("ERR_IMPORTPAYMENT_FILETYPE_NOT_EXIST", "Payment file type not exist.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_IMPORTPAYMENT_GENERIC_ERROR = new MessageCode("ERR_IMPORTPAYMENT_GENERIC_ERROR", "An error occour parsing file.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_IMPORTPAYMENT_FILEREQUIRED_ERROR = new MessageCode("ERR_IMPORTPAYMENT_FILEREQUIRED_ERROR", "A valid payment file ID is required.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_IMPORTPAYMENT_CONTENTEMPTY_ERROR = new MessageCode("ERR_IMPORTPAYMENT_CONTENTEMPTY_ERROR", "Content file is empty.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_IMPORTPAYMENT_COMPANYPAYMENTTYPE_NOT_EXIST = new MessageCode("ERR_IMPORTPAYMENT_COMPANYPAYMENTTYPE_NOT_EXIST", "CompanyPaymentType not exist.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_IMPORTPAYMENT_INVALIDFORMAT_ERROR = new MessageCode("ERR_IMPORTPAYMENT_INVALIDFORMAT_ERROR", "Content file is in wrong format.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_IMPORTPAYMENT_ORDERNOTUNIQUE_ERROR = new MessageCode("ERR_IMPORTPAYMENT_ORDERNOTUNIQUE_ERROR", "Order must be unique.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_IMPORTPAYMENT_INVALID_DATA = new MessageCode("VLD_IMPORTPAYMENT_INVALID_DATA", "Invalid data in row '{0}'.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PAYMENTFILE_DATA_REQUIRED = new MessageCode("VLD_PAYMENTFILE_DATA_REQUIRED", "Valid payment file data is required.", MessageCode.enMessageType.Error);


        //public static MessageCode ERR_NOTIFICATION_GET_FAILED = new MessageCode("ERR_NOTIFICATION_GET_FAILED", "Error encountered while getting notifications.", MessageCode.enMessageType.Error);
        //public static MessageCode ERR_NOTIFICATION_PUT_READ_NOTIFICATION_EVENT_FAILED = new MessageCode("ERR_NOTIFICATION_PUT_READ_NOTIFICATION_EVENT_FAILED", "Error encountered while setting notification event as readed.", MessageCode.enMessageType.Error);

        //public static MessageCode VLD_NOTIFICATION_NOTIFICATIONEVENTID_GT_ZERO = new MessageCode("VLD_NOTIFICATION_NOTIFICATIONEVENTID_GT_ZERO", "NotificationEventID should be greater than zero.", MessageCode.enMessageType.Error);

        //public static MessageCode ERR_NOTIFICATIONTEMPLATE_GET_FAILED = new MessageCode("ERR_NOTIFICATIONTEMPLATE_GET_FAILED", "Error ecountered while getting NotificatioTemplate", MessageCode.enMessageType.Error);
        //public static MessageCode ERR_NOTIFICATIONTEMPLATE_WRONG_MAILFORMAT = new MessageCode("ERR_NOTIFICATIONTEMPLATE_WRONG_MAILFORMAT", "Error encountered while getting NotificationTemplate because of wrong MailFormat '{0}' value", MessageCode.enMessageType.Error);

        //public static MessageCode ERR_MISSING_MANDATORY_PARAMETERS = new MessageCode("ERR_MISSING_MANDATORY_PARAMETERS", "Some mandatory parameters are missing", MessageCode.enMessageType.Error);

        //public static MessageCode ERR_INCORRECT_NUMBER_OF_PARAMETERS = new MessageCode("ERR_ICORRECT_NUMBER_OF_PARAMETERS", "Incorrect number of parameters", MessageCode.enMessageType.Error);
        
        //public static MessageCode ERR_NOTIFICATIONPARAMETERS_NOT_EXIST = new MessageCode("ERR_NOTIFICATIONPARAMETERS_NOT_EXIST", "Notification has no parameters", MessageCode.enMessageType.Error);

        //public static MessageCode ERR_NOTIFICATIONID_NOT_EXIST = new MessageCode("ERR_NOTIFICATIONID_NOT_EXIST", "Notification  ID not exists", MessageCode.enMessageType.Error);

        //public static MessageCode ERR_POST_NOTIFICATION_EVENT = new MessageCode("ERR_NOTIFICATIONID_NOT_EXIST", "Error in Post Notification Event", MessageCode.enMessageType.Error);
    }
}
