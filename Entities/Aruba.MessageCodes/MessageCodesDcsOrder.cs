using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesDcsOrder
    {
        public static MessageCode ERR_DCSERVICEORDER_SAVEORDER_PAR_NOT_VALID = new MessageCode("ERR_DCSERVICEORDER_SAVEORDER_PAR_NOT_VALID", "Input parameters are not valid.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DCSORDER_SAVEORDER_CUST_NOT_VALID = new MessageCode("ERR_DCSORDER_SAVEORDER_CUST_NOT_VALID", "CustomerID is not valid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSORDER_SAVEORDER_FAILED = new MessageCode("ERR_DCSORDER_SAVEORDER_FAILED", "An error was occured during saving order.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSORDER_SAVEORDER_INSSRV_FAILED = new MessageCode("ERR_DCSORDER_SAVEORDER_INSSRV_FAILED", "An error was occured during insert server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSORDER_SAVEORDER_GET_LOGIN = new MessageCode("ERR_DCSORDER_SAVEORDER_GET_LOGIN", "An error was occured during insert server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSORDER_SAVEORDER_GET_CST_DATA = new MessageCode("ERR_DCSORDER_SAVEORDER_GET_CST_DATA", "An error occurred during get customer data", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSORDER_SAVEORDER_GET_ITEMS_DATA = new MessageCode("ERR_DCSORDER_SAVEORDER_GET_ITEMS_DATA", "An error occurred during get order items data", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DCSORDER_SEND_MAIL_FAILED = new MessageCode("ERR_DCSORDER_SEND_MAIL_FAILED", "An error was occured sending the EMail.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSORDER_SEND_MAIL_ATTACHMENT_NOTFOUND = new MessageCode("ERR_DCSORDER_SEND_MAIL_ATTACHMENT_NOTFOUND", "Error sending email: cannot find attachment", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DCSORDER_SEND_MAIL_PAR_NOT_VALID = new MessageCode("VLD_DCSORDER_SEND_MAIL_PAR_NOT_VALID", "The input parameter is non valid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSORDER_MAIL_CREATE_FOLDER = new MessageCode("ERR_DCSORDER_MAIL_CREATE_FOLDER", "Unable to create puiblic\anag folder.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DCSORDER_MAIL_PSTPYMFORM_NOT_CREATED = new MessageCode("ERR_DCSORDER_MAIL_PSTPYMFORM_NOT_CREATED", "An error was occurred creating the postal payment form.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_DCSORDER_CUSTOM_CATALOG_RULE_RAM_FAILED = new MessageCode("VLD_DCSORDER_CUSTOM_CATALOG_RULE_RAM_FAILED", "Custom RAM catalog rule validation failed for ProductCode: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DCSORDER_CUSTOM_CATALOG_RULE_HDD_FAILED = new MessageCode("VLD_DCSORDER_CUSTOM_CATALOG_RULE_HDD_FAILED", "Custom HDD catalog rule validation failed with ErrorCode: {0}.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_DCSORDER_LOCKED_ADDONS = new MessageCode("VLD_DCSORDER_LOCKED_ADDONS", "Locked addons cannot be removed or modified.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DCSORDER_GETORDERS_FAILED = new MessageCode("ERR_DCSORDER_GETORDERS_FAILED", "Error encountered while getting orders.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DCSORDER_SERVICETYPEID_NOT_PROVIDED_OR_INVALID = new MessageCode("ERR_DCSORDER_SERVICETYPEID_NOT_PROVIDED_OR_INVALID", "ServiceTypeID parameter was not provided or has invalid value while placing renewal order.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DCSORDER_GETSERVERDETAILS_INACTIVE = new MessageCode("ERR_DCSORDER_GETSERVERDETAILS_INACTIVE", "The requested server is not active or does not exist: {0}, serviceType: {1}.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_ORDER_OFFICE365_RENEW_FAILED = new MessageCode("ERR_ORDER_OFFICE365_RENEW_FAILED", "Error while fetching orders to renew", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_OFFICE365_MISSING_EXPIRATIONDATE = new MessageCode("ERR_ORDER_OFFICE365_MISSING_EXPIRATIONDATE", "LastDateAllCompleteExecution is miissing.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_AUTORENEW_SET_TICKET_FAILED = new MessageCode("ERR_ORDER_OFFICE365_SET_TICKET_FAILED", "Error while set ticket", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDBACKUP_PROVISIONING = new MessageCode("ERR_CLOUDBACKUP_PROVISIONING", "Error while provisioning Cloud Backup", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDBACKUP_CHECKAVAILABLESPACE = new MessageCode("ERR_CLOUDBACKUP_CHECKAVAILABLESPACE", "Error while check available space in Cloud Backup", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUDDCS_SAVEORDER_BUNDLE = new MessageCode("ERR_CLOUDDCS_SAVEORDER_BUNDLE", "Bundle Code not found", MessageCode.enMessageType.Error);
    }
}
