namespace Aruba
{
    public class MessageCodesSms
    {
        public static MessageCode ERR_SMS_GET_EXISTING_SMS_PROFILES_FAILED = new MessageCode("ERR_SMS_GET_EXISTING_SMS_PROFILES_FAILED", "Error encountered while getting existing SMS profiles.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_GET_SMS_PROFILE_BY_ID_FAILED = new MessageCode("ERR_SMS_GET_SMS_PROFILE_BY_ID_FAILED", "Error encountered while getting SMS profile by ID.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_GET_SMS_UPDATE_PWD_FAILED = new MessageCode("ERR_SMS_GET_SMS_UPDATE_PWD_FAILED", "Error encountered while updating password.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SMS_SAVEORDER_SALESAREA_NOTFOUND = new MessageCode("ERR_SMS_SAVEORDER_SALESAREA_NOTFOUND", "Requested sales area was not found: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SAVEORDER_ARTICLEMAPPING_NOTFOUND = new MessageCode("ERR_SMS_SAVEORDER_ARTICLEMAPPING_NOTFOUND", "Technorail mapping for requested product was not found: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SAVEORDER_ARTICLEMAPPING_INCOMPLETE = new MessageCode("ERR_SMS_SAVEORDER_ARTICLEMAPPING_INCOMPLETE", "Technorail mapping for requested product has incomplete data: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SAVEORDER_FAILED = new MessageCode("ERR_SMS_SAVEORDER_FAILED", "Error encountered while saving SMS order.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SAVEORDER_BILLMAPPING_NOTFOUND = new MessageCode("ERR_SMS_SAVEORDER_BILLMAPPING_NOTFOUND", "BillID mapping for requested article variant was not found: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SAVEORDER_ORDERMAPPING_FAILED = new MessageCode("ERR_SMS_SAVEORDER_ORDERMAPPING_FAILED", "Unable to map CustomerOrder to SmsOrder.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SAVEORDER_ARTICLEVARIANTDETIALS_NOTFOUND = new MessageCode("ERR_SMS_SAVEORDER_ARTICLEVARIANTDETIALS_NOTFOUND", "Details for requested article variant were not found: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SAVEORDER_SENDMAIL_GETCUSTOMERDATA_FAILED = new MessageCode("ERR_SMS_SAVEORDER_SENDMAIL_GETCUSTOMERDATA_FAILED", "Unable to retrieve customer data: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SAVEORDER_SENDMAIL_FAILED = new MessageCode("ERR_SMS_SAVEORDER_SENDMAIL_FAILED", "Error encountered while sending SMS order confirmation.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_EXPIRATIONALERT_SENDMAIL_FAILED = new MessageCode("ERR_SMS_EXPIRATIONALERT_SENDMAIL_FAILED", "Error encountered while sending SMS expiration alert.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_ACTIVATIONREMINDER_SENDMAIL_FAILED = new MessageCode("ERR_SMS_ACTIVATIONREMINDER_SENDMAIL_FAILED", "Error encountered while sending SMS activation reminder.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_ENCRYPT_TRENDOO_PASSWORDS_FAILED = new MessageCode("ERR_SMS_ENCRYPT_TRENDOO_PASSWORDS_FAILED", "Error encountered while encrypting Trendoo passwords.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ORDERELEMENTS_REQUIRED = new MessageCode("VLD_ORDERELEMENTS_REQUIRED", "The order creation failed because there are no order elements", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SIGNATURE_CONTRACT_MISSING = new MessageCode("VLD_SIGNATURE_CONTRACT_MISSING", "The contract {0} is missing or not signed", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SMS_SYNC_TRENDOO_PROFILE_SYNC_LAST_USE_DATE_FAILURE = new MessageCode("ERR_SMS_SYNC_TRENDOO_PROFILE_SYNC_LAST_USE_DATE_FAILURE", "Error during synchronization of last use date in Trendoo profiles. See workflow result for detailed info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SYNC_TRENDOO_PROFILE_PROCESS_FAILURE = new MessageCode("ERR_SMS_SYNC_TRENDOO_PROFILE_PROCESS_FAILURE", "General processing error encountered while synchronization of Trendoo profiles.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_CHECK_ADMIN_SMS_PROCESS_FAILURE = new MessageCode("ERR_SMS_CHECK_ADMIN_SMS_PROCESS_FAILURE", "General processing error encountered while checking sending SMS from trendoo admin account.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_SENDACTIVATIONCODE_FAILED = new MessageCode("ERR_SMS_SENDACTIVATIONCODE_FAILED", "Error in sms send Activation Codes", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_RESENDACTIVATIONCODE_FAILED = new MessageCode("ERR_SMS_RESENDACTIVATIONCODE_FAILED", "Error in sms resend Activation Codes", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_ACTIVATION_PROFILE_FAILED = new MessageCode("ERR_SMS_ACTIVATION_PROFILE_FAILED", "Error during activation Trendoo profile", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_WRONG_ACTIVATION_CODE = new MessageCode("ERR_SMS_WRONG_ACTIVATION_CODE", "The activation of Trendoo profile failed because of wrong activation code", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_WRONG_PROFILE_NAME = new MessageCode("ERR_SMS_WRONG_PROFILE_NAME", "The activation of Trendoo profile failed because of wrong profile name", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_CLEARCREDIT_EXPIREDPROFILE_PROCESS_FAILURE = new MessageCode("ERR_SMS_CLEARCREDIT_EXPIREDPROFILE_PROCESS_FAILURE", "General processing error encountered while clearing credits of expired profiles.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_CLEARCREDIT_EXPIREDPROFILE_PROFILE_FAILURE = new MessageCode("ERR_SMS_CLEARCREDIT_EXPIREDPROFILE_PROFILE_FAILURE", "Error encountered while clearing credits of specific profile. See workflow result for detailed info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_GET_OPERATOR_SMS_DETAIL_FAILED = new MessageCode("ERR_SMS_GET_OPERATOR_SMS_DETAIL_FAILED", "Error encountered while getting sms operator detail.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_CHECK_MOBYT_PROFILES_STATUS_FAILURE = new MessageCode("ERR_SMS_CHECK_MOBYT_PROFILES_STATUS_FAILURE", "Error encountered while checking status of mobyt profiles. See workflow result for detailed info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_IDSMSMOBYT_INVALID = new MessageCode("ERR_SMS_IDSMSMOBYT_INVALID", "Error encountered while trying to update trendoo, because IdSmsMobyt provided was not valid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_TRENDOO_NOTPROVIDED = new MessageCode("ERR_SMS_TRENDOO_NOTPROVIDED", "Error encountered while trying to update trendoo. Trendoo configuration values not provided.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_SMS_INTERNAL_PAYMENT_NOTIFICATION_FAILURE = new MessageCode("ERR_SMS_INTERNAL_PAYMENT_NOTIFICATION_FAILURE", "Error encountered while sending internal email payment notification. See workflow result for detailed info.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SMS_UPDATE_TRENDOO_SUBACCOUNT_ID_FAILURE = new MessageCode("ERR_SMS_UPDATE_TRENDOO_SUBACCOUNT_ID_FAILURE", "General processing error encountered while update subaccount ids of trendoo profilies.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SMS_GET_CHECK_USER_ALLOWED_FAILED = new MessageCode("ERR_SMS_GET_CHECK_USER_ALLOWED_FAILED", "Error encountered while checking if sms user is allowed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_CUSTOMER_EMAIL_BLACKLISTED = new MessageCode("ERR_SMS_CUSTOMER_EMAIL_BLACKLISTED", "Customer {0} is registered with a blacklisted email {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_CUSTOMER_DOMAIN_BLACKLISTED = new MessageCode("ERR_SMS_CUSTOMER_DOMAIN_BLACKLISTED", "Customer {0} is registered with a blacklisted email domain {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_CUSTOMER_PHONE_BLACKLISTED = new MessageCode("ERR_SMS_CUSTOMER_PHONE_BLACKLISTED", "Customer {0} is registered with a blacklisted phone number {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_CUSTOMER_MOBILE_BLACKLISTED = new MessageCode("ERR_SMS_CUSTOMER_MOBILE_BLACKLISTED", "Customer {0} is registered with a blacklisted mobile phone number {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_CUSTOMER_FAX_BLACKLISTED = new MessageCode("ERR_SMS_CUSTOMER_FAX_BLACKLISTED", "Customer {0} is registered with a blacklisted fax number {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SMS_GET_AUTORENEW_PACKAGE = new MessageCode("ERR_SMS_GET_AUTORENEW_PACKAGE", "Error encountered while getting SMS packages.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMS_AUTORENEW_FAILED = new MessageCode("ERR_SMS_AUTORENEW_FAILED", "Error encountered while trying create Sms automatic renewals.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PUT_SMS_AUTOMATIC_RENEWAL_REQUIRED = new MessageCode("VLD_PUT_SMS_AUTOMATIC_RENEWAL_REQUIRED", "Passing argument cannot be null", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PUT_SMS_AUTOMATIC_RENEWAL_ENABLE_PARAM_REQUIRED = new MessageCode("VLD_PUT_SMS_AUTOMATIC_RENEWAL_ENABLE_PARAM_REQUIRED", "Autorenew and device parameters are required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PUT_SMS_AUTOMATIC_RENEWAL_ENABLE_PARAM_INVALID = new MessageCode("VLD_PUT_SMS_AUTOMATIC_RENEWAL_ENABLE_PARAM_INVALID", "Some autorenew or device parameters are invalid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PUT_SMS_AUTOMATIC_RENEWAL_WRONG_OWNER = new MessageCode("VLD_PUT_SMS_AUTOMATIC_RENEWAL_WRONG_OWNER", "Current user isn't owner of sms profile", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PUT_SMS_AUTOMATIC_RENEWAL_PACKAGE_OR_QUANTITY_NOT_EXISTS = new MessageCode("VLD_PUT_SMS_AUTOMATIC_RENEWAL_PACKAGE_OR_QUANTITY_NOT_EXISTS", "Wrong package or quantity value", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PUT_SMS_AUTOMATIC_RENEWAL_SENDMAIL_FAILED = new MessageCode("ERR_PUT_SMS_AUTOMATIC_RENEWAL_SENDMAIL_FAILED", "Error encountered while sending autorecharge change notification.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMSMIGRATION_DISABLEAUTORECHARGE_FAILED = new MessageCode("ERR_SMSMIGRATION_DISABLEAUTORECHARGE_FAILED", "Error encountered while disable autorecharge after migration.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMSMIGRATION_DISABLEAUTORECHARGE_PROCESSINGINCOMPLETE = new MessageCode("ERR_SMSMIGRATION_DISABLEAUTORECHARGE_PROCESSINGINCOMPLETE", "One (or more) of the processings failed due to an error. Check Result for more details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMSMIGRATION_DISMISSNATURALPERSON_FAILED = new MessageCode("ERR_SMSMIGRATION_DISMISSNATURALPERSON_FAILED", "Error encountered while dismiss profile of phisical person.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMSMIGRATION_DISMISSNATURALPERSON_PROCESSINGINCOMPLETE = new MessageCode("ERR_SMSMIGRATION_DISMISSNATURALPERSON_PROCESSINGINCOMPLETE", "One (or more) of the processings failed due to an error. Check Result for more details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMSMIGRATION_CLEARPROFILCREDIT_FAILED = new MessageCode("ERR_SMSMIGRATION_CLEARPROFILCREDIT_FAILED", "Error encountered while clear sms credit for IdSmsProfile: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMSMIGRATION_CLEARPROFILCREDIT_REMOTEREQUESTFAILED = new MessageCode("ERR_SMSMIGRATION_CLEARPROFILCREDIT_REMOTEREQUESTFAILED", "Error encountered while request to remote method: {0}. Parameter: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMSMIGRATION_CLEARPROFILCREDIT_GENERALEXCEPTION = new MessageCode("ERR_SMSMIGRATION_CLEARPROFILCREDIT_GENERALEXCEPTION", "Error encountered while clear sms credit for IdSmsProfile: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SMSMIGRATION_CLEARPROFILCREDIT_SUBACCOUNTNOTEXISTS = new MessageCode("ERR_SMSMIGRATION_CLEARPROFILCREDIT_SUBACCOUNTNOTEXISTS", "SubAccount is null for IdSmsProfile: {0}.", MessageCode.enMessageType.Error);

    }
}