namespace Aruba
{
    public static class MessageCodesOrder
    {
        public static MessageCode ERR_ORDER_PAYMENT_TYPES_FETCH_FAILED = new MessageCode("ERR_ORDER_PAYMENT_TYPES_FETCH_FAILED", "Error encountered while retrieving payment types.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_ORDER_GET_ORDERS_FAILED = new MessageCode("ERR_ORDER_GET_ORDERS_FAILED", "Error encountered while getting orders.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_GET_ORDER_FAILED = new MessageCode("ERR_ORDER_GET_ORDER_FAILED", "Error encountered while getting order detail.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_CREATE_ORDER_FAILED = new MessageCode("ERR_CREATE_ORDER_FAILED", "Error encountered while creating a new order.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SEND_ORDER_NOTIFICATION_FAILED = new MessageCode("ERR_SEND_ORDER_NOTIFICATION_FAILED", "Error encountered while sending the notification email for a new order.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_SEND_ORDER_NOTIFICATION_CUSTORDER = new MessageCode("ERR_SEND_ORDER_NOTIFICATION_CUSTORDER", "Error encountered while sending the notification email for a new order, impossible reading customer or order data.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_UPDATE_ORDER_FAILED = new MessageCode("ERR_UPDATE_ORDER_FAILED", "Error during update Order", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CANCEL_UNPAID_ORDER_FAILED = new MessageCode("ERR_CANCEL_UNPAID_ORDER_FAILED", "Error during cancel unpaid Order", MessageCode.enMessageType.Error);

        public static MessageCode VLD_ROOT_PRODUCT_REQUIRED = new MessageCode("VLD_ROOT_PRODUCT_REQUIRED", "The order creation failed because there is no valid root element {0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ADDON_PRODUCT_REQUIRED = new MessageCode("VLD_ADDON_PRODUCT_REQUIRED", "The order creation failed because the product {0} that have a parent {1} is not an AddOn", MessageCode.enMessageType.Error);
        public static MessageCode VLD_INCOMPATIBLE_PRODUCTS = new MessageCode("VLD_INCOMPATIBLE_PRODUCTS", "The order creation failed due to  two or more incompatible products", MessageCode.enMessageType.Error);
        public static MessageCode VLD_INCOMPATIBLE_PRODUCT_CATEGORY = new MessageCode("VLD_INCOMPATIBLE_PRODUCT_CATEGORY", "The order creation failed due to two or more incompatible categories", MessageCode.enMessageType.Error);
        public static MessageCode VLD_INCOMPATIBLE_CATEGORIES = new MessageCode("VLD_INCOMPATIBLE_CATEGORIES", "The order creation failed due to  incompatibility between product and category ", MessageCode.enMessageType.Error);
        public static MessageCode VLD_INCOMPATIBLE_CATEGORY_PRODUCT = new MessageCode("VLD_INCOMPATIBLE_CATEGORY_PRODUCT", "The order creation failed due to incompatibility between category and product", MessageCode.enMessageType.Error);
        public static MessageCode VLD_QUANTITY_RULE_PRODUCT = new MessageCode("VLD_QUANTITY_RULE_PRODUCT", "The order creation failed because quantities are not included in the Mix/Max Quantity range", MessageCode.enMessageType.Error);
        public static MessageCode VLD_QUANTITY_RULE_PRODUCT_CATEGORY = new MessageCode("VLD_QUANTITY_RULE_PRODUCT_CATEGORY", "The order creation failed because quantities are not included in the Mix/Max Quantity range", MessageCode.enMessageType.Error);
        public static MessageCode VLD_QUANTITY_RULE_CATEGORY_PRODUCT = new MessageCode("VLD_QUANTITY_RULE_CATEGORY_PRODUCT", "The order creation failed because quantities are not included in the Mix/Max Quantity range", MessageCode.enMessageType.Error);
        public static MessageCode VLD_QUANTITY_RULE_CATEGORIES = new MessageCode("VLD_QUANTITY_RULE_CATEGORIES", "The order creation failed because quantities are not included in the Mix/Max Quantity range", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ORDERELEMENTS_REQUIRED = new MessageCode("VLD_ORDERELEMENTS_REQUIRED", "The order creation failed because there are no order elements", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_REQUIRED", "The order creation failed because there are no PriceListElement Assigned id={0}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ORDERELEMENT_DURATION_OUTOFRANGE = new MessageCode("VLD_ORDERELEMENT_DURATION_OUTOFRANGE", "The order creation failed because duration of OrderElement nr.{0} is out of range", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRODUCT_VARIANT_CODE_NOT_FOUND = new MessageCode("VLD_PRODUCT_VARIANT_CODE_NOT_FOUND", "The order creation failed because product variant code '{0}' was not found", MessageCode.enMessageType.Error);

        public static MessageCode VLD_ORDER_NOT_IN_STATE_UNBILLED_AND_INSERTED = new MessageCode("VLD_ORDER_NOT_IN_STATE_UNBILLED_AND_INSERTED", "The order status update failed because actual state not in Unbilled and Inserted", MessageCode.enMessageType.Error);

        public static MessageCode VLD_ORDER_NOT_FOUND = new MessageCode("VLD_ORDER_NOT_FOUND", "The order was not found", MessageCode.enMessageType.Error);
        public static MessageCode VLD_INSUFFICIENT_PERMISSION_LEVEL = new MessageCode("VLD_INSUFFICIENT_PERMISSION_LEVEL", "Insufficient permission level to change order status", MessageCode.enMessageType.Error);
        public static MessageCode VLD_STATUS_NOT_ALLOWED = new MessageCode("VLD_STATUS_NOT_ALLOWED", "The change to this status is not allowed", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SIGNATURE_CONTRACT_MISSING = new MessageCode("VLD_SIGNATURE_CONTRACT_MISSING", "The contract {0} is missing or not signed", MessageCode.enMessageType.Error);
        public static MessageCode VLD_INVALID_CONTRACT_SIGNATURES = new MessageCode("VLD_INVALID_CONTRACT_SIGNATURES", "Invalid contract signatures", MessageCode.enMessageType.Error);

        public static MessageCode VLD_DOMAINNAME_NOT_VALID = new MessageCode("VLD_DOMAINNAME_NOT_VALID", "The order creation failed because the DomainName passed '{0}' is not valid", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CREATE_OWNERDATA_FAILED = new MessageCode("ERR_CREATE_OWNERDATA_FAILED", "The order creation failed because failed creation of OwnerData for Customer", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PARAMETER_MANDATORY = new MessageCode("VLD_PARAMETER_MANDATORY", "The order creation failed because the Provisioning Parameter '{0}' is Mandatory", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PARAMETER_ISUSERSPECIFIED = new MessageCode("VLD_PARAMETER_ISUSERSPECIFIED", "The order creation failed because the Provisioning Parameter '{0}' must be specified by the user", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DOMAINAUTHCODE_NOT_VALID = new MessageCode("VLD_DOMAINAUTHCODE_NOT_VALID", "The order creation failed because the Provisioning Parameter DomainAuthCode '{0}' is not valid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PARAMETER_WRONG_TYPE = new MessageCode("VLD_PARAMETER_WRONG_TYPE", "The order creation failed because the Provisioning Parameter '{0}' of Type {1} with value '{2}' is not valid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PARAMETER_NOT_VALID = new MessageCode("VLD_PARAMETER_NOT_VALID", "The Unpaid order cancellation failed because the Parameter '{0}' with value '{1}' is not valid", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PECCERTDOM_DOMAINNAME_NOT_PASSED = new MessageCode("VLD_PECCERTDOM_DOMAINNAME_NOT_PASSED", "The order creation failed because the Provisioning Parameter DOMAINNAME for PECCERTDOM is not passed", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PECCERTDOM_DOMAINNAME_NOT_VALID = new MessageCode("VLD_PECCERTDOM_DOMAINNAME_NOT_VALID", "The order creation failed because the Provisioning Parameter DOMAINNAME {0} for PECCERTDOM is not valid (DomainCertificationService)", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PECMAILBOXNAME_NOT_VALID = new MessageCode("VLD_PECMAILBOXNAME_NOT_VALID", "The order creation failed because the Provisioning Parameter PECMailboxName {0} is not valid", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PECMAILBOXNAME_ALREADY_EXISTS = new MessageCode("VLD_PECMAILBOXNAME_ALREADY_EXISTS", "The order creation failed because the Provisioning Parameter PECMailboxName {0} already exists", MessageCode.enMessageType.Error);

        public static MessageCode VLD_AUTHORITATIVEDNS_NOT_VALID = new MessageCode("VLD_AUTHORITATIVEDNS_NOT_VALID", "The order creation failed because the Provisioning Parameter AuthoritativeDNS {0} is not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SEND_ORDER_PAYMENT_REMINDER_FAILED = new MessageCode("ERR_SEND_ORDER_PAYMENT_REMINDER_FAILED", "There was a problem sending an email during the payment order remind process", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_PAYMENT_REMINDER_FAILED = new MessageCode("ERR_ORDER_PAYMENT_REMINDER_FAILED", "There was a problem in the payment remind workflow", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_PAYMENT_REMINDER_FAILED_NO_ITEMS = new MessageCode("ERR_ORDER_PAYMENT_REMINDER_FAILED_NO_ITEMS", "There was a problem in the payment remind workflow. There were no items to remind", MessageCode.enMessageType.Error);

        public static MessageCode ERR_UPDATE_ORDER_STATUS_FAILED = new MessageCode("ERR_UPDATE_ORDER_STATUS_FAILED", "Error during order status update", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CBA_CHARGE_SEARCH_TRANSACTIONS = new MessageCode("ERR_CBA_CHARGE_SEARCH_TRANSACTIONS", "Error during CBA credit charging on searching CBA transactions", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_CHARGE = new MessageCode("ERR_CBA_CHARGE", "Error during CBA credit charging", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_CHARGE_ORDER_NOT_FOUND = new MessageCode("ERR_CBA_CHARGE_ORDER_NOT_FOUND", "Error during CBA credit charging (order not found: {0})", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CBA_ALREADY_CHARGED_FOR_ORDER = new MessageCode("VLD_CBA_ALREADY_CHARGED_FOR_ORDER", "Already CBA credit charged for order: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_RECHARGE = new MessageCode("ERR_CBA_RECHARGE", "Error during CBA credit recharging", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_RECHARGE_ORDER_NOT_FOUND = new MessageCode("ERR_CBA_RECHARGE_ORDER_NOT_FOUND", "Error during CBA credit recharging (order not found: {0})", MessageCode.enMessageType.Error);

        public static MessageCode VLD_ORDERELEMENT_DURATION_EQUALZERO = new MessageCode("VLD_ORDERELEMENT_DURATION_EQUALZERO", "Error during Calculate Order the product '{0}' can't has duration=0", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ORDERELEMENT_DURATION_ISNOT_MULTIPLE = new MessageCode("VLD_ORDERELEMENT_DURATION_ISNOT_MULTIPLE", "Error during Calculate Order the product '{0}' has duration={1} not multiple of {2}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_ORDER_COMPANY_PAYMENT_CONDITION_ISDEFAULT_NOT_FOUND = new MessageCode("VLD_ORDER_COMPANY_PAYMENT_CONDITION_ISDEFAULT_NOT_FOUND", "The order creation failed because a default company payment condition was not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_COMPANY_PAYMENT_CONDITIONS_FETCH_FAILED = new MessageCode("ERR_ORDER_COMPANY_PAYMENT_CONDITIONS_FETCH_FAILED", "Error encountered while retrieving payment conditions.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_ORDER_CANCEL_FAILED = new MessageCode("ERR_ORDER_CANCEL_FAILED", "Error encountered while cancelling order.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_CANCEL_WRONG_PARAM_FORMAT = new MessageCode("ERR_ORDER_CANCEL_WRONG_PARAM_FORMAT", "Error encountered while parsing order id.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ORDER_CANCEL_NOT_BELONGS_TO_CUSTOMER = new MessageCode("VLD_ORDER_CANCEL_NOT_BELONGS_TO_CUSTOMER", "Order do not belongs to the customer.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PAID = new MessageCode("VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PAID", "Order has been paid.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PROCESSED = new MessageCode("VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PROCESSED", "Order has been processed.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_ORDER_CANCEL_ORDER_ALREDY_CANCELLED = new MessageCode("VLD_ORDER_CANCEL_ORDER_ALREDY_CANCELLED", "Order has been cancelled before.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_FAILED = new MessageCode("ERR_PAYMENT_FAILED", "Payment failed with message: '{0}'", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_ORDER_NOT_FOUND = new MessageCode("ERR_PAYMENT_ORDER_NOT_FOUND", "Payment failed because orderId:'{0}' not found or total = 0", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PRODUCTFAMILY_ORDER_NOT_FOUND = new MessageCode("ERR_PRODUCTFAMILY_ORDER_NOT_FOUND", "Payment failed because product family for order '{0}' not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_DISABLED_TOKENIZATION = new MessageCode("ERR_PAYMENT_DISABLED_TOKENIZATION", "Payment failed because of disabled payment tokenization", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_CUSTOMER_LOGGED_CANT_PAY_ORDER = new MessageCode("ERR_PAYMENT_CUSTOMER_LOGGED_CANT_PAY_ORDER", "Payment failed because orderId:'{0}' can't be payed by customerId:'{1}'", MessageCode.enMessageType.Error);

        public static MessageCode ERR_ORDER_GET_TOTALORDER_FAILED = new MessageCode("ERR_ORDER_GET_TOTALORDER_FAILED", "OrderTotal Get failed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_GET_TOTALORDER_NOT_ALLOWED = new MessageCode("ERR_ORDER_GET_TOTALORDER_NOT_ALLOWED", "OrderTotal Get failed CustomerId:{0} not allowed to get total of order id:{1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_ORDER_JUST_PAYED = new MessageCode("ERR_PAYMENT_ORDER_JUST_PAYED", "OrderId:{0} is just paid", MessageCode.enMessageType.Error);
        
        public static MessageCode ERR_PAYMENT_SDDPAYMENTPERMISSION_EMPTYLOGIN = new MessageCode("ERR_PAYMENT_SDDPAYMENTPERMISSION_EMPTYLOGIN", "Login must be enhanced", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_SDDPAYMENTPERMISSION_LOGINOTFOUND = new MessageCode("ERR_PAYMENT_SDDPAYMENTPERMISSION_LOGINOTFOUND", "Login not found", MessageCode.enMessageType.Error);
    }
}
