namespace Aruba
{
    public class MessageCodesESecurity
    {
        public static MessageCode ERR_ORDER_INVALID_ANAGRAPHIC = new MessageCode("ERR_ORDER_INVALID_ANAGRAPHIC", "Invalid Customer type : '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_PRINCIPALARTICLEID_MAPPING_NOT_FOUND = new MessageCode("ERR_SUBCONS_PRINCIPALARTICLEID_MAPPING_NOT_FOUND", "Error while trying to get mapping of principal article for category '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_ARTICLEID_MAPPING_NOT_FOUND = new MessageCode("ERR_SUBCONS_ARTICLEID_MAPPING_NOT_FOUND", "Error while trying to get mapping of article for productCode '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_BUNDLE_NOT_FOUND = new MessageCode("ERR_SUBCONS_BUNDLE_NOT_FOUND", "Error while trying to get bundle for articleId={0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_INSERT_ORDER = new MessageCode("ERR_SUBCONS_INSERT_ORDER", "Error while trying to insert order with message='{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_INSERT_ITEM = new MessageCode("ERR_SUBCONS_INSERT_ITEM", "Error while trying to insert item with message='{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_INSERT_ORDERED_PACKAGE = new MessageCode("ERR_SUBCONS_INSERT_ORDERED_PACKAGE", "Error while trying to insert ordered package with message='{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_PRINCIPALARTICLEID_MAPPING_NOT_FOUND = new MessageCode("ERR_SPID_PRINCIPALARTICLEID_MAPPING_NOT_FOUND", "Error while trying to get mapping of principal article for category '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_INSERT_ORDER = new MessageCode("ERR_SPID_INSERT_ORDER", "Error while trying to insert order with message='{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_INSERT_ITEM = new MessageCode("ERR_SPID_INSERT_ITEM", "Error while trying to insert item with message='{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_INSERT_SPIDORDINI = new MessageCode("ERR_SPID_INSERT_SPIDORDINI", "Error while trying to insert row in SpidOrdini table with message='{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_MISSING_SHIPMENT_INFO_FOR_OTP = new MessageCode("ERR_SPID_MISSING_SHIPMENT_INFO_FOR_OTP ", "SpidOrder.ShipmentDetail is null for an order with a spid otp product.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_INSERT_SHIPMENT_INFORMATIONS_FAILED = new MessageCode("ERR_SPID_INSERT_SHIPMENT_INFORMATIONS_FAILED ", "Error while trying to insert shipment informations; Error details:'{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMERID_NOT_FOUND = new MessageCode("ERR_CUSTOMERID_NOT_FOUND", "CustomerId: {0} not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMERID_NOT_VALID = new MessageCode("ERR_CUSTOMERID_NOT_VALID", "CustomerId: {0} not valid. Not equals to logged user.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_BODY_NULL = new MessageCode("ERR_ORDER_BODY_NULL", "ESecurity Order body is null", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_MULTIPLE_NOT_ALLOWED = new MessageCode("ERR_ORDER_MULTIPLE_NOT_ALLOWED", "MultiOrder product is not allowed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_INDIVIDUAL_CANT_BUY_SUBCONS = new MessageCode("ERR_SUBCONS_INDIVIDUAL_CANT_BUY_SUBCONS", "SubConservation service can't be buyed by individual", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_SERVICE_ALREADY_PRESENT = new MessageCode("ERR_SUBCONS_SERVICE_ALREADY_PRESENT", "SubConservation service can be buyed only one time by customer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_SERVICE_NOT_PRESENT = new MessageCode("ERR_SUBCONS_SERVICE_NOT_PRESENT", "SubConservation service can be renewed or upgraded only if present.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_SERVICE_NOT_VALID = new MessageCode("ERR_SUBCONS_SERVICE_NOT_VALID", "SubConservation service id is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_AUTORENEW_FAILED = new MessageCode("ERR_SUBCONS_AUTORENEW_FAILED", "Error encountered while trying create SubConservation automatic renewals.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONSERVATION_RENEW_ALREADY_PRESENT = new MessageCode("ERR_SUBCONSERVATION_RENEW_ALREADY_PRESENT", "SubConservation service can be renewed or upgraded only if all of previous orders are dispatched.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONSERVATION_INCONSISTENT_DATA = new MessageCode("ERR_SUBCONSERVATION_INCONSISTENT_DATA", "Inconsistent data in subconservation order object.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_INDIVIDUAL_CANT_BUY_LEGAL_BUNDLE = new MessageCode("ERR_SPID_INDIVIDUAL_CANT_BUY_LEGAL_BUNDLE", "Spid individual service can be buyed only by individual customer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_INDIVIDUAL_LEGAL_NOT_ENABLED = new MessageCode("ERR_SPID_INDIVIDUAL_LEGAL_NOT_ENABLED", "Spid individual service can be buyed only by individual customer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_LEGAL_CANT_BUY_LEGAL_BUNDLE = new MessageCode("ERR_SPID_LEGAL_CANT_BUY_LEGAL_BUNDLE", "Spid legal service can be buyed only by legal customer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_CANT_BUY_OUTSIDE_ITALY = new MessageCode("ERR_SPID_CANT_BUY_OUTSIDE_ITALY", "Spid can be buyed outside Italy", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_ALREADY_PRESENT = new MessageCode("ERR_SPID_SERVICE_ALREADY_PRESENT", "Spid service can be buyed only one time by customer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_IDENTITY_ALREADY_ASSOCIATED_WITH_TAX_CODE = new MessageCode("ERR_SPID_IDENTITY_ALREADY_ASSOCIATED_WITH_TAX_CODE", "An identity of this type is already associated with the taxpayer identification number.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_PROFESSIONAL_ALREADY_PRESENT = new MessageCode("ERR_SPID_SERVICE_PROFESSIONAL_ALREADY_PRESENT", "Spid service professional can be buyed only one time by customer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_UNDERAGE_NOPREREQUISITES = new MessageCode("ERR_SPID_SERVICE_UNDERAGE_NOPREREQUISITES", "Spid service underage requires having either SPID Personal or Professional", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_UNDERAGE_NOPREREQUISITES_DELETED = new MessageCode("ERR_SPID_SERVICE_UNDERAGE_NOPREREQUISITES_DELETED", "Spid service underage requires having either SPID Personal or Professional actives", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_UNDERAGE_ALREADY_PRESENT = new MessageCode("ERR_SPID_SERVICE_UNDERAGE_ALREADY_PRESENT", "Spid service already exists for the required sub account", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_UNDERAGE_MISSING_SUBACCOUNT = new MessageCode("ERR_SPID_SERVICE_UNDERAGE_MISSING_SUBACCOUNT", "Sub account data is mandatory for SPID UNDERAGE", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_UNDERAGE_NOT_UNDERAGE = new MessageCode("ERR_SPID_SERVICE_UNDERAGE_NOT_UNDERAGE", "Sub account fiscal code not refers to underage person", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_UNDERAGE_FISCALCODE_ERROR = new MessageCode("ERR_SPID_SERVICE_UNDERAGE_FISCALCODE_ERROR", "Sub account fiscal is not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_LEGAL_ALREADY_PRESENT = new MessageCode("ERR_SPID_SERVICE_LEGAL_ALREADY_PRESENT", "Spid service legal can be buyed only one time by customer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_ALREADY_PRESENT_RETRY = new MessageCode("ERR_SPID_SERVICE_ALREADY_PRESENT_RETRY", "Spid service is already partially imported. Import finalized.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_TO_UPSELLING_NOT_VALID = new MessageCode("ERR_SPID_SERVICE_TO_UPSELLING_NOT_VALID", "Spid service id {0} can be upselled by customer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_IDENTIFICATIONTYPE_ALREADY_PRESENT = new MessageCode("ERR_SPID_IDENTIFICATIONTYPE_ALREADY_PRESENT", "Spid service id {0} have already the '{1}' identification type", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_MISSING_SHIPPING_COST_FOR_OTP = new MessageCode("ERR_SPID_MISSING_SHIPPING_COST_FOR_OTP", "Shipping Costs required for physic Otps", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_OTP_QUANTITY_NOT_VALID = new MessageCode("ERR_SPID_OTP_QUANTITY_NOT_VALID", "Spid otp quantity not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_RENEW_LOCKING_CONDITION = new MessageCode("ERR_SPID_RENEW_LOCKING_CONDITION", "Unable to save renew order. Order {0} is waiting to be processed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_AUTORENEW_FAILED = new MessageCode("ERR_SPID_AUTORENEW_FAILED", "Error encountered while trying create Spid automatic renewals.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_CONVENTION_NOT_FOUND = new MessageCode("ERR_SPID_CONVENTION_NOT_FOUND", "The specified convention is invalid or not available.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_INVALID_FISCALCODE = new MessageCode("ERR_SPID_INVALID_FISCALCODE", "The specified FISCALCODE is invalid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_UNPROCESSED_SERVICES = new MessageCode("ERR_SPID_UNPROCESSED_SERVICES", "There are services that have not yet been processed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_PROCESSING_FAILED = new MessageCode("ERR_ORDER_PROCESSING_FAILED", "An error occurred while processing E-Security Service Orders.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_ORDER_PROVISIONING_FAILED = new MessageCode("ERR_SPID_ORDER_PROVISIONING_FAILED", "An error occurred while provisioning a SPID Service.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_ORDER_NOT_FOUND = new MessageCode("ERR_SPID_ORDER_NOT_FOUND", "SPID Order not found.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_PARENT_SERVICE_NOT_FOUND = new MessageCode("ERR_SPID_PARENT_SERVICE_NOT_FOUND", "SPID Parent Service not found.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_IDENTITYID_NOT_FOUND = new MessageCode("ERR_SPID_IDENTITYID_NOT_FOUND", "Cannot resolve the SPID Identity ID for the service {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_IDENTITYSERVICES_NOT_FOUND = new MessageCode("ERR_SPID_IDENTITYSERVICES_NOT_FOUND", "SPID Identity service not found for the SPID Identity ID {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_PROVISIONING_ERROR = new MessageCode("ERR_SPID_PROVISIONING_ERROR", "An error occurred while calling provisioning service. Error message: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_RENEW_ORDER_IDENTITY_TYPE_ERROR = new MessageCode("ERR_SPID_RENEW_ORDER_IDENTITY_TYPE_ERROR", "SPID Identity type not enabled for order. SPID Identity Type: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_RENEW_ORDER_NULL_INPUT_DATA = new MessageCode("ERR_SPID_RENEW_ORDER_NULL_INPUT_DATA", "Input data are null.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_RENEW_ORDER_INPUT_DATA_NULL_OR_EMPTY_SPIDIDENTITYID = new MessageCode("ERR_SPID_RENEW_ORDER_INPUT_DATA_NULL_OR_EMPTY_SPIDIDENTITYID", "SPID Identity ID is null or empty.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_RENEW_ORDER_INPUT_DATA_INVALID_IDENTITYID = new MessageCode("ERR_SPID_RENEW_ORDER_INPUT_DATA_INVALID_IDENTITYID", "Invalid IdentityId. IdentityId: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_RENEW_ORDER_INPUT_DATA_INVALID_DURATION = new MessageCode("ERR_SPID_RENEW_ORDER_INPUT_DATA_INVALID_DURATION", "Invalid duration. DurationInMonths: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_ORDER_DATA_INVALID_EXPIRATION_DATE = new MessageCode("ERR_SPID_REENEW_ORDER_DATA_INVALID_EXPIRATION_DATE", "Invalid expiration date. ExpirationDate: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_ORDER_PROVISIONING_EXENTRICA_FAILURE = new MessageCode("ERR_SPID_ORDER_PROVISIONING_EXENTRICA_FAILURE", "Cannot allocate SPID Identity.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_ORDER_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA = new MessageCode("ERR_SPID_ORDER_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA", "Cannot update SPID Service Data in ArubaDelivery.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_ORDER_PROVISIONING_FAILED_CANNOT_RESOLVE_IDENTITY_ID = new MessageCode("ERR_SPID_ORDER_PROVISIONING_FAILED_CANNOT_RESOLVE_IDENTITY_ID", "Cannot resolve the SPID Identity ID.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_ORDER_DELIVERY_CANNOT_CANCEL_SERVICE = new MessageCode("ERR_SPID_ORDER_DELIVERY_CANNOT_CANCEL_SERVICE", "Unable to cancel Service in ArubaDelivery.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_ORDER_CANNOT_UPDATE_TECHNORAIL = new MessageCode("ERR_SPID_ORDER_CANNOT_UPDATE_TECHNORAIL", "Cannot Update Spid Order in Technorail.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SUBCONS_ORDER_PROVISIONING_FAILED = new MessageCode("ERR_SUBCONS_ORDER_PROVISIONING_FAILED", "An error occurred while provisioning a SubConservation Service.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_ORDER_NOT_FOUND = new MessageCode("ERR_SUBCONS_ORDER_NOT_FOUND", "SubConservation Order not found.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_ORDER_PROVISIONING_DOCFLY_FAILURE = new MessageCode("ERR_SUBCONS_ORDER_PROVISIONING_DOCFLY_FAILURE", "Cannot create a DocFly user.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA = new MessageCode("ERR_SUBCONS_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA", "Cannot update SubConservation Service Data in ArubaDelivery.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_ORDER_DELIVERY_CANNOT_CANCEL_SERVICE = new MessageCode("ERR_SUBCONS_ORDER_DELIVERY_CANNOT_CANCEL_SERVICE", "Unable to cancel Service in ArubaDelivery.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_ORDER_CANNOT_UPDATE_TECHNORAIL = new MessageCode("ERR_SUBCONS_ORDER_CANNOT_UPDATE_TECHNORAIL", "Cannot Update SubConservation Order in Technorail.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SUBCONS_WF_SUSPEND_SERVICE = new MessageCode("ERR_SUBCONS_WF_SUSPEND_SERVICE", "Errors occur when suspending SubConservation services - {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_WF_DELETE_SERVICE = new MessageCode("ERR_SUBCONS_WF_DELETE_SERVICE", "Errors occur when deleting SubConservation services - {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBCONS_ORDER_RENEW_FAILED = new MessageCode("ERR_SUBCONS_ORDER_RENEW_FAILED", "Error while fetching orders to renew", MessageCode.enMessageType.Error);
        public static MessageCode ERR_WF_SEND_RENEW_REMINDER = new MessageCode("ERR_WF_SEND_RENEW_REMINDER", "Errors occur when sending notication for renew {0} services - {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_WF_SEND_RENEW_REMINDER_GET = new MessageCode("ERR_WF_SEND_RENEW_REMINDER_GET", "Errors occur when retrieving expiring autorenew services.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENTREMINDER_INVALID_PRODUCTCATEGORYCODE = new MessageCode("ERR_PAYMENTREMINDER_INVALID_PRODUCTCATEGORYCODE", "Product category code not managed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENTREMINDER_INVALID_DATA = new MessageCode("ERR_PAYMENTREMINDER_INVALID_DATA", "Some data are invalid or missing.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENTREMINDER_SOME_ERRORS = new MessageCode("ERR_PAYMENTREMINDER_SOME_ERRORS", "Error while trying to send some payment reminders.", MessageCode.enMessageType.Warning);
        public static MessageCode ERR_ORDER_CANCELUNPAID = new MessageCode("ERR_ORDER_CANCELUNPAID", "Error while trying to cancel order", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_RETRIEVEUNPAID = new MessageCode("ERR_ORDER_RETRIEVEUNPAID", "Error while trying to retrieve unpaid orders", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_RETRIEVEPAID = new MessageCode("ERR_ORDER_RETRIEVEPAID", "Error while trying to retrieve paid orders", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_PARAMNULL_CANCELUNPAID = new MessageCode("ERR_ORDER_PARAMNULL_CANCELUNPAID", "Error while trying to read parameter", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_PARAMGENERIC_CANCELUNPAID = new MessageCode("ERR_ORDER_PARAMGENERIC_CANCELUNPAID", "Error while trying to read parameter", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOCFLY_UPDATE_DATA = new MessageCode("ERR_DOCFLY_UPDATE_DATA", "Error while trying to update data user on  OPUpdateDocFlyCustomerData - {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOCFLY_GET_QUOTA = new MessageCode("ERR_DOCFLY_GET_QUOTA", "Error while trying to get quote - {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOCFLY_SET_QUOTA = new MessageCode("ERR_DOCFLY_SET_QUOTA", "Error while trying to set quote - {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOCFLY_SET_EXPIRATIONDATE = new MessageCode("ERR_DOCFLY_SET_EXPIRATIONDATE", "Error while trying to set espiration date - {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOCFLY_SET_STATUS = new MessageCode("ERR_DOCFLY_SET_STATUS", "Error while trying to set status - {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ESECURITY_PAYMENT_FAILED = new MessageCode("ERR_ESECURITY_PAYMENT_FAILED", "Payment Failed with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ESECURITY_GET_PAYMENTSLIP_FOR_ATTACHMENT = new MessageCode("ERR_ESECURITY_GET_PAYMENTSLIP_FOR_ATTACHMENT", "Error while trying to get data for paymentslip - {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOCFLY_GET_MIGRATION_STATUS = new MessageCode("ERR_DOCFLY_GET_MIGRATION_STATUS", "Error while trying to get migration status - {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_POST_DELIVERED_SPID_OTP_SERVICES_FAILED = new MessageCode("ERR_SPID_POST_DELIVERED_SPID_OTP_SERVICES_FAILED", "Error encountered while setting spid otp services as delivered.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_REQUEST_NULL = new MessageCode("ERR_SPID_REQUEST_NULL", "Request cannot be null.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICE_GET_DETAILS_FAILED = new MessageCode("ERR_SPID_SERVICE_GET_DETAILS_FAILED", "Error on get Spid service details - ServiceID : {0} - Error : {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICES_EMPTY = new MessageCode("ERR_SPID_SERVICES_EMPTY", "Services cannot be null or empty.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SEND_MAIL_SPID_TYPE_NOTFOUND = new MessageCode("ERR_SPID_SEND_MAIL_SPID_TYPE_NOTFOUND", "Mail type not found for order {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_DELETE_SERVICE_ERRORS = new MessageCode("ERR_SPID_DELETE_SERVICE_ERRORS", "Error while trying to delete spid service {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_DELETE_IDENTITY_EMPTY = new MessageCode("ERR_SPID_DELETE_IDENTITY_EMPTY", "Error while trying to delete spid service. IndentityID is empty or missing.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_CHANGE_IDENTIFICATIONTYPE_ERROR = new MessageCode("ERR_SPID_CHANGE_IDENTIFICATIONTYPE_ERROR", "Error while trying to change SPID identification type.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_CHECK_RENEWCONDITIONS_ERROR = new MessageCode("ERR_SPID_CHECK_RENEWCONDITIONS_ERROR", "Error while checking renew condition for SPID service {0}. Error message: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_GETCONVENTION_ERROR = new MessageCode("ERR_SPID_GETCONVENTION_ERROR", "Error while getting conventions data. Error message: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_INVALID_PARAMETERS = new MessageCode("ERR_SPID_INVALID_PARAMETERS", "Invalid parameters", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_UPDATE_DATA = new MessageCode("ERR_SPID_UPDATE_DATA", "Error while updating SPID data. IdentityID(s): {0} - Error message: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_GENERIC_ERROR = new MessageCode("ERR_SPID_GENERIC_ERROR", "Error calling SPID Api services. Error message: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_IMPORT_MISSINGANAGRAPHICTYPE = new MessageCode("ERR_SPID_IMPORT_MISSINGANAGRAPHICTYPE", "Anagraphic type is missing or not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_IMPORTERROR = new MessageCode("ERR_SPID_IMPORTERROR", "Some error occours during SPID import. Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_CONVERSION = new MessageCode("ERR_SPID_CONVERSION", "Some error occours during SPID CONVERSION. Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_CHECK_IMPORT_ERROR = new MessageCode("ERR_SPID_CHECK_IMPORT_ERROR", "Some error occours during check SPID to import. Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_IMPORT_CREATE_ANAG_ERROR = new MessageCode("ERR_SPID_IMPORT_CREATE_ANAG_ERROR", "Error inserting new customer from SPID import. Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_IMPORT_CREATE_LOGIN_ERROR = new MessageCode("ERR_SPID_IMPORT_CREATE_LOGIN_ERROR", "Error creating new login for SPID import. Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_IMPORT_UPDATE_DELIVERY_ERROR = new MessageCode("ERR_SPID_IMPORT_UPDATE_DELIVERY_ERROR", "Error update service data for SPID import. Error: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CONSERVATION_SERVICE_IMPORT_USERNAME_NOT_FOUND = new MessageCode("ERR_CONSERVATION_SERVICE_IMPORT_USERNAME_NOT_FOUND", "Unable to find an Username enabled to import.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONSERVATION_SERVICE_GENERIC_ERROR = new MessageCode("ERR_CONSERVATION_SERVICE_GENERIC_ERROR", "Error on operation.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SUBCONS_USER_NOT_EXIST = new MessageCode("ERR_SUBCONS_USER_NOT_EXIST", "Unable to find user in SubConservationServiceDocFlyImport table", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_NOTIFICATION_INVALID_DATA = new MessageCode("ERR_SPID_NOTIFICATION_INVALID_DATA", "Some data are invalid or missing.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SUBCONS_CREATE_DOCFLY_IMPORT = new MessageCode("ERR_SUBCONS_CREATE_DOCFLY_IMPORT", "Error while trying to insert in table DocFlySubConservationService='{0}'", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SUBCONS_DELETE_DOCFLY_IMPORT_EXIST_ORDER = new MessageCode("ERR_SUBCONS_DELETE_DOCFLY_IMPORT_EXIST_ORDER", "Unable to delete request='{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PRODUCT_TYPE_NOT_MANAGED = new MessageCode("ERR_PRODUCT_TYPE_NOT_MANAGED", "Product type not managed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONVENTION_PAYER_TYPE_NOT_FOUND = new MessageCode("ERR_CONVENTION_PAYER_TYPE_NOT_FOUND", "Convention Payer Type Not Found with ID : {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVOICE_CUSTOMER_TYPE_NOT_FOUND = new MessageCode("ERR_INVOICE_CUSTOMER_TYPE_NOT_FOUND", "Invoice Customer Type Not Found with ID : {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONVENTION_CUSTOMER_EMAIL_NOT_VALID = new MessageCode("ERR_CONVENTION_CUSTOMER_EMAIL_NOT_VALID", "Customer's email ({0}) is not valid for this convention {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_WF_MISS_PARAM = new MessageCode("ERR_WF_MISS_PARAM", "'{0}' - Parameter {1} was not provided!", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OP_MISS_PARAM = new MessageCode("ERR_OP_MISS_PARAM", "'{0}' - Parameter {1} was not provided!", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_INVALID_DATA = new MessageCode("ERR_PAYMENT_INVALID_DATA", "Invalid Parameter {0} - {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_SERVICES_EMPTY_FROM_CUSTOMERID = new MessageCode("ERR_SPID_SERVICES_EMPTY_FROM_CUSTOMERID", "Service not found for CustomerID : {0}.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_GET_FROM_EXT_PROVIDER = new MessageCode("ERR_SPID_GET_FROM_EXT_PROVIDER", "Error calling External SPID Api Provider services. Error message: {0} - StackTrace: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_UPDATE_WORKFLOW = new MessageCode("ERR_SPID_UPDATE_WORKFLOW", "Error calling WFUpdateSpidServiceFromProvider from  custareaPec.SpidController with customerId: {0} - StackTrace: {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SPID_GET_INFO_BY_FISCAL_CODE = new MessageCode("ERR_SPID_GET_INFO_BY_FISCAL_CODE", "Error calling GetSpidInfoByFiscalCode from  custareaPec.SpidController with fiscalCode: {0}, inner message: {1} - StackTrace: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_GET_INFO_BY_FISCAL_CODE_INVALID_FISCALCODE = new MessageCode("ERR_SPID_GET_INFO_BY_FISCAL_CODE_INVALID_FISCALCODE", "Error calling GetSpidInfoByFiscalCode from custareaPec.SpidController invalid fiscalCode: {0}, inner message: {1} - StackTrace: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SPID_LOADIDENTITYEXTRAINFO_DATA = new MessageCode("ERR_SPID_LOADIDENTITYEXTRAINFO_DATA", "Cannot renew ServiceId: {0}. loadIdentityExtraInfo returned false, with description: {1}", MessageCode.enMessageType.Error);

    }
}
