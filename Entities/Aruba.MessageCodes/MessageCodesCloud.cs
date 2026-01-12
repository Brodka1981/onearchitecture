using System;
using System.Net.NetworkInformation;

namespace Aruba
{
    public class MessageCodesCloud
    {
        public static MessageCode ERR_CLOUD_GET_CLOUD_COUPON_FAILED = new MessageCode("ERR_CLOUD_GET_CLOUD_COUPON_FAILED", "Error while trying to get cloud coupon infos", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_USERTYPE_NOT_VALID = new MessageCode("ERR_CLOUD_USERTYPE_NOT_VALID", "User not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CUSTOMERID_NOT_VALID = new MessageCode("ERR_CLOUD_CUSTOMERID_NOT_VALID", "CustomerId not uquals to Customer logged", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CLOUDCOMPUTING_IN_BLOCKING_STATE = new MessageCode("ERR_CLOUD_CLOUDCOMPUTING_IN_BLOCKING_STATE", "CloudComputing for loginId={0} is in blocking state", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CLOUDCOMPUTING_RECHARGE_IN_BLOCKING_STATE = new MessageCode("ERR_CLOUD_CLOUDCOMPUTING_RECHARGE_IN_BLOCKING_STATE", "CloudComputing Recharge for loginId={0} is in blocking state", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_COUPON_NOT_AVAILABLE = new MessageCode("ERR_CLOUD_COUPON_NOT_AVAILABLE", "Coupon {0} not available", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_COUPON_ALREADY_USED = new MessageCode("ERR_CLOUD_COUPON_NOT_AVAILABLE", "Coupon {0} has already been used by Login {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_COUPON_NOT_VALID_FOR_RENEWING = new MessageCode("ERR_CLOUD_COUPON_NOT_VALID_FOR_RENEWING", "Coupon {0} not valid for renewing", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_COUPON_NOT_VALID_FOR_FIRST_PURCHASE = new MessageCode("ERR_CLOUD_COUPON_NOT_VALID_FOR_FIRST_PURCHASE", "Coupon {0} not valid for first purchase", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_COUPON_INVALID_AMOUNT = new MessageCode("ERR_CLOUD_COUPON_INVALID_AMOUNT", "Coupon amount{0} not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_COUPON_INVALID_ROOT_COMPANY_PREFIX_CODE = new MessageCode("ERR_CLOUD_COUPON_INVALID_ROOT_COMPANY_PREFIX_CODE", "Invalid root company prefix code : '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_POST_CLOUD_COUPONS_FAILED_GENERIC = new MessageCode("ERR_POST_CLOUD_COUPONS_FAILED_GENERIC", "Error while performing cloud coupons", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_INVALID_FRIENDCODE = new MessageCode("ERR_CLOUD_INVALID_FRIENDCODE", "FriendCode {0} not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_INVALID_SALESAREAID = new MessageCode("ERR_CLOUD_INVALID_SALESAREAID", "IdAreaVendita {0} not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_WRONG_PAYMENTTYPE = new MessageCode("ERR_CLOUD_WRONG_PAYMENTTYPE", "Wrong Payment Type Id:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ORDER_INSERT_FAILED = new MessageCode("ERR_CLOUD_ORDER_INSERT_FAILED", "Insert error order with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ORDER_ITEM_INSERT_FAILED = new MessageCode("ERR_CLOUD_ORDER_ITEM_INSERT_FAILED", "Insert error order item with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_BILLING_DATA_INSERT_FAILED = new MessageCode("ERR_CLOUD_BILLING_DATA_INSERT_FAILED", "Insert error billing data with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_OWNER_DATA_INSERT_FAILED = new MessageCode("ERR_CLOUD_OWNER_DATA_INSERT_FAILED", "Insert error owner data with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED = new MessageCode("ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED", "Insert error correlation service data data with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_BILLING_DATA_UPDATE_FAILED = new MessageCode("ERR_CLOUD_BILLING_DATA_UPDATE_FAILED", "Update error billing data with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_OWNER_DATA_UPDATE_FAILED = new MessageCode("ERR_CLOUD_OWNER_DATA_UPDATE_FAILED", "Update error owner data with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ORDER_ITEM_DISCOUNT_INSERT_FAILED = new MessageCode("ERR_CLOUD_ORDER_ITEM_DISCOUNT_INSERT_FAILED", "Insert error order item discount with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_RECHARGE_DETAIL_INSERT_FAILED = new MessageCode("ERR_CLOUD_RECHARGE_DETAIL_INSERT_FAILED", "Insert error recharge detail", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CUSTOMERID_NOT_FOUND = new MessageCode("ERR_CLOUD_CUSTOMERID_NOT_FOUND", "CustomerId: {0} not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_PRINCIPALARTICLEID_MAPPING_NOT_FOUND = new MessageCode("ERR_CLOUD_PRINCIPALARTICLEID_MAPPING_NOT_FOUND", "Principal article ID for Category '{0} not found'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREDIT_ARTICLEID_MAPPING_NOT_FOUND = new MessageCode("ERR_CLOUD_CREDIT_ARTICLEID_MAPPING_NOT_FOUND", "Cloud credit article ID for Product '{0} not found'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_DISCOUNT_ARTICLEID_MAPPING_NOT_FOUND = new MessageCode("ERR_CLOUD_DISCOUNT_ARTICLEID_MAPPING_NOT_FOUND", "Cloud discount article ID for Product '{0} not found'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_OWNER_DATA_NOT_FOUND = new MessageCode("ERR_CLOUD_OWNER_DATA_NOT_FOUND", "Owner data for CloudComputingID: {0} not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_MAIL_TEMPLATE_LANGUAGE_NOT_FOUND = new MessageCode("ERR_CLOUD_MAIL_TEMPLATE_LANGUAGE_NOT_FOUND", "Mail template not found for Customer: {0} CommLanguage: {1} ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_PAYMENT_FAILED = new MessageCode("ERR_CLOUD_PAYMENT_FAILED", "Payment Failed with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_GET_CLOUD_DETAILS_FAILED = new MessageCode("ERR_CUSTOMER_CLOUD_GET_CLOUD_DETAILS_FAILED", "Error while trying to get cloud", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_RESET_USER_PASSWORD_FAILED = new MessageCode("ERR_CUSTOMER_CLOUD_RESET_USER_PASSWORD_FAILED", "Error while trying to reset user password", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_GET_CUSTOMER_STATE_INFO = new MessageCode("ERR_CUSTOMER_CLOUD_GET_CUSTOMER_STATE_INFO", "Error during get customer state", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_TOGGLE_SMS_TRESHOLD_LIMIT_ALERT_DATA_REQUIRED = new MessageCode("VLD_CLOUD_TOGGLE_SMS_TRESHOLD_LIMIT_ALERT_DATA_REQUIRED", "Sms treshold limit data required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST = new MessageCode("VLD_CLOUD_DOES_NOT_EXIST", "Cloud does not exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_TOGGLE_SMS_TRESHOLD_ALERT_FAILED = new MessageCode("ERR_CLOUD_TOGGLE_SMS_TRESHOLD_ALERT_FAILED", "Error while trying toggle sms treshold alert.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_UPDATE_USER_CONTACTS_FAILED = new MessageCode("ERR_CLOUD_UPDATE_USER_CONTACTS_FAILED", "Error while trying saving user contacts.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_PUT_CLOUD_TRESHOLD_LIMIT_AMOUNT_FAILED = new MessageCode("ERR_CUSTOMER_CLOUD_PUT_CLOUD_TRESHOLD_LIMIT_AMOUNT_FAILED", "Error while trying saving treshold limit amount.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_TRESHOLD_LIMIT_AMOUNT_DATA_REQUIRED = new MessageCode("VLD_CLOUD_TRESHOLD_LIMIT_AMOUNT_DATA_REQUIRED", "Treshold limit amount data required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_FRIEND_CODE_DATA_REQUIRED = new MessageCode("VLD_CUSTOMER_CLOUD_FRIEND_CODE_DATA_REQUIRED", "New friend code data required.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_CREATE_FRIEND_CODE_FAILED = new MessageCode("ERR_CUSTOMER_CLOUD_CREATE_FRIEND_CODE_FAILED", "Error while trying create new friend code.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_SET_SHARED_FRIEND_CODE_FAILED = new MessageCode("ERR_CUSTOMER_CLOUD_SET_SHARED_FRIEND_CODE_FAILED", "Error while trying set shared friend code.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_CLOUD_BEST_DISCOUNT_FAILED = new MessageCode("ERR_CLOUD_GET_CLOUD_BEST_DISCOUNT_FAILED", "Error getting cloud discounts for Customer: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CLOUDCOMPUTING_IN_BLOCKING_STATE_PAYMENT = new MessageCode("ERR_CLOUD_CLOUDCOMPUTING_IN_BLOCKING_STATE_PAYMENT", "CloudComputing for loginId={0} is in payment blocking state", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_CREATE_FRIEND_CODE_FOR_TRIAL_USER_FAILED = new MessageCode("VLD_CUSTOMER_CLOUD_CREATE_FRIEND_CODE_FOR_TRIAL_USER_FAILED", "Social sharing is not allowed for trial account.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_IS_TRIAL = new MessageCode("VLD_CUSTOMER_CLOUD_IS_TRIAL", "Resetting password is not allowed for trial account", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_PHONE_OR_EMAIL_REQUIRED = new MessageCode("VLD_CUSTOMER_CLOUD_PHONE_OR_EMAIL_REQUIRED", "Phone number or Email required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_CURRENT_PASSWORD_REQUIRED = new MessageCode("VLD_CUSTOMER_CLOUD_CURRENT_PASSWORD_REQUIRED", "Current password required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_NEW_PASSWORD_REQUIRED = new MessageCode("VLD_CUSTOMER_CLOUD_NEW_PASSWORD_REQUIRED", "New password required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_RESET_PASSWORD_FAILED = new MessageCode("VLD_CUSTOMER_CLOUD_RESET_PASSWORD_FAILED", "Resetting password is not allowed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED = new MessageCode("ERR_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED", "Error while trying to change user password", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED = new MessageCode("VLD_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED", "Changing password is not allowed", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_CHANGE_PASSWORD_WRONG_CURRENT_PASSWORD = new MessageCode("VLD_CUSTOMER_CLOUD_CHANGE_PASSWORD_WRONG_CURRENT_PASSWORD", "Wrong current password", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_COMPANY_SETTINGS = new MessageCode("ERR_CLOUD_GET_COMPANY_SETTINGS", "Error while trying to get cloud company settings", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_PUT_COMPANY_SETTINGS = new MessageCode("ERR_CLOUD_PUT_COMPANY_SETTINGS", "Error while trying to update cloud company settings", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_PUT_COMPANY_SETTINGS_NOT_EXISTS = new MessageCode("ERR_CLOUD_PUT_COMPANY_SETTINGS_NOT_EXISTS", "Company settings passed as input don't exists", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_PUT_COMPANY_SETTINGS_SAME_VALUE = new MessageCode("ERR_CLOUD_PUT_COMPANY_SETTINGS_SAME_VALUE", "Cannot update to the same value", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_COMPANY_SETTINGS_COMPANY_NOT_VALID = new MessageCode("ERR_CLOUD_COMPANY_SETTINGS_COMPANY_NOT_VALID", "Company passed as input is not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_POST_COMPANY_SETTINGS = new MessageCode("ERR_CLOUD_PUT_COMPANY_SETTINGS", "Error while trying to create cloud company settings", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_COMPANY_SETTINGS_KEY_EMPTY = new MessageCode("ERR_CLOUD_COMPANY_SETTINGS_KEY_NOT_VALID", "Company setting Key cannot be null or empty", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_COMPANY_SETTINGS_VALUE_EMPTY = new MessageCode("ERR_CLOUD_COMPANY_SETTINGS_VALUE_EMPTY", "Company setting Value cannot be null or empty", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_POST_COMPANY_SETTINGS_EXISTS = new MessageCode("ERR_CLOUD_POST_COMPANY_SETTINGS_EXISTS", "Company setting with same key already exists", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_PUT_COMPANY_SETTINGS_DELETED = new MessageCode("ERR_CLOUD_PUT_COMPANY_SETTINGS_DELETED", "Unable to update a deleted company setting", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_PUT_COMPANY_SETTINGS_STATUS_NOT_VALID = new MessageCode("ERR_CLOUD_PUT_COMPANY_SETTINGS_STATUS_NOT_VALID", "Company setting status not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ORDER_ACTIVATE_FAILED = new MessageCode("ERR_CLOUD_ORDER_ACTIVATE_FAILED", "Error processing orders", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ORDER_ACTIVATE_INTERNAL_FAILURE = new MessageCode("ERR_CLOUD_ORDERACTIVATE_INTERNAL_FAILURE", "Error processing orders, internal failure", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_GET_ANAGRAFICA_INTRANET_FAILED = new MessageCode("ERR_ORDER_GET_ANAGRAFICA_INTRANET_FAILED", "Error while trying to retrieve orders for intranet", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_GET_ORDERS_INTRANET_FAILED = new MessageCode("ERR_ORDER_GET_ORDERS_INTRANET_FAILED", "Error while trying to retrieve anagrafica for intranet", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_GET_ORDER_TYPES_INTRANET_FAILED = new MessageCode("ERR_ORDER_GET_ORDER_TYPES_INTRANET_FAILED", "Error while trying to retrieve order types for intranet", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_GET_FRESCOM_ORDERS_FAILED = new MessageCode("ERR_ORDER_GET_FRESCOM_ORDERS_FAILED", "Error while trying to retrieve Frescom orders", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CLOUDCOMPUTING_NOT_FOUND = new MessageCode("ERR_CLOUD_CLOUDCOMPUTING_NOT_FOUND", "Error cloud computing service not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_CLOUDCOMPUTING_BY_SERVICE_ID_FAILED = new MessageCode("ERR_CLOUD_GET_CLOUDCOMPUTING_BY_SERVICE_ID_FAILED", "GetCloudComputingByServiceID for CloudComputingId {0} failed", MessageCode.enMessageType.Error);


        public static MessageCode ERR_CLOUD_GET_LOGIN_BY_CF_FAILED = new MessageCode("ERR_CLOUD_GET_LOGIN_BY_CF_FAILED", "GetCloudLoginByCF for CF {0} failed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_EXIST_LOGGED = new MessageCode("ERR_CLOUD_EXIST_LOGGED", "CloudExistsLogged failed", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_GET_SCHEDA_PRODUCTS = new MessageCode("ERR_CLOUD_GET_SCHEDA_PRODUCTS", "Error while trying to get scheda products for user {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_POST_SCHEDA_PRODUCT = new MessageCode("ERR_CLOUD_POST_SCHEDA_PRODUCT", "Error while trying to insert scheda product for user {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_PUT_SCHEDA_PRODUCT = new MessageCode("ERR_CLOUD_PUT_SCHEDA_PRODUCT", "Error while trying to update scheda product for user {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_DELETE_SCHEDA_PRODUCT = new MessageCode("ERR_CLOUD_DELETE_SCHEDA_PRODUCT", "Error while deleting scheda product for user {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS = new MessageCode("ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS", "Error while validating access to scheda products for user {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_MANDATORY_DESCRIPTION = new MessageCode("ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_MANDATORY_DESCRIPTION", "Description field is mandatory", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_MANDATORY_CODE_C4C = new MessageCode("ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_MANDATORY_CODE_C4C", "Codice(IT) field is mandatory", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_MANDATORY_END_CODE_C4C = new MessageCode("ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_MANDATORY_END_CODE_C4C", "Codice(EN) field is mandatory", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_RECORD_DOESNT_EXIST = new MessageCode("ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_RECORD_DOESNT_EXIST", "Scheda prodotto with id {0} doesn't exist", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO = new MessageCode("ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO", "Error while trying to send notification of cambio listino", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO_MISSING_DATA = new MessageCode("ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO_MISSING_DATA", "Error, missing data (email, contract code) to send notification of cambio listino", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO_INVALID_EMAIL = new MessageCode("ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO_INVALID_EMAIL", "Error, invalid email to send notification of cambio listino", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_GET_PRODUCT_LIST_TYPE = new MessageCode("ERR_CLOUD_GET_PRODUCT_LIST_TYPE", "Error while trying to get product list type", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_PUT_ORDER_ITEM_DETAILS_FAILED = new MessageCode("ERR_CLOUD_PUT_ORDER_ITEM_DETAILS_FAILED", "Error updating cloud order item detail with id {0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_ORDER_ITEM_DETAIL_DATA_REQUIRED = new MessageCode("VLD_CLOUD_ORDER_ITEM_DETAIL_DATA_REQUIRED", "Entity required", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_ITEMS_FAILED = new MessageCode("ERR_CLOUD_GET_ITEMS_FAILED", "Error getting cloud order items", MessageCode.enMessageType.Error);

        public static MessageCode ERR_POST_REPHRASE_ORDER_ADMIN_GENERIC = new MessageCode("ERR_POST_REPHRASE_ORDER_ADMIN_GENERIC", "Error rephrasing the orderwith id {0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDER_ADMIN_BODY_NULL = new MessageCode("VLD_POST_REPHRASE_ORDER_ADMIN_BODY_NULL", "Request body cannot be null", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDER_ADMIN_ORDERID_NOT_VLD = new MessageCode("VLD_POST_REPHRASE_ORDER_ADMIN_ORDERID_NOT_VLD", "OrderID must be greater than zero", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDER_ADMIN_AMOUNT_NOT_VLD = new MessageCode("VLD_POST_REPHRASE_ORDER_ADMIN_AMOUNT_NOT_VLD", "Amount must be greater or equal to zero", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_NOT_VLD = new MessageCode("VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_NOT_VLD", "Vat Rate Code not valid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_EMPTY = new MessageCode("VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_EMPTY", "Vat Rate Code cannot be null or empty", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDER_ADMIN_ORDER_NOT_EXIST = new MessageCode("VLD_POST_REPHRASE_ORDER_ADMIN_ORDER_NOT_EXIST", "Cannot find the order", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDER_ADMIN_ORDER_NOT_FIRST = new MessageCode("VLD_POST_REPHRASE_ORDER_ADMIN_ORDER_NOT_FIRST", "Is not first order", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDERS_REQUEST_VATNUMBER_EMPTY = new MessageCode("VLD_POST_REPHRASE_ORDERS_REQUEST_VATNUMBER_EMPTY", "vat number is compulsory", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REPHRASE_ORDER_ADMIN_CANCEL_ORDER = new MessageCode("ERR_REPHRASE_ORDER_ADMIN_CANCEL_ORDER", "An error occurs during order cancellation. Error code {0} - Description {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REPHRASE_ORDER_ADMIN_INSERT_CLOUD_ORDER = new MessageCode("ERR_REPHRASE_ORDER_ADMIN_INSERT_CLOUD_ORDER", "An error occurs during Cloud Order insert", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REPHRASE_ORDER_ADMIN_GET_CLOUD_ORDER = new MessageCode("ERR_REPHRASE_ORDER_ADMIN_GET_CLOUD_ORDER", "An error occurs getting Cloud Order", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REPHRASE_ORDER_ADMIN_INSERT_ORDER_ITEM = new MessageCode("ERR_REPHRASE_ORDER_ADMIN_INSERT_ORDER_ITEM", "An error occurs during order item insert. Error code {0} - Description {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REPHRASE_ORDER_ADMIN_UPDATE_ORDER = new MessageCode("ERR_REPHRASE_ORDER_ADMIN_UPDATE_ORDER", "An error occurs during order update. Error code {0} - Description {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REPHRASE_ORDER_ADMIN_INSERT_NEW_CCSRV = new MessageCode("ERR_REPHRASE_ORDER_ADMIN_INSERT_NEW_CCSRV", "An error occurs during insert CloudCompiting Service", MessageCode.enMessageType.Error);

        public static MessageCode VLD_POST_REPHRASE_ORDERS_REQUEST_ADMIN_CLOUDCOMPUTINGID_NOT_VLD = new MessageCode("VLD_POST_REPHRASE_ORDERS_REQUEST_ADMIN_CLOUDCOMPUTINGID_NOT_VLD", "OrderID must be greater than zero '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDERS_REQUEST_ADMIN_BODY_NULL = new MessageCode("VLD_POST_REPHRASE_ORDERS_REQUEST_ADMIN_BODY_NULL", "Request body cannot be null", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDERS_REQUEST_ADMIN_OPERATOR_NOT_VLD = new MessageCode("VLD_POST_REPHRASE_ORDERS_REQUEST_ADMIN_OPERATOR_NOT_VLD", "Operator is compulsory", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDERS_REQUEST_VATCODE_EMPTY = new MessageCode("VLD_POST_REPHRASE_ORDERS_REQUEST_VATCODE_EMPTY", "Vat Rate Code not valid '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_REPHRASE_ORDER_ADMIN_CLOUDCOMPUTING_NOT_VLD = new MessageCode("VLD_POST_REPHRASE_ORDER_ADMIN_CLOUDCOMPUTING_NOT_VLD", "Invalid cloud computing service '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REPHRASE_ORDERS_ADMIN_GET_CLOUD_ORDER = new MessageCode("ERR_REPHRASE_ORDERS_REQUEST_ADMIN_GET_CLOUD_ORDER", "Error rephrasing for vat number {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_POST_REPHRASE_ORDERS_ADMIN_GENERIC = new MessageCode("ERR_POST_REPHRASE_ORDERS_ADMIN_GENERIC", "Error rephrasing the orders", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REPHRASE_ORDERS_ADMIN_INVALID_OPERATION = new MessageCode("ERR_REPHRASE_ORDERS_ADMIN_INVALID_OPERATION", "Invalid rephrasing orders operation : {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_POST_REPHRASE_ORDER_ADMIN_UPDATE_OCEANO_ANAGRAFICA_VATRATE_VALUE = new MessageCode("ERR_POST_REPHRASE_ORDER_ADMIN_UPDATE_OCEANO_ANAGRAFICA_VATRATE_VALUE", "Error updating vat rate on anagrafica id : {0} into Oceano; {1} {2} ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REPHRASE_ORDERS_ADMIN_INSERT_NEW_CCSRV = new MessageCode("ERR_REPHRASE_ORDERS_ADMIN_INSERT_NEW_CCSRV", "An error occurs during insert CloudCompiting Service", MessageCode.enMessageType.Error);


        public static MessageCode ERR_CLOUD_SEND_VIES_REPORT = new MessageCode("ERR_CLOUD_SEND_VIES_REPORT", "Cannot send VIES report email addresses not valid or empty", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_SEND_SUSPENDED_ORDERS_REPORT = new MessageCode("ERR_CLOUD_SEND_SUSPENDED_ORDERS_REPORT", "Cannot send suspended orders report - {0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_USERNAME_REQUIRED = new MessageCode("VLD_CUSTOMER_CLOUD_USERNAME_REQUIRED", "Username required", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CLOUD_DOES_NOT_EXIST = new MessageCode("ERR_CLOUD_DOES_NOT_EXIST", "Cloud does not exist", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_NEW_PASSWORD_WRONG = new MessageCode("VLD_CUSTOMER_CLOUD_NEW_PASSWORD_WRONG", "New password is wrong", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CLOUD_SET_PASSWORD_FAILED = new MessageCode("VLD_CUSTOMER_CLOUD_SET_PASSWORD_FAILED", "Changing password is not allowed", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CLOUDCOMPUTING_BLOCKED_USER = new MessageCode("VLD_CLOUD_CLOUDCOMPUTING_BLOCKED_USER", "The user {0} is blocked", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_CLOUD_USER = new MessageCode("ERR_CLOUD_GET_CLOUD_USER", "Error while getting Cloud User with IDs {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_CLOUD_USER_BY_LOGIN = new MessageCode("ERR_CLOUD_GET_CLOUD_USER_BY_LOGIN", "Error while getting Cloud User with login {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_DEACTIVATE_SERVICE_NOT_ACTIVE = new MessageCode("VLD_CLOUD_DEACTIVATE_SERVICE_NOT_ACTIVE", "Cloud Computing Service with ID {0} is not active or has invalid state", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_DEACTIVATE_BODY_NULL = new MessageCode("VLD_CLOUD_DEACTIVATE_BODY_NULL", "Request body cannot be null", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_DEACTIVATE_NOTE_REQUIRED = new MessageCode("VLD_CLOUD_DEACTIVATE_NOTE_REQUIRED", "Deactivation note is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_DEACTIVATE_NOTE_TEXT_REQUIRED = new MessageCode("VLD_CLOUD_DEACTIVATE_NOTE_TEXT_REQUIRED", "Deactivation note text is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_DEACTIVATE_NOTE_OPERATOR_REQUIRED = new MessageCode("VLD_CLOUD_DEACTIVATE_NOTE_OPERATOR_REQUIRED", "Deactivation note operator is required", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_DEACTIVATE_SERVICE_GENERIC = new MessageCode("ERR_CLOUD_DEACTIVATE_SERVICE_GENERIC", "Error during deactivate Cloud Computing Service", MessageCode.enMessageType.Error);


        public static MessageCode VLD_CLOUD_GETCLOUDINFO_NULL_REQUEST = new MessageCode("VLD_CLOUD_GETCLOUDINFO_NULL_REQUEST", "Request not valid or empty", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_GETCLOUDINFO_PARS_EMPTY = new MessageCode("VLD_CLOUD_GETCLOUDINFO_PARS_EMPTY", "At least one parameter is required", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GETCLOUDINFO_WSADMIN = new MessageCode("ERR_CLOUD_GETCLOUDINFO_WSADMIN", "Error during WsAdmin {0} request. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GETCLOUDINFO_WSADMIN_NULL_VALUE = new MessageCode("ERR_CLOUD_GETCLOUDINFO_WSADMIN_NULL_VALUE", "Unexpected null value response from WsAdmin", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GETCLOUDINFO_TECHNORAIL_CC_NULL = new MessageCode("ERR_CLOUD_GETCLOUDINFO_TECHNORAIL_CC_NULL", "Unexpected null Cloud Computing service for user id {0} and company id {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GETCLOUDINFO_CUSTOMER_PROVIDER_SERVICE_ERROR = new MessageCode("ERR_CLOUD_GETCLOUDINFO_CUSTOMER_PROVIDER_SERVICE_ERROR", "An error occurs during customer provider service call. Details: '{0}'", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CLOUD_CLOUDSAFEDEBIT_NULL_REQUEST = new MessageCode("VLD_CLOUD_CLOUDSAFEDEBIT_NULL_REQUEST", "Request not valid or empty", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CLOUDSAFEDEBIT_NOTFOUND_USERID = new MessageCode("VLD_CLOUD_CLOUDSAFEDEBIT_NOTFOUND_USERID", "The provided UserID was not found", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CLOUDSAFEDEBIT_NEGATIVE_AMOUNT = new MessageCode("VLD_CLOUD_CLOUDSAFEDEBIT_NEGATIVE_AMOUNT", "Amount must be greater or equal than 0", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CLOUDSAFEDEBIT_VALUEERROR_ISREFUND = new MessageCode("VLD_CLOUD_CLOUDSAFEDEBIT_VALUEERROR_ISREFUND", "IsRefund value is invalid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CLOUDSAFEDEBIT_FAILED = new MessageCode("VLD_CLOUD_CLOUDSAFEDEBIT_FAILED", "An error occurred during provider service call", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_USERLOGGED_CANT_SET_AUTORECHARGE = new MessageCode("ERR_CLOUD_USERLOGGED_CANT_SET_AUTORECHARGE", "UserId {0} can't set autorecharge for CloudComputingId {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_AVAILABLEBALANCE_GREATERTHAN_LOWCREDITAMOUNTALERT = new MessageCode("ERR_CLOUD_AVAILABLEBALANCE_GREATERTHAN_LOWCREDITAMOUNTALERT", "The credit of {0} is greater than low minimun amount of {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_AUTORECHARGE_NOT_ENABLED = new MessageCode("ERR_CLOUD_AUTORECHARGE_NOT_ENABLED", "CloudComputing id:{0} not have AutoRecharge enabled or credit to recharge valued", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_AUTORECHARGE_API_FOLDER_INVALID = new MessageCode("ERR_CLOUD_AUTORECHARGE_API_FOLDER_INVALID", " Folder Api not work", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_AUTORENEW_BLOCKED = new MessageCode("ERR_CLOUD_AUTORENEW_BLOCKED", "CloudComputing id:{0} has blocked AutoRecharge system", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_AUTORENEW_NOT_EVADED_RENEW_ORDER = new MessageCode("ERR_CLOUD_AUTORENEW_NOT_EVADED_RENEW_ORDER", "CloudComputing id:{0} has a pending Renew Order not evaded", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_AUTORENEW_VALIDATION_CBA_FAILED = new MessageCode("ERR_CLOUD_AUTORENEW_VALIDATION_CBA_FAILED", "CBA validation failed [OrderId:{0}, ServiceId:{1}, Error:{2}]", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_AUTORENEW_DISABLED_OR_NOT_EXISTS = new MessageCode("ERR_CLOUD_AUTORENEW_DISABLED_OR_NOT_EXISTS", "CloudComputing id:{0} has disabled or not exists AutoRecharge system", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_CLOUDCOMPUTING_NOT_HAVE_ORDER = new MessageCode("ERR_CLOUD_CLOUDCOMPUTING_NOT_HAVE_ORDER", "CloudComputing id:{0} not have the order id:{1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_CLOUDCOMPUTING_NOT_EXISTS = new MessageCode("ERR_CLOUD_CLOUDCOMPUTING_NOT_EXISTS", "CloudComputing id:{0} not exists", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_NULL_REQUEST = new MessageCode("VLD_CLOUD_CREDITNOTIFICATION_NULL_REQUEST", "Request not valid or empty", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_EVENTGUID_REQUIRED = new MessageCode("VLD_CLOUD_CREDITNOTIFICATION_EVENTGUID_REQUIRED", "Event guid required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_EVENTDATE_REQUIRED = new MessageCode("VLD_CLOUD_CREDITNOTIFICATION_EVENTDATE_REQUIRED", "Event date and time required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_USERNAME_REQUIRED = new MessageCode("VLD_CLOUD_CREDITNOTIFICATION_USERNAME_REQUIRED", "UserName required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_USERNAME_NOTVALID = new MessageCode("VLD_CLOUD_CREDITNOTIFICATION_USERNAME_NOTVALID", "Unable to find valid user name in cloud service data", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_SERVICE_NOTACTIVE = new MessageCode("VLD_CLOUD_CREDITNOTIFICATION_SERVICE_NOTACTIVE", "Cloud service is not active", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_ANAGRAFICA_NOTVALID = new MessageCode("VLD_CLOUD_CREDITNOTIFICATION_ANAGRAFICA_NOTVALID", "Unable to retrieve valid anagrafica", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_THRESHOLD_REQUIRED = new MessageCode("VLD_CLOUD_CREDITNOTIFICATION_THRESHOLD_REQUIRED", "AutorRecharge Amount required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_AUTORECHARGE_AMOUNT_REQUIRED = new MessageCode("VLD_CLOUD_CREDITNOTIFICATION_THRESHOLD_REQUIRED", "ThresholdCredit required", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREDITNOTIFICATION_GENERIC = new MessageCode("ERR_CLOUD_CREDITNOTIFICATIONE_GENERIC", "Error while sending credit notification", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREDITNOTIFICATION_MAKE_AUTORECHARGE = new MessageCode("ERR_CLOUD_CREDITNOTIFICATION_MAKE_AUTORECHARGE", "Error while calling MakeAutoRecharge Workflow. Details: '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_CREDITNOTIFICATION_CLOUDNOTFOUND = new MessageCode("ERR_CLOUD_CREDITNOTIFICATION_CLOUDNOTFOUND", "Cloud service not found for UserName {0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREDITNOTIFICATION_LOGIN_NOTFOUND = new MessageCode("ERR_CLOUD_CREDITNOTIFICATION_LOGIN_NOTFOUND", "Login not found for IDLogin {0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREDITNOTIFICATION_ANAGRAFICA_NOTFOUND = new MessageCode("ERR_CLOUD_CREDITNOTIFICATION_ANAGRAFICA_NOTFOUND", "Anagrafica not found for IDLogin {0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREDITNOTIFICATION_CUSTOMERDETAILS_NOTFOUND = new MessageCode("ERR_CLOUD_CREDITNOTIFICATION_CUSTOMERDETAILS_NOTFOUND", "Customer details not found for IDLogin {0} and IDAnagrafica {1}'", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_CANT_SET_AUTORECHARGE_DEVICEID_NOT_VALUED = new MessageCode("ERR_CLOUD_CANT_SET_AUTORECHARGE_DEVICEID_NOT_VALUED", "Set Autorecharge failed for CloudComputing {0}, DeviceId null", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CANT_SET_AUTORECHARGE_THRESHOLD_NOT_VALUED = new MessageCode("ERR_CLOUD_CANT_SET_AUTORECHARGE_THRESHOLD_NOT_VALUED", "Set Autorecharge failed for CloudComputing {0}, Threshold null", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CANT_SET_AUTORECHARGE_CREDITTORECHARGE_NOT_VALUED = new MessageCode("ERR_CLOUD_CANT_SET_AUTORECHARGE_CREDITTORECHARGE_NOT_VALUED", "Set Autorecharge failed for CloudComputing {0}, CreditToRecharge null", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREDITNOTIFICATION_EMAIL_MISSING = new MessageCode("ERR_CLOUD_CREDITNOTIFICATION_EMAIL_MISSING", "Unable to get a valid email address", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_THRESHOLD_MIN_VALUE = new MessageCode("ERR_CLOUD_THRESHOLD_MIN_VALUE", "Minimun threshold limit is {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREDITTORECHARGE_MIN_VALUE = new MessageCode("ERR_CLOUD_CREDITTORECHARGE_MIN_VALUE", "Minimun credit recharge limit is {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_ORDER_CUSTOMER_EMAIL_BLACKLISTED = new MessageCode("ERR_CLOUD_ORDER_CUSTOMER_EMAIL_BLACKLISTED", "Customer {0} is registered with a blacklisted email {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ORDER_CUSTOMER_DOMAIN_BLACKLISTED = new MessageCode("ERR_CLOUD_ORDER_CUSTOMER_DOMAIN_BLACKLISTED", "Customer {0} is registered with a blacklisted email domain {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ORDER_CUSTOMER_PHONE_BLACKLISTED = new MessageCode("ERR_CLOUD_ORDER_CUSTOMER_PHONE_BLACKLISTED", "Customer {0} is registered with a blacklisted phone number {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ORDER_CUSTOMER_MOBILE_BLACKLISTED = new MessageCode("ERR_CLOUD_ORDER_CUSTOMER_MOBILE_BLACKLISTED", "Customer {0} is registered with a blacklisted mobile phone number {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_ORDER_CUSTOMER_FAX_BLACKLISTED = new MessageCode("ERR_CLOUD_ORDER_CUSTOMER_FAX_BLACKLISTED", "Customer {0} is registered with a blacklisted fax number {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_MULTIPLE_USER_CREATED = new MessageCode("ERR_CLOUD_MULTIPLE_USER_CREATED", "Cannot process order for login {0} because there are {1} users created. Please clean users before continue.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUD_EXPIRE_DEVICE_NOTIFICATION = new MessageCode("ERR_CLOUD_EXPIRE_DEVICE_NOTIFICATION", "Error during operation: {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CLOUD_ENDLESSUSERS_MISSING_FILTER = new MessageCode("VLD_CLOUD_ENDLESSUSERS_MISSING_FILTER", "Request not valid, you need to specify at least one parameter between UserId and Pagination", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_ENDLESSUSERS_NULL_REQUEST = new MessageCode("VLD_CLOUD_ENDLESSUSERS_NULL_REQUEST", "Request not valid or empty", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_ENDLESSUSERS_MISSINGNOTE = new MessageCode("ERR_CLOUD_ENDLESSUSERS_MISSINGNOTE", "Request not valid, Note parameter not found", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUD_ENDLESSUSERS_MISSINGOPERATOR = new MessageCode("ERR_CLOUD_ENDLESSUSERS_MISSINGOPERATOR", "Request not valid, OperatorName parameter not found", MessageCode.enMessageType.Error);

        #region Abuse
        public static MessageCode ERR_CLOUD_ABUSE_USER_NOT_FOUND_IN_CLOUDCOMPUTING = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_USER_NOT_FOUND_IN_CLOUDCOMPUTING", "Error while getting user", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_GENERIC", "Error while getting cloud abuse", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_GENERIC_IPS = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_GENERIC_IPS", "Error while getting cloud abuse {0} ips", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_GENERIC_NOTES = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_GENERIC_NOTES", "Error while getting cloud abuse {0} notes", MessageCode.enMessageType.Error));

        public static MessageCode ERR_CLOUD_ABUSE_IP_MISSING = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_IP_MISSING", "Error while inserting new abuse ip", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_BODY_NULL = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_BODY_NULL", "Request body NULL", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_IDSEGNALAZIONE_LESS_ZERO = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_IDSEGNALAZIONE_LESS_ZERO", "IDSegnalazione must be greater than 0", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_IPADDRESS_WRONG_FORMAT = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_IPADDRESS_WRONG_FORMAT", "IPAddress must be valid ip address", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_IDSTATOSEGNALAZIONE_ENUM_NOT_DEFINED = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_IDSTATOSEGNALAZIONE_ENUM_NOT_DEFINED", "IDStatoSegnalazione must be a valid status: '{0}' is not a valid value", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_DATACREAZIONE_WRONG_RANGE = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_DATACREAZIONE_WRONG_RANGE", "DataCreazione.From must be less than DataCreazione.To", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_DATE_IN_FUTURE = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_DATE_IN_FUTURE", "Cannot see the furure man...", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_PAGINATION_WRONG_OPT = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_PAGINATION_WRONG_OPT", "Wrong pagination option: PageNum and PageSize must be greater than 0", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SORTING_WRONG_OPT = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SORTING_WRONG_OPT", "Wrong sorting option: Invalid properties : {0}", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_LOGIN_WRONG = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_LOGIN_WRONG", "Login is not valid", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_USERNAME_WRONG = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_USERNAME_WRONG", "Username is not valid", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_IDSEGNALAZIONE_NULL = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_IDSEGNALAZIONE_NULL", "ID Segnalazione is missing", MessageCode.enMessageType.Error));

        public static MessageCode ERR_CLOUD_ABUSE_IP_ID_MISSING = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_IP_ID_MISSING", "ID IP is missing", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_IP_ID_WRONG = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_IP_ID_WRONG", "ID IP is wrong", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_IP_DATACENTER_MISSING = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_IP_DATACENTER_MISSING", "Datacenter is missing", MessageCode.enMessageType.Error));

        public static MessageCode ERR_CLOUD_ABUSE_NOTA_MISSING = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_NOTA_MISSING", "Nota is missing", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_NOTA_ID_MISSING = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_NOTA_ID_MISSING", "ID Nota is missing", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_NOTA_TEXT_MISSING = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_NOTA_TEXT_MISSING", "Text nota is missing", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_NOTA_OPERATORE_MISSING = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_NOTA_OPERATORE_MISSING", "Nota Operatore is missing", MessageCode.enMessageType.Error));

        public static MessageCode ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_GENERIC", "Error while posting abuse cloud", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_PUT_ABUSE_CLOUD_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_PUT_ABUSE_CLOUD_GENERIC", "Error while putting abuse cloud", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_DELETE_ABUSE_CLOUD_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_DELETE_ABUSE_CLOUD_GENERIC", "Error while deleting abuse cloud", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_PUT_ABUSE_CLOUD_IP_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_PUT_ABUSE_CLOUD_IP_GENERIC", "Error while putting abuse cloud ip", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_IP_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_IP_GENERIC", "Error while posting abuse cloud ip", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_DELETE_ABUSE_CLOUD_IP_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_DELETE_ABUSE_CLOUD_IP_GENERIC", "Error while deleting abuse cloud ip", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_PUT_ABUSE_CLOUD_NOTE_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_PUT_ABUSE_CLOUD_NOTE_GENERIC", "Error while putting abuse cloud note", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_NOTE_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_NOTE_GENERIC", "Error while posting abuse cloud note", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_DELETE_ABUSE_CLOUD_NOTE_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_DELETE_ABUSE_CLOUD_NOTE_GENERIC", "Error while deleting abuse cloud note", MessageCode.enMessageType.Error));

        public static MessageCode ERR_CLOUD_ABUSE_SET_USER_SUSPENDED_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_SET_USER_SUSPENDED_GENERIC", "Error while setting user suspended", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SET_USER_SUSPENDED_ID_SEGNALAZIONE_NOT_VALID = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SET_USER_SUSPENDED_ID_SEGNALAZIONE_NOT_VALID", "IDSegnalazione is not valid", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SET_BLOCKVM_ID_SEGNALAZIONE_NOT_VALID = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SET_BLOCKVM_ID_SEGNALAZIONE_NOT_VALID", "IDSegnalazione is not valid", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SET_USER_SUSPENDED_SERVICE_STATUS_NOT_VALID = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SET_USER_SUSPENDED_SERVICE_STATUS_NOT_VALID", "User has not valid service status. Expected active cloud computing service.", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SET_USER_STATUS_NOT_VALID = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SET_USER_STATUS_NOT_VALID", "User has not valid status. Expected active user.", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_WRONG_TICKET_TYPE = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_WRONG_TICKET_TYPE", "Wrong Ticket Type", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_INVALID_OPERATION = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_INVALID_OPERATION", "Cannot set status {0} to abuse id {1}.", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SEGNALAZIONE_NOT_OPEN = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SEGNALAZIONE_NOT_OPEN", "Segnalazione is not Open", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SEND_MAIL_ID_SEGNALAZIONE_NOT_VALID = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SEND_DETTAGLIO_ID_SEGNALAZIONE_NOT_VALID", "IDSegnalazione is not valid", MessageCode.enMessageType.Error));

        public static MessageCode VLD_CLOUD_ABUSE_SEND_MAIL_USER_NOT_VALID = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SEND_DETTAGLIO_USER_NOT_VALID", "User is not valid", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SEND_MAIL_COMPANY_ID_NOT_VALID = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SEND_DETTAGLIO_COMPANY_ID_NOT_VALID", "Company ID is not valid", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SEND_MAIL_IPS_NOT_VALID = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SEND_DETTAGLIO_IPS_NOT_VALID", "IP list is not valid", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_SEND_MAIL_ALREADY_SENT = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_SEND_MAIL_ALREADY_SENT", "Mail is already sent", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_MAIL_NOT_SENT = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_MAIL_NOT_SENT", "Mail not sent", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_ABUSE_WRONG_STATE = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_WRONG_STATE", "Abuse state is not valid {0}", MessageCode.enMessageType.Error));
        public static MessageCode VLD_CLOUD_USER_WRONG_STATE = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_USER_WRONG_STATE", "User state is not valid {0}", MessageCode.enMessageType.Error));

        public static MessageCode ERR_CLOUD_ABUSE_POST_ASKME_GENERIC = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_POST_ASKME_GENERIC", "Abuse Askme Error", MessageCode.enMessageType.Error));

        public static MessageCode ERR_CLOUD_ABUSE_ASKMETICKETID_ALREADY_PRESENT = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_ASKMETICKETID_ALREADY_PRESENT", "Abuse Askme Ticket Already Present", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_ASKMETICKETID_NOT_PRESENT = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_ASKMETICKETID_NOT_PRESENT", "Abuse Askme Ticket Not Present", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_ASKMETICKETID_NOT_EXISTS = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_ASKMETICKETID_NOT_EXISTS", "Abuse Askme Ticket Not Exists", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_DETAIL_MISSING = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUD_ABUSE_DETAIL_MISSING", "Dettaglio is missing", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_ALREADY_DELETED = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_ALREADY_DELETED", "Segnalazione has already been deleted", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_DELETED = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_DELETED", "Segnalazione has been deleted", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_IP_ALREADY_DELETED = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_IP_ALREADY_DELETED", "Segnalazione IP has already been deleted", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_NOTA_ALREADY_DELETED = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_NOTA_ALREADY_DELETED", "Segnalazione Nota has already been deleted", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_NOTA_ID_WRONG = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_NOTA_ID_WRONG", "Segnalazione Nota ID is wrong", MessageCode.enMessageType.Error));
        public static MessageCode ERR_CLOUD_ABUSE_ALREADY_OPEN_SAME_ORDER = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_ABUSE_ALREADY_OPEN_SAME_ORDER", "There's already 1an open abuse for order id {0}", MessageCode.enMessageType.Error));

        public static MessageCode ERR_CLOUD_GET_CLOUDBALANCERESULT_FAILED = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUD_GET_CLOUDBALANCERESULT_FAILED", "Failed to load user's BalanceResult information.", MessageCode.enMessageType.Error));

        private static MessageCode InternalAddToMessageCodeRep(MessageCode messageCode)
        {
            return MessageCodesRepository<MessageCode>.Add(messageCode.Code, messageCode);
        }
        #endregion

        #region Flexible Contracts

        public static readonly MessageCode ERR_FLEXIBLECONTRACT_GENERIC_ERROR = InternalAddToMessageCodeRep(new MessageCode("ERR_FLEXIBLECONTRACT_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_BODY_NULL = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_BODY_NULL", "Request body cannot be null and UserId and Action are required.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_LOGIN_NULL = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_LOGIN_NULL", "Login cannot be null.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_INVALID_PAYMENT_TYPE = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_INVALID_PAYMENT_TYPE", "PaymentTypeId must either be 116, 117, 118 or 120.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_INVALID_PAGING = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_INVALID_PAGING", "Invalid paging parameters: pageNum must be defined, pageSize must be defined and greater than zero.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_INVALID_CONTRACT_STATUS_FILTER = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_INVALID_CONTRACT_STATUS_FILTER", "ContractStatusFilter can only be either null, 0, 1 or 2.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_INVALID_UPDATE_STATUS = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_INVALID_UPDATE_STATUS", "StatusID can only be 2 (Activated) or 3 (Deleted)", MessageCode.enMessageType.Error));

        public static readonly MessageCode VLD_SETFLEXIBLECONTRACT_BODY_NULL = InternalAddToMessageCodeRep(new MessageCode("VLD_SETFLEXIBLECONTRACT_BODY_NULL", "Request body cannot be null.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_SETFLEXIBLECONTRACT_INVALID_CHANGE_TYPE = InternalAddToMessageCodeRep(new MessageCode("VLD_SETFLEXIBLECONTRACT_INVALID_CHANGE_TYPE", "Invalid change type.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER = InternalAddToMessageCodeRep(new MessageCode("VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER", "Invalid parameter: {0}", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_SETFLEXIBLECONTRACT_CANNOT_UPDATE_USER_PRICELIST = InternalAddToMessageCodeRep(new MessageCode("VLD_SETFLEXIBLECONTRACT_CANNOT_UPDATE_USER_PRICELIST", "An error occurred in user pricelistid update (userid={0})", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_CLOUDCOMPUTINGC004_ALREADY_EXISTS = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUDCOMPUTINGC004_ALREADY_EXISTS", "A record related to this OrderID in CLOUDCOMPUTING_C004_E already exists.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_CLOUDCOMPUTINGC004_NON_EXISTING = InternalAddToMessageCodeRep(new MessageCode("VLD_CLOUDCOMPUTINGC004_NON_EXISTING", "Specified CloudComputing_C004_E record does not exist.", MessageCode.enMessageType.Error));

        /* RAISED BY USP */
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_NON_EXISTING_CLOUD_COMPUTING = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_NON_EXISTING_CLOUD_COMPUTING", "Specified Cloud Computing does not exist.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_NON_EXISTING_CLOUD_COMPUTING_USERID = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_NON_EXISTING_CLOUD_COMPUTING_USERID", "Cloud Computing does not exist for specified UserID.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_ALREADY_EXISTS = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_ALREADY_EXISTS", "Flexible Contract already exists.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_NON_EXISTING_USERID = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_NON_EXISTING_USERID", "Flexible Contract does not exist for specified UserID.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_INVALID_ACTION = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_INVALID_ACTION", "Flexible Contract Action is invalid.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_BILLING_INFO_MISSING = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_BILLING_INFO_MISSING", "BillingDay and BillingHour are required.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_REASON_MISSING = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_REASON_MISSING", "Reason is requried.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_NON_EXISTING_ID = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_NON_EXISTING_ID", "Flexible Contract does not exist for specified ID.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_SAME_STATUS = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_SAME_STATUS", "Flexible Contract is already in specified Status.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_CANNOT_ACTIVATED = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_CANNOT_ACTIVATED", "Flexible Contract cannot Activated. It must be in Activating status and activation status must be SetupCloudCompleted.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_FLEXIBLECONTRACT_CANNOT_DELETED = InternalAddToMessageCodeRep(new MessageCode("VLD_FLEXIBLECONTRACT_CANNOT_DELETED", "Flexible Contract cannot Deleted. His activations status must be SetupCloudCompleted or Completed.", MessageCode.enMessageType.Error));

        #endregion

        public static readonly MessageCode VLD_SETORDERDETAILS_BODY_NULL = InternalAddToMessageCodeRep(new MessageCode("VLD_SETORDERDETAILS_BODY_NULL", "Request body cannot be null.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_SETORDERDETAILS_INVALID_ORDER_USER = InternalAddToMessageCodeRep(new MessageCode("VLD_SETORDERDETAILS_INVALID_ORDER_USER", "Invalid UserId for the supplied OrderId.", MessageCode.enMessageType.Error));

        public static readonly MessageCode ERR_SETORDERDETAILS_EXPECTEDAMOUNT_DIFFERS_FROM_BILLINGREPORTSUM = InternalAddToMessageCodeRep(new MessageCode("ERR_SETORDERDETAILS_EXPECTEDAMOUNT_DIFFERS_FROM_BILLINGREPORTSUM", "Expected amount differs from the Billing Reports Sum: Eccedenza = {0}, Order = {1}, Report = {2}", MessageCode.enMessageType.Error));
        public static readonly MessageCode ERR_SETORDERDETAILS_APIFATTURAZIONECLOUD_KO = InternalAddToMessageCodeRep(new MessageCode("ERR_SETORDERDETAILS_APIFATTURAZIONECLOUD_KO", "ApiFatturazioneCloud KO: {0}", MessageCode.enMessageType.Error));

        public static MessageCode ERR_CLOUD_GET_CHANGEDSERVICES_FAILED = new MessageCode("ERR_CLOUD_GET_CHANGEDSERVICES_FAILED", "Error while trying to get cloud changed services", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_COMMITMENTS_FAILED = new MessageCode("ERR_CLOUD_GET_COMMITMENTS_FAILED", "Error while trying to get commitments", MessageCode.enMessageType.Error);
        
        public static MessageCode ERR_CLOUD_COUPON_FREETRIAL_CONSTRAINT_ACTIVE_SERVICE = new MessageCode("ERR_CLOUD_COUPON_FREETRIAL_CONSTRAINT_ACTIVE_SERVICE", "User already has active cloud services", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_COUPON_FREETRIAL_CONSTRAINTS_INACTIVITY_MONTHS = new MessageCode("ERR_CLOUD_COUPON_FREETRIAL_CONSTRAINTS_INACTIVITY_MONTHS", "The set amount of months to use the coupon has not yet passed", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_CLOUDCOMPUTINGC004_ORDERDATA_RETRIEVE_FAILED = InternalAddToMessageCodeRep(new MessageCode("ERR_CLOUDCOMPUTINGC004_ORDERDATA_RETRIEVE_FAILED", "The GetOrderDataCloudComputing_C004_E method failed to retrieve data, order.IDConguagliOrdiniCommerciali = {0}", MessageCode.enMessageType.Error));

        #region Inactive Users

        public static MessageCode ERR_CLOUD_INACTIVE_USERS_GENERIC = new MessageCode("ERR_CLOUD_INACTIVE_USERS_GENERIC", "Error while performing cloud inactive users management: {0}", MessageCode.enMessageType.Error);

        #endregion

        #region SD_Migration

        public static readonly MessageCode ERR_SD_MIGRATION_GENERIC_ERROR = InternalAddToMessageCodeRep(new MessageCode("ERR_SD_MIGRATION_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error));
        public static readonly MessageCode ERR_SD_MIGRATION_VALIDATION = new MessageCode("ERR_SD_MIGRATION_VALIDATION", "Validation error: {0}", MessageCode.enMessageType.Error);

        #endregion

        #region PleskTuxCare

        public static readonly MessageCode ERR_PLESKTUXCARE_GENERIC_ERROR = InternalAddToMessageCodeRep(new MessageCode("ERR_PLESKTUXCARE_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error));
        public static readonly MessageCode VLD_PLESKTUXCARE_INVALID_REQUEST = InternalAddToMessageCodeRep(new MessageCode("VLD_PUTPLESKTUXCARE_INVALID_REQUEST", "Invalid Request: {0}", MessageCode.enMessageType.Error));

        #endregion
    }
}
