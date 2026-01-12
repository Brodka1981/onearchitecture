using System;

namespace Aruba
{
    public static class MessageCodesCustomer
    {
        public static MessageCode ERR_CUSTOMER_CREATE_FAILED = new MessageCode("ERR_CUSTOMER_INSERT_FAILED", "Error encountered while trying to create customer.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_CREATE_LEGAL_REPRESENTATIVE_FAILED = new MessageCode("ERR_CUSTOMER_CREATE_LEGAL_REPRESENTATIVE_FAILED", "Customer created but an error encountered while trying to create legal representative.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_CUSTOMERS_EMAILS_FAILED = new MessageCode("ERR_CUSTOMER_GET_CUSTOMERS_EMAILS_FAILED", "Customer emails, associated with the inserted data, not found.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_BY_ID_FAILED = new MessageCode("ERR_CUSTOMER_GET_BY_ID_FAILED", "Error encountered while retrieving customer data by id.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_BY_LOGIN_FAILED = new MessageCode("ERR_CUSTOMER_GET_BY_LOGIN_FAILED", "Error encountered while retrieving customer data by login.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_CUSTOMERS = new MessageCode("ERR_CUSTOMER_GET_CUSTOMERS", "Error encountered while retrieving customers.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_CUSTOMER_BYLOGINID = new MessageCode("ERR_CUSTOMER_GET_CUSTOMER_BYLOGINID", "Error encountered while retrieving customer by LoginId.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_PREFERENCES_FAILED = new MessageCode("ERR_CUSTOMER_GET_PREFERENCES_FAILED", "Error encountered while trying to get customer preferences", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_ID_NOT_EXIST = new MessageCode("ERR_CUSTOMER_ID_NOT_EXIST", "Customer with ID {0} does not exist.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_LOGIN_NOT_EXIST = new MessageCode("ERR_CUSTOMER_LOGIN_NOT_EXIST", "Customer with login {0} does not exist.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_FISCAL_CODE_NOT_EXIST = new MessageCode("ERR_CUSTOMER_FISCAL_CODE_NOT_EXIST", "Customer with fiscal code {0} does not exist.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_SECRET_QUESTIONS_FAILED = new MessageCode("ERR_CUSTOMER_GET_SECRET_QUESTIONS_FAILED", "Error encountered while retrieving secret questions.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_LANGUAGE_FAILED = new MessageCode("ERR_CUSTOMER_GET_LANGUAGE_FAILED", "Error encountered while retrieving customer language.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_LANGUAGE_NOT_FOUND = new MessageCode("ERR_CUSTOMER_LANGUAGE_NOT_FOUND", "Language not found for customer with ID {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_VATNUMBERINFO_FAILED = new MessageCode("ERR_CUSTOMER_GET_VATNUMBERINFO_FAILED", "Error encountered while retrieving vat number info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_VATNUMBERINFO_NOT_FOUND = new MessageCode("ERR_CUSTOMER_VATNUMBERINFO_NOT_FOUND", "Vat Number info not found for customer with ID {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_PERSONAL_DATA_ASSOCIATION = new MessageCode("ERR_CUSTOMER_GET_PERSONAL_DATA_ASSOCIATION", "Error while retrieving personal data by taxCodeVatNUmebr {0}.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_GETCOMPANYDIRECTORY_EMPTY = new MessageCode("ERR_CUSTOMER_GETCOMPANYDIRECTORY_EMPTY", "Error encountered while trying get Company, is empty", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GETCOMPANYDIRECTORY_DELETED = new MessageCode("ERR_CUSTOMER_GETCOMPANYDIRECTORY_DELETED", "Error encountered while trying get Compay, cancelled - inactive - ceased - failed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GETCOMPANYDIRECTORY_GENERIC = new MessageCode("ERR_CUSTOMER_GETCOMPANYDIRECTORY_GENERIC", "Error encountered while trying get Compay, Generic", MessageCode.enMessageType.Error);


        public static MessageCode ERR_CUSTOMER_POSTCUSTOMERHINTSREQUEST_FAILED = new MessageCode("ERR_CUSTOMER_POSTCUSTOMERHINTSREQUEST_FAILED", "Error encountered while trying post customer hints request", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_PREFERENCES_UPDATE_FAILED = new MessageCode("ERR_CUSTOMER_PREFERENCES_UPDATE_FAILED", "Error encountered while trying post customer preferences", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_REGISTERCUSTOMERHINTSREQUEST_FAILED = new MessageCode("ERR_CUSTOMER_REGISTERCUSTOMERHINTSREQUEST_FAILED", "Error encountered while trying register customer hints request", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_UPDATE_FAILED = new MessageCode("ERR_CUSTOMER_UPDATE_FAILED", "Error encountered while trying to update customer.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_UPDATEPRICELIST_FAILED = new MessageCode("ERR_CUSTOMER_UPDATEPRICELIST_FAILED", "Error encountered while trying to update customer price list.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_USERNAME_NOT_CORRESPOND = new MessageCode("ERR_CUSTOMER_USERNAME_NOT_CORRESPOND", "Username for customer with ID {0} does not correspond with caller's username {1}.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_GET_CUSTOMER_SUMMARY_FAILED = new MessageCode("ERR_CUSTOMER_GET_CUSTOMER_SUMMARY_FAILED", "Error encountered while retrieving customer summary for ID {0} ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_GET_CUSTOMER_SUMMARY_INVALID_PARAMS = new MessageCode("ERR_CUSTOMER_GET_CUSTOMER_SUMMARY_INVALID_PARAMS", "Customer code and service type are required", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CBA_CHECKACCOUNT_FAILED = new MessageCode("ERR_CBA_CHECKACCOUNT_FAILED", "Error encountered while trying to call CheckAccount on CBA.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_CREATEACCOUNT_FAILED = new MessageCode("ERR_CBA_CREATEACCOUNT_FAILED", "Error encountered while trying to call CreateAccount on CBA.", MessageCode.enMessageType.Error);



        public static MessageCode ERR_BIRTHCITYCODE_NOT_EXISTS = new MessageCode("ERR_BIRTHCITYCODE_NOT_EXISTS", "Error encountered while trying to get CityName from CityCode '{0}' Code not exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_BIRTHCITY_NOT_VALUED = new MessageCode("ERR_BIRTHCITY_NOT_VALUED", "Error encountered while trying to get BirthCityName or BirthCityCode. Both are not valued", MessageCode.enMessageType.Error);

        public static MessageCode ERR_BIRTHCOUNTRYCODE_NOT_EXISTS = new MessageCode("ERR_BIRTHCOUNTRYCODE_NOT_EXISTS", "Error encountered while trying to get CountryName from CountryCode '{0}' Code not exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_BIRTHCOUNTRY_NOT_VALUED = new MessageCode("ERR_BIRTHCOUNTRY_NOT_VALUED", "Error encountered while trying to get BirthCountryName or BirthCountryCode. Both are not valued", MessageCode.enMessageType.Error);
        public static MessageCode ERR_BIRTHPROVINCE_NOT_VALUED = new MessageCode("ERR_BIRTHPROVINCE_NOT_VALUED", "Error encountered while trying to get BirthProvinceCode. Isn't valued", MessageCode.enMessageType.Error);
        public static MessageCode ERR_BIRTHDATE_NOT_VALUED = new MessageCode("ERR_BIRTHPROVINCE_NOT_VALUED", "Error encountered while trying to get BirthDate. Isn't valued", MessageCode.enMessageType.Error);
        public static MessageCode ERR_EXTENDEDDATABIRTH_UPDATE_NOT_ALLOWED = new MessageCode("ERR_EXTENDEDDATABIRTH_UPDATE_NOT_ALLOWED", "Update now allowed of Birth Extended data because all fields are just valued", MessageCode.enMessageType.Error);
        public static MessageCode ERR_COMPANY_LEGL_RAPP_NOT_FOUND = new MessageCode("ERR_COMPANY_LEGL_RAPP_NOT_FOUND", "Update failed because the Legal Rapresetative of the Company was not found", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_CONTACT_DATA_REQUIRED = new MessageCode("VLD_CUSTOMER_CONTACT_DATA_REQUIRED", "Customer contact data is required.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_DATA_DOCUMENTNUMBER_ALREADY_EXISTS = new MessageCode("VLD_CUSTOMER_DATA_DOCUMENTNUMBER_ALREADY_EXISTS", "Customer Document Number already exists.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DATA_FISCALCODE_ALREADY_EXISTS = new MessageCode("VLD_CUSTOMER_DATA_FISCALCODE_ALREADY_EXISTS", "Customer FiscalCode already exists.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DATA_MISSING = new MessageCode("VLD_CUSTOMER_DATA_MISSING", "Customer data are missing", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DATA_NOT_VALID = new MessageCode("VLD_CUSTOMER_DATA_NOT_VALID", "Customer is not valid: {0}. {1}.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DATA_REQUIRED = new MessageCode("VLD_CUSTOMER_DATA_REQUIRED", "Customer data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMERPRICELIST_DATA_REQUIRED = new MessageCode("VLD_CUSTOMERPRICELIST_DATA_REQUIRED", "Customer price list data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS = new MessageCode("VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS", "Customer Tax Code already exists.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DATA_VATNUMBER_ALREADY_EXISTS = new MessageCode("VLD_CUSTOMER_DATA_VATNUMBER_ALREADY_EXISTS", "Customer VatNumber already exists.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_MOBILEPHONE_NUMBER_NOTDIGIT = new MessageCode("VLD_CUSTOMER_MOBILEPHONE_NUMBER_NOTDIGIT", "The mobile number must be numeric.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_MOBILEPHONE_NUMBER_INCORRECT = new MessageCode("VLD_CUSTOMER_MOBILEPHONE_NUMBER_INCORRECT", "The mobile number must be A mobile correct numeric.", MessageCode.enMessageType.Error);


        public static MessageCode VLD_CUSTOMER_EMAIL_REQUIRED = new MessageCode("VLD_CUSTOMER_EMAIL_REQUIRED", "Customer e-mail is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_EMAIL_DATA_REQUIRED = new MessageCode("VLD_CUSTOMER_EMAIL_DATA_REQUIRED", "Customer data required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_FISCALCODE_NOT_VALID = new MessageCode("VLD_CUSTOMER_FISCALCODE_NOT_VALID", "Customer FiscalCode not valid.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_ID_REQUIRED = new MessageCode("VLD_CUSTOMER_ID_REQUIRED", "Customer ID is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_INVALID_BIRTH_DATA = new MessageCode("VLD_CUSTOMER_INVALID_BIRTH_DATA", "Customer birth data invalid.", MessageCode.enMessageType.Error);
        //public static MessageCode VLD_CUSTOMER_NAME_REQUIRED = new MessageCode("VLD_CUSTOMER_NAME_REQUIRED", "Customer name is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_INVALID_BRAND = new MessageCode("VLD_CUSTOMER_INVALID_BRAND", "Customer Brand is not in current company context.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_NOT_ALLOWED_PREFERENCE_KEY = new MessageCode("VLD_CUSTOMER_NOT_ALLOWED_PREFERENCE_KEY", "Not allowed customer prefernces keys: {0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_PREFERENCES_CUSTOMER_ID_GT_ZERO = new MessageCode("VLD_CUSTOMER_PREFERENCES_CUSTOMER_ID_GT_ZERO", "CustomerID should be greater than zero.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_PREFERENCES_DATA_REQUIRED = new MessageCode("VLD_CUSTOMER_PREFERENCES_DATA_REQUIRED", "Customer preferences data are required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_IMPORTED_USERNAME_REQUIRED = new MessageCode("VLD_CUSTOMER_IMPORTED_USERNAME_DATA_REQUIRED", "Imported customer username is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_IMPORTED_USERNAME_NOT_VALID = new MessageCode("VLD_CUSTOMER_IMPORTED_USERNAME_NOT_VALID", "Imported customer username {0} is not valid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_IMPORTED_ALREADY_EXISTING = new MessageCode("VLD_CUSTOMER_IMPORTED_ALREADY_EXISTING", "Imported customer {0} is already existing", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_NAME_SURNAME_NOT_COHERENT = new MessageCode("VLD_CUSTOMER_NAME_SURNAME_NOT_COHERENT", "First or last name of the customer is not consistent with the requested fiscal code {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA = new MessageCode("VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA", "Cannot relocate IdAnagrafica for customers that have a valid fiscal code: {0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_CF = new MessageCode("VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_CF", "Cannot relocate IdAnagrafica for customers that have a valid fiscal code: {0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_RESIDENCE_COUNTRY = new MessageCode("VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_RESIDENCE_COUNTRY", "Cannot relocate IdAnagrafica for not it customers", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_SUBJECT_TYPE = new MessageCode("VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_SUBJECT_TYPE", "Cannot relocate IdAnagrafica for not private customers", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_FISCAL_CODE = new MessageCode("VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_FISCAL_CODE", "Cannot relocate IdAnagrafica, the FiscalCode relative to the new IdAnagrafica: {0} is not coherent with the old name and surname", MessageCode.enMessageType.Error);
        public static MessageCode ERR_RELOCATE_ID_ANAGRAFICA_FAILED = new MessageCode("ERR_RELOCATE_ID_ANAGRAFICA_FAILED", "Error while reallocating IdAnagrafica: {0} for IdLogin:{1}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_TOO_MANY_INPUT_DATA = new MessageCode("VLD_CUSTOMER_TOO_MANY_INPUT_DATA", "Too many input data received.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_WEB_CONFIG_DOES_NOT_CONTAINT_ALLOWED_KEYS = new MessageCode("VLD_CUSTOMER_WEB_CONFIG_DOES_NOT_CONTAINT_ALLOWED_KEYS", "Web.config doesn't containt allowed customer preferences keys.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_USERNAME_REMIND_TOKEN_ERROR = new MessageCode("VLD_USERNAME_REMIND_TOKEN_ERROR", "UserName remind request token not found", MessageCode.enMessageType.Error);

        public static MessageCode VLD_LOGIN_DATA_REQUIRED = new MessageCode("VLD_LOGIN_DATA_REQUIRED", "Password for login is required.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_LOGIN_CREATE_FAILED = new MessageCode("ERR_LOGIN_CREATE_FAILED", "Error encountered while trying create login.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_LOGIN_CREATION_DELAY = new MessageCode("VLD_LOGIN_CREATION_DELAY", "It has already been created a login recently for this user. Please try later.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_EMAIL_DATA_REQUIRED = new MessageCode("VLD_EMAIL_DATA_REQUIRED", "Email and Password are required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_DATA_ORDER_NOT_FOUND = new MessageCode("VLD_EMAIL_DATA_ORDER_NOT_FOUND", "Order not found.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_DATA_NOT_VALID_ARTICLEID_FOR_PASSED_ORDERID = new MessageCode("VLD_EMAIL_DATA_NOT_VALID_ARTICLEID_FOR_PASSED_ORDERID", "Not a valid IdArticolo associated to the passed order.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_DATA_PAYMENT_NOT_ASSOCIATED_TO_PASSED_ORDERID = new MessageCode("VLD_EMAIL_DATA_PAYMENT_NOT_ASSOCIATED_TO_PASSED_ORDERID", "There isn’t a payment associated to that order.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_DATA_CANNOT_CREATE_EMAIL_FOR_RENEW_ORDER = new MessageCode("VLD_EMAIL_DATA_CANNOT_CREATE_EMAIL_FOR_RENEW_ORDER", "Cannot create an email account for a renew order.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_DATA_CANNOT_CREATE_EMAIL_FOR_ORDER_WITH_LINKED_SERVICES = new MessageCode("VLD_EMAIL_DATA_CANNOT_CREATE_EMAIL_FOR_ORDER_WITH_LINKED_SERVICES", "Cannot create an email account for an order that has linked services.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_DATA_PARAMATERS_MISSING = new MessageCode("VLD_EMAIL_DATA_PARAMATERS_MISSING", "Parameters are missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_DATA_PARAMATER_ORDER_NOT_VALID = new MessageCode("VLD_EMAIL_DATA_PARAMATER_ORDER_NOT_VALID", "OrderId parameter not valid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_EMAIL_UPDATE_FAILED = new MessageCode("ERR_EMAIL_UPDATE_FAILED", "Update email and password failed.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_EMAIL_DATA_EMAIL_NOT_AVAILABLE = new MessageCode("VLD_EMAIL_DATA_EMAIL_NOT_AVAILABLE", "Email is not available.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_DATA_EMAIL_INVALID_NAME = new MessageCode("VLD_EMAIL_DATA_EMAIL_INVALID_NAME", "Email invalid name.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_DATA_DOMAIN_DOES_NOT_EXISTS = new MessageCode("VLD_EMAIL_DATA_DOMAIN_DOES_NOT_EXISTS", "Domain does not exist.", MessageCode.enMessageType.Error);


        public static MessageCode VLD_EMAIL_DATA_ISREQUIRED = new MessageCode("VLD_EMAIL_DATA_REQUIRED", "Email is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PASSWORD_DATA_ISREQUIRED = new MessageCode("VLD_EMAIL_DATA_REQUIRED", "Password is required.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_FREEMAIL_RESETPSW_GENERIC = new MessageCode("ERR_FREEMAIL_RESETPSW_GENERIC", "Generic error", MessageCode.enMessageType.Error);
        public static MessageCode ERR_FREEMAIL_RESETPSW_INVALID_PARAMETERS = new MessageCode("ERR_FREEMAIL_RESETPSW_INVALID_PARAMETERS", "Invalid Parameters", MessageCode.enMessageType.Error);
        public static MessageCode ERR_FREEMAIL_RESETPSW_USER_NOTEXIST = new MessageCode("ERR_FREEMAIL_RESETPSW_USER_NOTEXIST", "User not exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_FREEMAIL_RESETPSW_ACTION_NOT_RECOGNIZED = new MessageCode("ERR_FREEMAIL_RESETPSW_ACTION_NOT_RECOGNIZED", "Action {0} not recognized", MessageCode.enMessageType.Error);

        public static MessageCode ERR_FREEMAIL_MAILBOXNAME_EMPTY = new MessageCode("ERR_FREEMAIL_MAILBOXNAME_EMPTY", "MailBox name is empty", MessageCode.enMessageType.Error);
        public static MessageCode ERR_FREEMAIL_DATE_EMPTY = new MessageCode("ERR_FREEMAIL_DATE_EMPTY", "Reset RequestDate is empty", MessageCode.enMessageType.Error);
        public static MessageCode ERR_FREEMAIL_REQUEST_RESET_EXPIRED = new MessageCode("ERR_FREEMAIL_REQUEST_RESET_EXPIRED", "Reset RequestDate is expired", MessageCode.enMessageType.Error);

        public static MessageCode ERR_FREEMAIL_RESETPSW_FAILED = new MessageCode("ERR_FREEMAIL_RESETPSW_FAILED", "Reset password failed", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_MAILBOX_NOT_AVAILABLE = new MessageCode("VLD_CUSTOMER_MAILBOX_NOT_AVAILABLE", "Mailbox {0} not available", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_MAILBOX_INCOMPLETE_DATA = new MessageCode("VLD_CUSTOMER_MAILBOX_INCOMPLETE_DATA", "Mailbox with incompete data for creation", MessageCode.enMessageType.Error);

        public static MessageCode ERR_FREEMAIL_RESETPSW_HASH_FAILED = new MessageCode("ERR_FREEMAIL_RESETPSW_HASH_FAILED", "Error hashing", MessageCode.enMessageType.Error);

        public static MessageCode ERR_MAILBOX_GET_INFO = new MessageCode("ERR_MAILBOX_GET_INFO", "Error get mailbox info", MessageCode.enMessageType.Error);

        public static MessageCode ERR_MAILBOX_CREATE_RESETPSW_TOKEN_IDLOGIN_NOTAUTHORIZED = new MessageCode("ERR_MAILBOX_CREATE_RESETPSW_TOKEN_IDLOGIN_NOTAUTHORIZED", "IdLogin {0} can't reset password for mail '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MAILBOX_CREATE_RESETPSW_TOKEN_EMAIL_NOT_PASSED = new MessageCode("ERR_MAILBOX_CREATE_RESETPSW_TOKEN_EMAIL_NOT_PASSED", "ParameterName 'email' not found in request", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MAILBOX_CREATE_RESETPSW_TOKEN_MAILBOX_NOT_EXISTS = new MessageCode("ERR_MAILBOX_CREATE_RESETPSW_TOKEN_MAILBOX_NOT_EXISTS", "EMail '{0}' not exists", MessageCode.enMessageType.Error);

        public static MessageCode ERR_MAILBOX_CHECK_AVAILABILITY_INVALID_RESPONSE = new MessageCode("ERR_MAILBOX_CHECK_AVAILABILITY_INVALID_RESPONSE", "Error while checking the aruba mailbox existence: cannot parse the xml response from the cgi call ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MAILBOX_CHECK_AVAILABILITY = new MessageCode("ERR_MAILBOX_CHECK_AVAILABILITY", "Error while checking the aruba mailbox existence: the cgi returned {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_EMAIL_ALREADY_CREATED = new MessageCode("VLD_EMAIL_ALREADY_CREATED", "EMail already created for orderId {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_EMAIL_DATA_PAYMENT_NOT_FOUND = new MessageCode("VLD_EMAIL_DATA_PAYMENT_NOT_FOUND", "Order id {0} Not payed", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PHONENUMBER_IN_BLACKLIST = new MessageCode("VLD_PHONENUMBER_IN_BLACKLIST", "PhoneNumber {0} is in blacklist", MessageCode.enMessageType.Error);
        public static MessageCode VLD_MOBILEPHONENUMBER_IN_BLACKLIST = new MessageCode("VLD_MOBILEPHONENUMBER_IN_BLACKLIST", "MobilePhoneNumber {0} is in blacklist", MessageCode.enMessageType.Error);
        public static MessageCode VLD_FAXNUMBER_IN_BLACKLIST = new MessageCode("VLD_FAXNUMBER_IN_BLACKLIST", "FaxNumber {0} is in blacklist", MessageCode.enMessageType.Error);
        public static MessageCode VLD_EMAIL_IN_BLACKLIST = new MessageCode("VLD_EMAIL_IN_BLACKLIST", "Email {0} is in blacklist", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_UPDATEDEFAULTLANGUAGE_FAILED = new MessageCode("ERR_CUSTOMER_UPDATEDEFAULTLANGUAGE_FAILED", "Error occured while updating user default language.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DEFAULT_LANGUAGE_DATA_REQUIRED = new MessageCode("VLD_CUSTOMER_DEFAULT_LANGUAGE_DATA_REQUIRED", "Default language data is required.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_VATNUMBER_VIES_NOT_VALID = new MessageCode("VLD_VATNUMBER_VIES_NOT_VALID", "VatNumber: '{0}' for country: '{1}' is not valid", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CHECK_VATNUMBER_VIES = new MessageCode("ERR_CHECK_VATNUMBER_VIES", "VatNumber: '{0}' for country: '{1}' ckeck error with message: '{2}'", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_VATNUMBER_NOT_VALID = new MessageCode("VLD_CUSTOMER_VATNUMBER_NOT_VALID", "Customer VatNumber not valid.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_VAT_NUMBER = new MessageCode("VLD_CUSTOMER_CANNOT_RELOCATE_ID_ANAGRAFICA_INVALID_VAT_NUMBER", "Cannot relocate IdAnagrafica, the VatNumber relative to the new IdAnagrafica: {0} is not coherent with the old customer", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_ALREADY_HAS_FISCALCODE = new MessageCode("VLD_CUSTOMER_ALREADY_HAVE_FISCALCODE", "Customer has already fiscalCode", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_NOT_EQUALS_COUNTRY_CODE = new MessageCode("VLD_CUSTOMER_NOT_EQUALS_COUNTRY_CODE", "Customer country code is different from the requsted anagraphic data", MessageCode.enMessageType.Error);

        public static MessageCode PUT_CUSTOMER_SERVICEOWNERDATA = new MessageCode("PUT_CUSTOMER_SERVICEOWNERDATA", "Error during service owner data update.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEOWNERDATA_DATAREQUIRED = new MessageCode("PUT_CUSTOMER_SERVICEOWNERDATA_DATAREQUIRED", "Service owner data is missing.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEOWNERDATA_CUSTOMERID_NOTVALID = new MessageCode("PUT_CUSTOMER_SERVICEOWNERDATA_CUSTOMERID_NOTVALID", "Service owner data contains not valid customer ID.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEOWNERDATA_OWNERDATAID_NOTVALID = new MessageCode("PUT_CUSTOMER_SERVICEOWNERDATA_OWNERDATAID_NOTVALID", "Service owner data contains not valid owner data ID.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEOWNERDATA_OWNERDATA_CUSTOMER_NOT_MATCH = new MessageCode("PUT_CUSTOMER_SERVICEOWNERDATA_OWNERDATA_CUSTOMER_NOT_MATCH", "Service owner data ID passed as input doesn't match customer ID passed as input.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD = new MessageCode("PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD", "Field '{0}' cannot be null", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OWNER_DATA_UPDATE_FAILED = new MessageCode("ERR_OWNER_DATA_UPDATE_FAILED", "Update error owner data with message '{0}'", MessageCode.enMessageType.Error);

        public static MessageCode PUT_CUSTOMER_SERVICEBILLINGDATA = new MessageCode("PUT_CUSTOMER_SERVICEBILLINGDATA", "Error during service billing data update.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEBILLINGDATA_DATAREQUIRED = new MessageCode("PUT_CUSTOMER_SERVICEBILLINGDATA_DATAREQUIRED", "Service billing data is missing.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEBILLINGDATA_CUSTOMERID_NOTVALID = new MessageCode("PUT_CUSTOMER_SERVICEBILLINGDATA_CUSTOMERID_NOTVALID", "Service billing data contains not valid customer ID.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEBILLINGDATA_BILLINGDATAID_NOTVALID = new MessageCode("PUT_CUSTOMER_SERVICEBILLINGDATA_BILLINGDATAID_NOTVALID", "Service billing data contains not valid billing data ID.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEBILLINGDATA_BILLINGDATA_CUSTOMER_NOT_MATCH = new MessageCode("PUT_CUSTOMER_SERVICEBILLINGDATA_BILLINGDATA_CUSTOMER_NOT_MATCH", "Service billing data ID passed as input doesn't match customer ID passed as input.", MessageCode.enMessageType.Error);
        public static MessageCode PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD = new MessageCode("PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD", "Field '{0}' cannot be null", MessageCode.enMessageType.Error);
        public static MessageCode ERR_BILLING_DATA_UPDATE_FAILED = new MessageCode("ERR_BILLING_DATA_UPDATE_FAILED", "Update error billing data with message '{0}'", MessageCode.enMessageType.Error);

        public static MessageCode VLD_ANAGRAFICA_DATAREQUIRED = new MessageCode("PUT_ANAGRAFICA_DATAREQUIRED", "Anagrafica data is missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ANAGRAFICA_IDANAGRAFICA_REQUIRED = new MessageCode("VLD_ANAGRAFICA_IDANAGRAFICA_REQUIRED", "IDAnagrafica wrong or missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ANAGRAFICA_IDTIPOUTENTE_REQUIRED = new MessageCode("VLD_ANAGRAFICA_IDTIPOUTENTE_REQUIRED", "IDTipoUtenteAnagrafica wrong or missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ANAGRAFICA_PARTITAIVA_REQUIRED = new MessageCode("VLD_ANAGRAFICA_PARTITAIVA_REQUIRED", "PartitaIva wrong or missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ANAGRAFICA_CODICEFISCALE_REQUIRED = new MessageCode("VLD_ANAGRAFICA_CODICEFISCALE_REQUIRED", "CodiceFiscale wrong or missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ANAGRAFICA_NOME_REQUIRED = new MessageCode("VLD_ANAGRAFICA_NOME_REQUIRED", "Nome wrong or missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ANAGRAFICA_COGNOMERS_REQUIRED = new MessageCode("VLD_ANAGRAFICA_COGNOMERS_REQUIRED", "CognomeRS wrong or missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ANAGRAFICA_INDIRIZZO_REQUIRED = new MessageCode("VLD_ANAGRAFICA_INDIRIZZO_REQUIRED", "Indirizzo fields (Indirizzo, Comune, Cap, Provincia, Stato) wrong or missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ANAGRAFICA_TELEFONO_REQUIRED = new MessageCode("VLD_ANAGRAFICA_TELEFONO_REQUIRED", "Telefono wrong or missing.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ANAGRAFICA_EMAIL_REQUIRED = new MessageCode("VLD_ANAGRAFICA_EMAIL_REQUIRED", "Email wrong or missing.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PUT_ANAGRAFICA_NOTEXISTS = new MessageCode("ERR_PUT_ANAGRAFICA_NOTEXISTS", "Anagrafica ID {0} doesn't exists.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PUT_ANAGRAFICA_UPDATE_FAILED = new MessageCode("ERR_PUT_ANAGRAFICA_UPDATE_FAILED", "Error updating anagrafica.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_FISCALCODE_VALIDATION = new MessageCode("ERR_FISCALCODE_VALIDATION", "Error during fiscal code validation.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_FISCALCODE_DATA_REQUIRED = new MessageCode("VLD_FISCALCODE_DATA_REQUIRED", "FiscalCode is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_FISCALCODE_INVALID_VAT_FORMAT = new MessageCode("VLD_FISCALCODE_INVALID_VAT_FORMAT", "Invalid italian VAT format.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_FISCALCODE_EMPTY_FIELDS = new MessageCode("VLD_FISCALCODE_EMPTY_FIELDS", "Invalid foreign fiscalcode format.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_FISCALCODE_INVALID_FORMAT = new MessageCode("VLD_FISCALCODE_INVALID_FORMAT", "Invalid fiscalcode format.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_FISCALCODE_INVALID_NAME_SURNAME = new MessageCode("VLD_FISCALCODE_INVALID_NAME_SURNAME", "Invalid name or surname.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_FISCALCODE_NOT_MAJOR_AGE = new MessageCode("VLD_FISCALCODE_NOT_MAJOR_AGE", "Age isn't correct.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_FISCALCODE_EXISTS = new MessageCode("VLD_FISCALCODE_EXISTS", "Fiscal code is in use.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_VAT_VALIDATION = new MessageCode("ERR_VAT_VALIDATION", "Error during VAT validation.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_INVALID_VAT_FORMAT = new MessageCode("VLD_INVALID_VAT_FORMAT", "{0} VAT format not valid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_VAT_EXISTS = new MessageCode("VLD_VAT_EXISTS", "VAT number is in use.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_GET_DEFAULTVATRATEMOSS_FAILED = new MessageCode("ERR_CUSTOMER_GET_DEFAULTVATRATEMOSS_FAILED", "Error encountered while retrieving vat default rate MOSS.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_POST_VIES_VAT_BODY_NULL = new MessageCode("VLD_POST_VIES_VAT_BODY_NULL", "Request canno be null", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_VIES_VAT_NUMBER_NULL = new MessageCode("VLD_POST_VIES_VAT_NUMBER_NULL", "VAT Number required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POST_VIES_VAT_COUNTRY_CODE_NULL = new MessageCode("VLD_POST_VIES_VAT_COUNTRY_CODE_NULL", "Country code required", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SALESAREA_GET_SALESAREAS = new MessageCode("ERR_SALESAREA_GET_SALESAREAS", "error retrieving sales areas", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_CANT_HAVE_FREEVAT_FLAG = new MessageCode("ERR_CUSTOMER_CANT_HAVE_FREEVAT_FLAG", "Customer can't have FreeVat flag valued. Value:{0} - CountryCode:{1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_GET_SERVICES_ERROR = new MessageCode("ERR_CUSTOMER_GET_SERVICES_ERROR", "Error while getting customer services info", MessageCode.enMessageType.Error);

        public static MessageCode ERR_UNSUBSCRIBE_CUSTOMER_NOT_FOUND = new MessageCode("ERR_UNSUBSCRIBE_CUSTOMER_NOT_FOUND", "Customer with Id {0} not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_UNSUBSCRIBE_GET_ANAG = new MessageCode("ERR_UNSUBSCRIBE_GET_ANAG", "Error while searching for a corresponding hashed email", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CANT_CHANGE_PASSWORD = new MessageCode("ERR_CANT_CHANGE_PASSWORD", "Error while creating new customer password", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_DOCUMENT_FILE_UPLOAD_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_FILE_UPLOAD_FAILED", "Error encountered while trying to upload file.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_POST_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_POST_FAILED", "Error encountered while trying save document metadata.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_PATH_NULL = new MessageCode("ERR_CUSTOMER_DOCUMENT_PATH_NULL", "CustomerDocumentPath is null or empty.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_GET_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_GET_FAILED", "Error encountered while trying get customer document metadata.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_STATUS_GET_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_STATUS_GET_FAILED", "Error encountered while trying get customer document status metadata.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_GET_CONTROL_REPORT = new MessageCode("ERR_CUSTOMER_DOCUMENT_GET_CONTROL_REPORT", "Error encountered while trying get customer document control report metadata.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_GET_ATTACHMENT_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_GET_ATTACHMENT_FAILED", "Error encountered while trying get customer document attachment.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_GET_ATTACHMENT_INVALID_REQUEST = new MessageCode("ERR_CUSTOMER_DOCUMENT_GET_ATTACHMENT_INVALID_REQUEST", "Invalid request parameters.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_UPDATE_STATUS_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_UPDATE_STATUS_FAILED", "Error encountered while trying update status.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_UPDATE_MISE_STATUS_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_UPDATE_MISE_STATUS_FAILED", "Error encountered while trying update status.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_ARCHIVE_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_ARCHIVE_FAILED", "Archived previous documents failed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_CONFIRM_DOCUMENT_CHANGES_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_CONFIRM_DOCUMENT_CHANGES_FAILED", "Confirm document changes failed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_UPDATE_FILE_STATUS_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_UPDATE_FILE_STATUS_FAILED", "Error encountered while trying update file status.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_UPDATE_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_UPDATE_FAILED", "Error encountered while trying update document metadata.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_DOCUMENT_CONSERVATION_AUTHENTICATION_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_CONSERVATION_AUTHENTICATION_FAILED", "DocFly authentication failed. ErrorMessage: {0}, RawContent: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_CONSERVATION_UPDATESTATUS_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_CONSERVATION_UPDATESTATUS_FAILED", "DocFly update status callback failed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_CONSERVATION_INITPROCESS_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_CONSERVATION_INITPROCESS_FAILED", "DocFly init process failed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_CONSERVATION_DELETE_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_CONSERVATION_DELETE_FAILED", "DocFly delete process failed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_PROCESSING_ACSREQUESTFAILURE = new MessageCode("ERR_CUSTOMER_DOCUMENT_PROCESSING_ACSREQUESTFAILURE", "Unable to send {0} request to ACS. See Details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_NOTIFICATIONS_COMMON_JIRAREQUESTFAILURE = new MessageCode("ERR_CUSTOMER_DOCUMENT_NOTIFICATIONS_COMMON_JIRAREQUESTFAILURE", "Unable to send request to Jira API. See Details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_NOTIFICATIONS_COMMON_JIRARESPONSEERROR = new MessageCode("ERR_CUSTOMER_DOCUMENT_NOTIFICATIONS_COMMON_JIRARESPONSEERROR", "Jira API returned error. Status: {0} Content: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_CONSERVATION_WEBAPICALL_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_CONSERVATION_WEBAPICALL_FAILED", "DocFly WEBAPI call failed. ErrorMessage: {0}, RawContent: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_CONSERVATION_PROCESSEDWITHERRORS = new MessageCode("ERR_CUSTOMER_DOCUMENT_CONSERVATION_PROCESSEDWITHERRORS", "One (or more) of the customer document was processed with errors. See Result for more details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_DELETE_PROCESSEDWITHERRORS = new MessageCode("ERR_CUSTOMER_DOCUMENT_DELETE_PROCESSEDWITHERRORS", "One (or more) of the customer document was processed with errors. See Result for more details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_DELETE_FAILED = new MessageCode("ERR_CUSTOMER_DOCUMENT_DELETE_FAILED", "Error encountered while trying delete document.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOCUMENT_DELETE_FILES_PROCESSEDWITHERRORS = new MessageCode("ERR_CUSTOMER_DOCUMENT_DELETE_FILES_PROCESSEDWITHERRORS", "One (or more) of the customer document file was processed with errors. See Result for more details.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST = new MessageCode("VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST", "Passed request is not valid.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED = new MessageCode("VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED", "Value of field '{0}' in request must be set", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_USER_HAS_VALID_DOCUMENT = new MessageCode("VLD_CUSTOMER_DOCUMENT_USER_HAS_VALID_DOCUMENT", "Cannot insert new document while user has valid document.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_INVALID = new MessageCode("VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_INVALID", "Value of field '{0}' is too long", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_UPDATE_VALIDATED_DOCUMENT = new MessageCode("VLD_CUSTOMER_DOCUMENT_UPDATE_VALIDATED_DOCUMENT", "Document has been validated.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_EXPIRING_DATE_INVALID = new MessageCode("VLD_CUSTOMER_DOCUMENT_EXPIRING_DATE_INVALID", "Documents expiring date is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_RELEASED_DATE_INVALID = new MessageCode("VLD_CUSTOMER_DOCUMENT_RELEASED_DATE_INVALID", "Documents released date is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_INVALID_OWNER = new MessageCode("VLD_CUSTOMER_DOCUMENT_INVALID_OWNER", "Document not belong to passed LoginId.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_WAITING_OR_VALID_DOC_EXISTS = new MessageCode("VLD_CUSTOMER_DOCUMENT_WAITING_OR_VALID_DOC_EXISTS", "Document waiting or to be validated exists.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_VALIDATED_BY_OTHER_OPERATOR = new MessageCode("VLD_CUSTOMER_DOCUMENT_VALIDATED_BY_OTHER_OPERATOR", "Document has been modified by user: {0} on date {1}.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_SET_VALID_FOR_DELETED_FILES = new MessageCode("VLD_CUSTOMER_DOCUMENT_SET_VALID_FOR_DELETED_FILES", "Files has been deleted for invalid document.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_SET_MISE_STATUS_FOR_NOT_MISE_DOC = new MessageCode("VLD_CUSTOMER_DOCUMENT_SET_MISE_STATUS_FOR_NOT_MISE_DOC", "Document is not MISE.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_INVALID_FILE_ID = new MessageCode("VLD_CUSTOMER_DOCUMENT_INVALID_FILE_ID", "Passed file not belongs to document.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_SET_VALID_FOR_INSERTED_FILES = new MessageCode("VLD_CUSTOMER_DOCUMENT_SET_VALID_FOR_INSERTED_FILES", "Files has't been validated.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CUSTOMER_DOCUMENT_FILE_NAME_TOO_LONG = new MessageCode("VLD_CUSTOMER_DOCUMENT_FILE_NAME_TOO_LONG", "File name is too long.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_FILE_NAME_INVALID = new MessageCode("VLD_CUSTOMER_DOCUMENT_FILE_NAME_INVALID", "File name is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_FILE_CONTENT_INVALID = new MessageCode("VLD_CUSTOMER_DOCUMENT_FILE_CONTENT_INVALID", "Wrong file content.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_DOCUMENT_FILE_SIZE_INVALID = new MessageCode("VLD_CUSTOMER_DOCUMENT_FILE_SIZE_INVALID", "Wrong file size.", MessageCode.enMessageType.Error);



        public static MessageCode ERR_DISCONOSCIMENTO_DATA_NOT_FOUND = new MessageCode("ERR_DISCONOSCIMENTO_DATA_NOT_FOUND", "Error data of modification not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DISCONOSCIMENTO_GETMODIFICATION = new MessageCode("ERR_DISCONOSCIMENTO_GETMODIFICATION", "Error during get modified data", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DISCONOSCIMENTO_NOTIFICATION_JUST_SENT = new MessageCode("ERR_DISCONOSCIMENTO_NOTIFICATION_JUST_SENT", "Notification just sent", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DISCONOSCIMENTO_RESTORE_DATA_FAILED = new MessageCode("ERR_DISCONOSCIMENTO_RESTORE_DATA_FAILED", "Error while try to restore data. Error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DISCONOSCIMENTO_JUST_DONE = new MessageCode("ERR_DISCONOSCIMENTO_JUST_DONE", "Error while try to restore data is just done", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DISCONOSCIMENTO_LINK_EXPIRED = new MessageCode("ERR_DISCONOSCIMENTO_LINK_EXPIRED", "Error while try to restore data link is expired", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DISCONOSCIMENTO_CUSTOMER_NOT_FOUND = new MessageCode("ERR_DISCONOSCIMENTO_CUSTOMER_NOT_FOUND", "Error while try to restore data customer not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DISCONOSCIMENTO_SEND_MAIL_RESET_PWD = new MessageCode("ERR_DISCONOSCIMENTO_SEND_MAIL_RESET_PWD", "Error while try to send reset password mail. Error: {0} , Request:{1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DISCONOSCIMENTO_INVALIDATE_USER_SESSION_KEYCLOAK = new MessageCode("ERR_DISCONOSCIMENTO_INVALIDATE_USER_SESSION_KEYCLOAK", "Error while try to invalidate keycloak sessions. Error: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_LEGAL_CONTRACTS_SET_FAILED = new MessageCode("ERR_CUSTOMER_LEGAL_CONTRACTS_SET_FAILED", "Error encountered while trying to insert legal contract.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_INVALID_REQUEST = new MessageCode("VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_INVALID_REQUEST", "Passed request is not valid.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_REQUIRED = new MessageCode("VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_REQUIRED", "Value of field '{0}' in request must be set", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_INVALID = new MessageCode("VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_INVALID", "Value of field '{0}' in request is not match with existing DB value", MessageCode.enMessageType.Error);

        public static MessageCode ERR_INSERT_SIMPLE_CUSTOMER = new MessageCode("ERR_INSERT_SIMPLE_CUSTOMER", "Error encountered while trying to insert SIMPLE customer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_LOGIN_SERVICES_FAILED = new MessageCode("ERR_GET_LOGIN_SERVICES_FAILED", "Error encountered while trying to call GetLoginServices", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETSPIDSERVICES_FAILED = new MessageCode("ERR_GETSPIDSERVICES_FAILED", "Error encountered while trying to call GetSpidServices", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DATIINTESTATARIOSERVIZI_FAILED = new MessageCode("ERR_DATIINTESTATARIOSERVIZI_FAILED", "Error encountered while trying to call GetDatiIntestatarioServizi", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_CUSTOMER_DOMAINS_FAILED = new MessageCode("ERR_GET_CUSTOMER_DOMAINS_FAILED", "Error encountered while trying to get domains for logged user", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_DOMAINS_ALIGN_FAILED = new MessageCode("ERR_CUSTOMER_DOMAINS_ALIGN_FAILED", "Alignment of customer domains failed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CUSTOMER_SOME_DOMAINS_ALIGN_FAILED = new MessageCode("ERR_CUSTOMER_SOME_DOMAINS_ALIGN_FAILED", "Alignment of some customer domains failed", MessageCode.enMessageType.Error);

        public static MessageCode ERR_UPDATE_ANAGRAFICA_EXTENDED_WITH_SERVICES = new MessageCode("ERR_UPDATE_ANAGRAFICA_EXTENDED_WITH_SERVICES", "Error calling services/anagrafica/UpdateAnagraficaExtendedWithServices", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_ID_LOGIN_BY_ID_ANAGRAFICA = new MessageCode("ERR_GET_ID_LOGIN_BY_ID_ANAGRAFICA", "Error in GetIdLoginByIdAnagrafica (USP_GetIdLoginByIdAnagrafica)", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_CUSTOMER_AREA_SERVICEID_LIST_BY_IDLOGIN = new MessageCode("ERR_GET_CUSTOMER_AREA_SERVICEID_LIST_BY_IDLOGIN", "Error in GetCustomerAreaServiceIdListByIdLogin", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SET_INVOCE_CUSTOMER_DATA = new MessageCode("ERR_SET_INVOCE_CUSTOMER_DATA", "Error in SetInvoiceData, inside WFSetInvoiceData", MessageCode.enMessageType.Error);
        public static MessageCode ALIGNMENT_INVOICE_DATA = new MessageCode("ALIGNMENT_INVOICE_DATA", "Error in AlignmentInvoiceData ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PUT_DATA_VALIDAZIONE_FISCALE = new MessageCode("ERR_PUT_DATA_VALIDAZIONE_FISCALE", "Error encountered while trying to update validazione fiscale.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_DATA_VALIDAZIONE_FISCALE = new MessageCode("ERR_GET_DATA_VALIDAZIONE_FISCALE_FAILED", "Error encountered while trying to get validazione fiscale.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVALID_PASSWORD_RESET_TOKEN = new MessageCode("ERR_INVALID_PASSWORD_RESET_TOKEN", "Password reset token is not valid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_UPDATE_PASSWORD_RESET_TOKEN_STATUS = new MessageCode("ERR_UPDATE_PASSWORD_RESET_TOKEN_STATUS", "Update in Password reset token STATUS failed.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_GETNORMALIZEDPHONENUMBERS_OPERATIONFAILURE = new MessageCode("ERR_CUSTOMER_GETNORMALIZEDPHONENUMBERS_OPERATIONFAILURE", "Error encountered while getting normalized phone numbers.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_LEGAL_TYPE_ABSENT = new MessageCode("ERR_CCA_LEGAL_TYPE_ABSENT", "The legal type is absent.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_LEGAL_TYPE_INVALID = new MessageCode("ERR_CCA_LEGAL_TYPE_INVALID", "The legal type is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_BUSINESS_NAME_ABSENT = new MessageCode("ERR_CCA_BUSINESS_NAME_ABSENT", "The BusinessName is absent.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_FIRST_NAME_ABSENT = new MessageCode("ERR_CCA_FIRST_NAME_ABSENT", "The FirstName is absent.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_FIRST_NAME_INVALID = new MessageCode("ERR_CCA_FIRST_NAME_INVALID", "The FirstName is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_FIRST_NAME_INVALID1 = new MessageCode("ERR_CCA_FIRST_NAME_INVALID", "The FirstName is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_LAST_NAME_INVALID = new MessageCode("ERR_CCA_LAST_NAME_INVALID", "The LastName is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_CompanyName_CHANGED_FLAG = new MessageCode("ERR_CCA_CompanyName_CHANGED_FLAG", "The Company Name changed is flag", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_LAST_NAME_ABSENT = new MessageCode("ERR_CCA_LAST_NAME_ABSENT", "The LastName is absent.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_FISCAL_CODE_ABSENT = new MessageCode("ERR_CCA_FISCAL_CODE_ABSENT", "The FiscalCode is absent.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_FIRSTNAME_LASTNAME_FISCALCODE_ALL_CHANGED = new MessageCode("ERR_CCA_FIRSTNAME_LASTNAME_FISCALCODE_ALL_CHANGED", "The FirstName, LastName and Fiscal Code have all changed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_FISCALCODE_INVALID = new MessageCode("ERR_CCA_FISCALCODE_INVALID", "FiscalCode is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_VATNUMBER_INVALID = new MessageCode("ERR_CCA_VATNUMBER_INVALID", "VatNumber is invalid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_CompanyName_CHANGED_ASSOCIATED_CERTIFIEDSERVICES = new MessageCode("ERR_CCA_CompanyName_CHANGED_ASSOCIATED_CERTIFIEDSERVICES", "The company name has been changed, but is associated with certified services.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_FISCALCODE_CHANGED_ASSOCIATED_CERTIFIEDSERVICES = new MessageCode("ERR_CCA_FISCALCODE_CHANGED_ASSOCIATED_CERTIFIEDSERVICES", "The FISCALCODE has been changed, but is associated with certified services.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_VATNUMBER_CHANGED_ASSOCIATED_CERTIFIEDSERVICES = new MessageCode("ERR_CCA_VATNUMBER_CHANGED_ASSOCIATED_CERTIFIEDSERVICES", "The VATNUMBER has been changed, but is associated with certified services.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_FISCALCODE_CHANGED_ASSOCIATED_CERTIFIEDSERVICES_VALIDATIONDATE = new MessageCode("ERR_CCA_FISCALCODE_CHANGED_ASSOCIATED_CERTIFIEDSERVICES_VALIDATIONDATE", "The FISCALCODE has been changed, but is associated with certified services or Validation Date.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_VATNUMBER_CHANGED_ASSOCIATED_CERTIFIEDSERVICES_VALIDATIONDATE = new MessageCode("ERR_CCA_VATNUMBER_CHANGED_ASSOCIATED_CERTIFIEDSERVICES_VALIDATIONDATE", "The VATNUMBER has been changed, but is associated with certified services or Validation Date.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_Name_CHANGED_ASSOCIATED_CERTIFIEDSERVICES = new MessageCode("ERR_CCA_Name_CHANGED_ASSOCIATED_CERTIFIEDSERVICES", "The name has been changed, but is associated with certified services.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CCA_VATNUMBER_CHANGED_CHANGED = new MessageCode("ERR_CCA_VATNUMBER_CHANGED_CHANGED", "The VATNUMBER has been changed.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CUSTOMER_NOT_ALLOWED_PROVIDER = new MessageCode("ERR_CUSTOMER_NOT_ALLOWED_PROVIDER", "Provider {0} not allowed.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OPBonificaTipoGiuridico = new MessageCode("ERR_OPBonificaTipoGiuridico", "Error in OPBonificaTipoGiuridico.", MessageCode.enMessageType.Error);
    }
}