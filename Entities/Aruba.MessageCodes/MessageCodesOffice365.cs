
namespace Aruba
{
    public static class MessageCodesOffice365
    {

        public static MessageCode ERR_AUTHENTICATION365_GENERIC_KO = new MessageCode("ERR_AUTHENTICATION365_GENERIC_KO", "Generic Error in authentication link", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION365_GUID_NOT_FOUND_KO = new MessageCode("ERR_AUTHENTICATION365_GUID_NOT_FOUND_KO", "Error in get authentication link, guid not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION365_LINK_USED_KO = new MessageCode("ERR_AUTHENTICATION365_LINK_USED_KO", "Error in get authentication link, link already used", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION365_LINK_EXPIRED_KO = new MessageCode("ERR_AUTHENTICATION365_LINK_EXPIRED_KO", "Error in get authentication link, link expired", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION365_LINK_NOT_VALID_KO = new MessageCode("ERR_AUTHENTICATION365_LINK_NOT_VALID_KO", "Error in get authentication link, link not more valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION365_SERVICE_NOT_FOUND_KO = new MessageCode("ERR_AUTHENTICATION365_SERVICE_NOT_FOUND_KO", "Error loginId or serviceId not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION365_CANNOT_CREATE_CERBERO_PASSWORD_KO = new MessageCode("ERR_AUTHENTICATION365_CANNOT_CREATE_PASSWORD_KO", "Error Canot Create Password Cerbero", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION365_CANNOT_FOUND_CERBERO_PASSWORD_KO = new MessageCode("ERR_AUTHENTICATION365_CANNOT_FOUND_CERBERO_PASSWORD_KO", "Error Canot Found Password Cerbero", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION365_NOT_IN_APPROVAL_KO = new MessageCode("ERR_AUTHENTICATION365_NOT_IN_APPROVAL_KO", "Error Not in approval", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION365_TENANT_NOT_THE_SAME_KO = new MessageCode("ERR_AUTHENTICATION365_TENANT_REFRESH_NOT_THE_SAME_KO", "Error Tenant in accessToken not the same of guid", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OFFICE365_CREATE_SERVICE_DATA_REQUIRED = new MessageCode("VLD_OFFICE365_CREATE_SERVICE_DATA_REQUIRED", "Valid Office 365 Create data required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_DOMAIN_NAMES_DATA_REQUIRED = new MessageCode("VLD_OFFICE365_DOMAIN_NAMES_DATA_REQUIRED", "Valid Office 365 Domain Names data required",MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_SERVICE_NOT_FOUND = new MessageCode("VLD_OFFICE365_SERVICE_NOT_FOUND", "Office 365 Service not found.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_CANNOT_ACTIVATE_SAME_DOMAIN_NAME_AND_CLASS_OF_SERVICE = new MessageCode("VLD_OFFICE365_CANNOT_ACTIVATE_SAME_DOMAIN_NAME_AND_CLASS_OF_SERVICE", "Cannot activate two services with same Primary domain name and Class of Service", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_SAVEORDER_DATA_REQUIRED = new MessageCode("VLD_OFFICE365_SAVEORDER_DATA_REQUIRED", "Valid Office 365 data required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_SAVEORDER_DATA_INVALID = new MessageCode("VLD_OFFICE365_SAVEORDER_DATA_INVALID", "Valid Office 365 data required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_SAVEORDER_DATA_DOMAIN_TAKEN = new MessageCode("VLD_OFFICE365_SAVEORDER_DATA_DOMAIN_TAKEN", "Office 365 domain taken", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_SAVEORDER_DATA_DOMAIN_NOT_EXISTS = new MessageCode("VLD_OFFICE365_SAVEORDER_DATA_DOMAIN_NOT_EXISTS", "Office 365 domain not exists", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_SAVEORDER_DATA_DOMAIN_LOGIN_NOT_MATCH = new MessageCode("VLD_OFFICE365_SAVEORDER_DATA_DOMAIN_LOGIN_NOT_MATCH", "The Login does not own the specified domain", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME = new MessageCode("VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME", "Error encountered while trying to use Office365Username. Wrong Office365Username: {0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_WRONG_OFFICE365_DOMAINTYPE = new MessageCode("VLD_OFFICE365_WRONG_OFFICE365_DOMAINTYPE", "Error encountered while trying to use Office365DomainType. Wrong Office365DomainType: {0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OFFICE365_WRONG_ARUBA_LOGIN = new MessageCode("VLD_OFFICE365ORDER_WRONG_ARUBA_LOGIN", "Error encountered while trying to use Aruba Login. Wrong or Empty Aruba Login: '{0}'", MessageCode.enMessageType.Error);

        public static MessageCode VLD_OFFICE365_PROCESS_OFFICE365_ORDERS_DATA_REQUIRED = new MessageCode("VLD_OFFICE365_PROCESS_OFFICE365_ORDERS_DATA_REQUIRED", "Valid process Office 365 orders data required", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_OFFICE365_SERVICE_FAILED = new MessageCode("ERR_CREATE_OFFICE365_SERVICE_FAILED", "Error encountered while trying to create Office 365 service.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CHANGE_OFFICE365_SERVICE_STATUS_FAILED = new MessageCode("ERR_CHANGE_OFFICE365_SERVICE_STATUS_FAILED", "Error encountered while trying to change Office 365 service status. {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CHANGE_OFFICE365_SERVICE_STATUS_GRANTPROCESSING_FAILED = new MessageCode("ERR_CHANGE_OFFICE365_SERVICE_STATUS_GRANTPROCESSING_FAILED", "Error encountered while trying to change Office 365 service status: service processing cannot be granted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CHANGE_OFFICE365_SERVICE_ACTIVATION_SEND_EMAIL_FAILED = new MessageCode("ERR_CHANGE_OFFICE365_SERVICE_ACTIVATION_SEND_EMAIL_FAILED", "Error encountered while trying to send Office 365 service activation mail. {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365_PROCESS_ORDER_FAILED = new MessageCode("ERR_OFFICE365_PROCESS_ORDER_FAILED", "Error encountered while trying to process Office 365 order.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365_PROCESS_ORDER_NOT_FOUND_FAILED = new MessageCode("ERR_OFFICE365_PROCESS_ORDER_NOT_FOUND_FAILED", "Order 'ID:{0}' not found.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365_PROCESS_ORDER_NEGATIVE_DURATION_FAILED = new MessageCode("ERR_OFFICE365_PROCESS_ORDER_NEGATIVE_DURATION_FAILED", "Duration must be > 0.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365_PROCESS_ORDER_NEGATIVE_QUANTITY_FAILED = new MessageCode("ERR_OFFICE365_PROCESS_ORDER_NEGATIVE_QUANTITY_FAILED", "Quantity must be > 0.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_OFFICE365_SERVICE_DUPLICATED = new MessageCode("ERR_CREATE_OFFICE365_SERVICE_DUPLICATED", "A Service with same primary domain name and same Article ID already exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365_NO_MICROSOFT_ID_FOUND = new MessageCode("ERR_OFFICE365_NO_MICROSOFT_ID_FOUND", "Error encountered while trying to retrieve Microsoft Office 365 Service: ID not found", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CHANGE_OFFICE365_SERVICE_NOTE_FAILED = new MessageCode("ERR_CHANGE_OFFICE365_SERVICE_NOTE_FAILED", "Error encountered while trying to change Office 365 service note.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CHANGE_OFFICE365_DOMAIN_NAMES_FAILED = new MessageCode("ERR_CHANGE_OFFICE365_DOMAIN_NAMES_FAILED", "Error encountered while trying to change Office 365 domain names.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SYNC_OFFICE365_DATA_FAILED = new MessageCode("ERR_SYNC_OFFICE365_DATA_FAILED", "Error encountered while trying to sync Office 365 provisioning data. {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_AVAILABLE_DOMAINS_FAILED = new MessageCode("ERR_GET_OFFICE365_AVAILABLE_DOMAINS_FAILED", "Error encountered while trying to get office 365 available domains.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_DOMAINS_FAILED = new MessageCode("ERR_GET_OFFICE365_DOMAINS_FAILED", "Error encountered while trying to get office 365 domains.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_NOTES = new MessageCode("ERR_GET_OFFICE365_NOTES", "Error encountered while trying to get office 365 notes.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_UNPROVISIONED_ACTIVATION = new MessageCode("ERR_GET_OFFICE365_UNPROVISIONED_ACTIVATION", "Error encountered while trying to get office365 unprovisioned activations.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_UNPROVISIONED_UPGRADE = new MessageCode("ERR_GET_OFFICE365_UNPROVISIONED_UPGRADE", "Error encountered while trying to get office365 unprovisioned upgrade.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_AUTORENEW_INFO = new MessageCode("ERR_GET_OFFICE365_AUTORENEW_INFO", "Error encountered while trying to get office 365 auto renew info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_AUTORENEW_INFO_DETAILS = new MessageCode("ERR_GET_OFFICE365_AUTORENEW_INFO_DETAILS", "Error encountered while trying to get office 365 auto renew info details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_DOMAIN_NAME_AVAILABILIY = new MessageCode("ERR_GET_OFFICE365_DOMAIN_NAME_AVAILABILIY", "Error encountered while trying to get office 365 domain name availability.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365DOMAIN_BELONGSTOARUBA = new MessageCode("ERR_GET_OFFICE365DOMAIN_BELONGSTOARUBA", "Error encountered while trying to check if domain belongs to Aruba.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365DOMAIN_GETDOMAINBELONGSTOLOGIN = new MessageCode("ERR_GET_OFFICE365DOMAIN_GETDOMAINBELONGSTOLOGIN", "Error encountered while trying to get domain/login match.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365_REMIND_AUTORENEW = new MessageCode("ERR_OFFICE365_REMIND_AUTORENEW", "Error encountered while trying to send Office365 autorenew reminder.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365_REMIND_EXPIRATION = new MessageCode("ERR_OFFICE365_REMIND_EXPIRATION", "Error encountered while trying to send Office365 expiration reminder.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365_REMIND_SUSPENSION = new MessageCode("ERR_OFFICE365_REMIND_SUSPENSION", "Error encountered while trying to send Office365 suspension reminder.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365_REMIND_UNPAIDORDER = new MessageCode("ERR_OFFICE365_REMIND_UNPAIDORDER", "Error encountered while trying to send Office365 unpaid order reminder.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_OFFICE365_STATISTICS_FAILED = new MessageCode("ERR_GET_OFFICE365_STATISTICS_FAILED", "Error encountered while trying to get office 365 statistics.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_OFFICE365_SERVICE_FAILED = new MessageCode("ERR_GET_OFFICE365_SERVICE_FAILED", "Error encountered while trying to get office 365 service.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_SERVICE_BY_STATUS_FAILED = new MessageCode("ERR_GET_OFFICE365_SERVICE_BY_STATUS_FAILED", "Error encountered while trying to get office 365 service by status.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_SERVICE_BY_ID_FAILED = new MessageCode("ERR_GET_OFFICE365_SERVICE_BY_ID_FAILED", "Error encountered while trying to get office 365 service by id.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_ORDERS_BY_SERVICEID_FAILED = new MessageCode("ERR_GET_OFFICE365_ORDERS_BY_SERVICEID_FAILED", "Error encountered while trying to get office 365 orders by service id.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_SERVICE_BY_ID_FAILED_NOT_FORUSER = new MessageCode("ERR_GET_OFFICE365_SERVICE_BY_ID_FAILED_NOT_FORUSER", "ServiceId for differentr user.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_UNPROCESSED_ORDERS = new MessageCode("ERR_GET_OFFICE365_UNPROCESSED_ORDERS", "Error encountered while trying to get office 365 unprocessed orders.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PROCESS_OFFICE365_ORDER_BAD_ARTICLE_ID = new MessageCode("ERR_PROCESS_OFFICE365_ORDER_BAD_ARTICLE_ID", "Bad ArticleID in order", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SET_OFFICE365_DELETED = new MessageCode("ERR_SET_OFFICE365_DELETED", "Error encountered while trying to set office 365 service as deleted.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_OFFICE365_ADMIN_USER = new MessageCode("ERR_GET_OFFICE365_ADMIN_USER", "Error encountered while trying to get office 365 admin user for Service ID: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_ADMIN_PASSWORD = new MessageCode("ERR_GET_OFFICE365_ADMIN_PASSWORD", "Error encountered while trying to get office 365 admin password for Service ID: {0}.", MessageCode.enMessageType.Error);


        //Order Error Codes
        public static MessageCode ERR_OFFICE365ORDER_SAVEORDER_FAILED = new MessageCode("ERR_OFFICE365ORDER_SAVEORDER_FAILED", "Error encountered while trying to save order for office 365", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_PRODUCT_NOT_MAPPED = new MessageCode("ERR_OFFICE365ORDER_PRODUCT_NOT_MAPPED", "Error encountered while trying to save order for office 365 because the product {0} is not mapped", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_PRODUCT_NOT_IN_CATEGORY = new MessageCode("ERR_OFFICE365ORDER_PRODUCT_NOT_IN_CATEGORY", "Error encountered while trying to save order for office 365 because the product {0} is not in Office365 Category", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_GET_LOGIN = new MessageCode("ERR_OFFICE365ORDER_GET_LOGIN", "Error encountered while trying to get login of the user {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_INSERT_OFFICE365_DETAIL = new MessageCode("ERR_OFFICE365ORDER_INSERT_OFFICE365_DETAIL", "Error encountered while trying to insert detail for Office 365 - Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_INSERT_ORDER = new MessageCode("ERR_OFFICE365ORDER_INSERT_ORDER", "Error encountered while trying to insert Order record in technorail for Office 365 - Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_INSERT_ITEM = new MessageCode("ERR_OFFICE365ORDER_INSERT_ITEM", "Error encountered while trying to insert Item record in technorail for Office 365 - Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_INSERT_VOUCHER_ITEM = new MessageCode("ERR_OFFICE365ORDER_INSERT_VOUCHER_ITEM", "Error encountered while trying to insert Voucher Item record in technorail for Office 365 - Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_WRONG_VOUCHER_CODE = new MessageCode("ERR_OFFICE365ORDER_WRONG_VOUCHER_CODE", "Error encountered while trying to use Voucher. Wrong Voucher Code: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_WRONG_OFFICE365_USERNAME = new MessageCode("ERR_OFFICE365ORDER_WRONG_OFFICE365_USERNAME", "Error encountered while trying to use Office365Username. Wrong Office365Username: {0}", MessageCode.enMessageType.Error);


        public static MessageCode ERR_OFFICE365ORDER_SEND_MAIL = new MessageCode("ERR_OFFICE365ORDER_SEND_MAIL", "Error encountered while trying to send email for Office 365 order", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_GETLICENSES_FAILED = new MessageCode("ERR_GET_OFFICE365_GETLICENSES_FAILED", "Error encountered while trying to fetch Office 365 licenses", MessageCode.enMessageType.Error);


        public static MessageCode ERR_GET_OFFICE365_GETLICENSEDETAILS_FAILED = new MessageCode("ERR_GET_OFFICE365_GETLICENSEDETAILS_FAILED", "Error encountered while trying to fetch Office 365 license details", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_OFFICE365_LICENSES_RENEW_POSSIBILITY_FAILED = new MessageCode("ERR_GET_OFFICE365_LICENSES_RENEW_POSSIBILITY_FAILED", "Error encountered while trying to check if user has unpaid order", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365ORDER_VLD_PROVISIONING_PARAMETER_NOT_FOUND = new MessageCode("ERR_OFFICE365ORDER_VLD_PROVISIONING_PARAMETER_NOT_FOUND", "Validation error Office 365 parameter '{0}' not found or empty", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365ORDER_NO_ITEM_INSERTED = new MessageCode("ERR_OFFICE365ORDER_NO_ITEM_INSERTED", "Error encountered while trying to save order for office 365 because any items was interted. Order aborted", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_SERVICE_NOT_ACTIVE = new MessageCode("ERR_OFFICE365ORDER_SERVICE_NOT_ACTIVE", "Error encountered while trying to save order for office 365 because the service {0} is not active. Renew not possible. Order aborted", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365ORDER_SERVICE_DEACTIVATED = new MessageCode("ERR_OFFICE365ORDER_SERVICE_DEACTIVATED", "Error encountered while trying to save order for office 365 because the service {0} is in deactivated state. Renew not possible. Order aborted", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365ORDER_RENEW_NOT_ALLOWED = new MessageCode("ERR_OFFICE365ORDER_RENEW_NOT_ALLOWED", "Error encountered while trying to renew service because it has other order in state to pay or in evasion. Renew not possible. Order aborted", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365_AUTORENEW_FAILED = new MessageCode("ERR_OFFICE365_AUTORENEW_FAILED", "Error encountered while trying create Office365 automatic renewals.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365ORDER_PRINCIPAL_ARTICLEID_NOT_FOUND = new MessageCode("ERR_OFFICE365ORDER_PRINCIPAL_ARTICLEID_NOT_FOUND", "Error encountered while trying to get Pricipal article Id for Office365. Order aborted", MessageCode.enMessageType.Error);


        public static MessageCode ERR_CANCEL_OFFICE365_ORDERS_FAILED = new MessageCode("ERR_CANCEL_OFFICE365_ORDERS_FAILED", "Error encountered while trying to cancel Office365 Orders aborted", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365_SERVICE_NOTFOUND = new MessageCode("ERR_OFFICE365_SERVICE_NOTFOUND", "ServiceID {0} not found", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365_ITEMORDER_NOTFOUND = new MessageCode("ERR_OFFICE365_ITEMORDER_NOTFOUND", "Order ItemID {0} not found", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CREATE_OFFICE365_DNS_FAILED = new MessageCode("ERR_CREATE_OFFICE365_DNS_FAILED", "Error encountered while trying to create Office 365 dns.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_OFFICE365_DNS_CGI_NULL_FAILED = new MessageCode("ERR_CREATE_OFFICE365_DNS_CGI_NULL_FAILED", "Error encountered while trying to create Office 365 dns, cgi url not found.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_OFFICE365_DNS_CGI_FAILED = new MessageCode("ERR_CREATE_OFFICE365_DNS_CGI_FAILED", "Error encountered while trying to create Office 365, Dns CGI at Url: {0} has returned KO: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_OFFICE365_DNS_CGI_ERROR = new MessageCode("ERR_CREATE_OFFICE365_DNS_CGI_ERROR", "Error encountered while trying to create Office 365, Dns CGI at Url: {0} has throw and Exception with Message: {1}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CHANGE_DOMAIN_PASSWORD_DATA_REQUIRED = new MessageCode("VLD_CHANGE_DOMAIN_PASSWORD_DATA_REQUIRED", "Valid domain data required", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PUT_SERVICE_DOMAIN_DATA_REQUIRED = new MessageCode("VLD_PUT_SERVICE_DOMAIN_DATA_REQUIRED", "Valid domain data required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PUT_SERVICE_DOMAIN_WRONG_DOMAIN_ID = new MessageCode("VLD_PUT_SERVICE_DOMAIN_WRONG_DOMAIN_ID", "The Login does not own the specified domain", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PUT_SERVICE_DOMAIN_SERVICE_HAS_DOMAIN_ASSIGNED = new MessageCode("VLD_PUT_SERVICE_DOMAIN_SERVICE_HAS_DOMAIN_ASSIGNED", "Service has domain name set", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PUT_SERVICE_DOMAIN_DOMAIN_NAME_EXISTS = new MessageCode("VLD_PUT_SERVICE_DOMAIN_DOMAIN_NAME_EXISTS", "Domain name exists in other service", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PUT_SERVICE_DOMAIN_DOMAIN_IS_NOT_REGISTERED = new MessageCode("VLD_PUT_SERVICE_DOMAIN_DOMAIN_IS_NOT_REGISTERED", "Domain is not registered", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PUT_SERVICE_DOMAIN_FAILED = new MessageCode("ERR_PUT_SERVICE_DOMAIN_FAILED", "Error encountered while trying to save office365 domain", MessageCode.enMessageType.Error);
        public static MessageCode ERR_IS_DOMAIN_USE_EXTERNAL_DNS_FAILED = new MessageCode("ERR_IS_DOMAIN_USE_EXTERNAL_DNS_FAILED", "Error encountered while trying check domain's dns", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CHANGE_OFFICE365_SERVICES_NOTFOUND_DOMAIN_VARIANT = new MessageCode("ERR_CHANGE_OFFICE365_SERVICES_NOTFOUND_DOMAIN_VARIANT", "Unknown domain variant found", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365_CONTRACT_NOT_SIGNED = new MessageCode("ERR_OFFICE365_CONTRACT_NOT_SIGNED", "Error contract with code {0} is mandatoty and not signed", MessageCode.enMessageType.Error);

        public static MessageCode ERR_QUADRATURE_OFFICE365_FAILED = new MessageCode("ERR_QUADRATURE_OFFICE365_FAILED", "Error encountered while trying to create Quadrature", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365_BACKUPDNS_MISSINGDOMAIN = new MessageCode("ERR_OFFICE365_BACKUPDNS_MISSINGDOMAIN", "Error encountered while Backup DNS. Domain '{0}' not found .", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OFFICE365MIGRATION_DISABLEAUTORECHARGE_FAILED = new MessageCode("ERR_OFFICE365MIGRATION_DISABLEAUTORECHARGE_FAILED", "Error encountered while disable autorecharge after migration.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OFFICE365MIGRATION_DISABLEAUTORECHARGE_PROCESSINGINCOMPLETE = new MessageCode("ERR_OFFICE365MIGRATION_DISABLEAUTORECHARGE_PROCESSINGINCOMPLETE", "One (or more) of the processings failed due to an error. Check Result for more details.", MessageCode.enMessageType.Error);
    }
}
