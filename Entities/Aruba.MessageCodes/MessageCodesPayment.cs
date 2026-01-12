namespace Aruba
{
    public static class MessageCodesPayment
    {
        public static MessageCode ERR_CBA_PAYCBACARD_FAILED = new MessageCode("ERR_CBA_PAYCBACARD_FAILED", "Error encountered while trying to call PayCBACard on CBA.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_DELETECARD_FAILED = new MessageCode("ERR_CBA_DELETECARD_FAILED", "Error encountered while trying to call DeleteCard on CBA.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_DELETEDEVICE_FAILED = new MessageCode("ERR_CBA_DELETEDEVICE_FAILED", "Error encountered while trying to call DeleteDevice on CBA.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_GETCARDS_FAILED = new MessageCode("ERR_CBA_GETCARDS_FAILED", "Error encountered while trying to call GetCards on CBA. ({0})", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_GETTRANSACTIONINFO_FAILED = new MessageCode("ERR_CBA_GETTRANSACTIONINFO_FAILED", "Error encountered while trying to call GetTransactionInfo on CBA.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_PAYANDREGISTERCREDITCARD_FAILED = new MessageCode("ERR_CBA_PAYANDREGISTERCREDITCARD_FAILED", "Error encountered while trying to call PayAndRegisterCreditCard on CBA. ({0})", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_REGISTERCREDITCARD_FAILED = new MessageCode("ERR_CBA_REGISTERCREDITCARD_FAILED", "Error encountered while trying to call RegisterCreditCard on CBA. ({0})", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_PAYCREDITCARD_FAILED = new MessageCode("ERR_CBA_PAYCREDITCARD_FAILED", "Error encountered while trying to call PayCreditCard on CBA. ({0})", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_GETPAYPALURL_FAILED = new MessageCode("ERR_CBA_GETPAYPALURL_FAILED", "Error encountered while trying to call GetPayPalUrl on CBA. ({0})", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_GETINGENICOURL_FAILED = new MessageCode("ERR_CBA_GETINGENICOURL_FAILED", "Error encountered while trying to call HostedCheckoutCreate on CBA. ({0})", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_CURRENCY_NOTSUPPORTED_FAILED = new MessageCode("ERR_CBA_CURRENCY_NOTSUPPORTED_FAILED", "Error encountered because CurrencyCode is not supported on CBA ({0})", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_GETHOSTEDCHECKOUT_FAILED = new MessageCode("ERR_CBA_GETHOSTEDCHECKOUT_FAILED", "Error encountered while trying to call GetPaymentStatus on CBA. ({0})", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_CONFIRMHOSTEDCHECKOUT_FAILED = new MessageCode("ERR_CBA_CONFIRMHOSTEDCHECKOUT_FAILED ", "Error encountered while trying to confirm HostedCheckout ({0})", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_CANCEL_PAYMENT_FAILED = new MessageCode("ERR_CBA_DELETE_PAYMENT_FAILED", "Error encountered while trying to cancel Payment", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CBA_CANCELPAYMENTORDERSDD = new MessageCode("ERR_CBA_CANCELPAYMENTORDERSDD", "Error encountered while trying to cancel SDD payment order. CBA error type: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SIGNALLEDPAYMENT_POSTSIGNALLEDPAYMENT_FAILED = new MessageCode("ERR_PAYMENT_POSTSIGNALLEDPAYMENT_FAILED", "Error encountered while trying to create Signalled Payment.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SIGNALLEDPAYMENT_PAYMENTTYPE_NOT_IMPLEMENTED = new MessageCode("ERR_SIGNALLEDPAYMENT_PAYMENTTYPE_NOT_IMPLEMENTED", "Error encountered while trying to manage Signalled Payments using a Payment Type not implemented.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SIGNALLEDPAYMENT_DATA_REQUIRED = new MessageCode("VLD_SIGNALLEDPAYMENT_DATA_REQUIRED", "Valid signalled payment data is required.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_POSTCREATEMANDATESDD_FAILED = new MessageCode("ERR_POSTCREATEMANDATESDD_FAILED", "Error encountered while trying to create mandate sdd. ({0})", MessageCode.enMessageType.Error);
        public static MessageCode VLD_POSTCREATEMANDATESDD_WRONGIBAN = new MessageCode("VLD_POSTCREATEMANDATESDD_WRONGIBAN", "Error encountered while trying to create mandate sdd. Wrong IBAN ({0})", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_POSTCREDITCARDPAYMENT_FAILED = new MessageCode("ERR_PAYMENT_POSTCREDITCARDPAYMENT_FAILED", "Error encountered while trying to post creditcard payment.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_DELETECREDITCARD_FAILED = new MessageCode("ERR_PAYMENT_DELETECREDITCARD_FAILED", "Error encountered while trying to delete creditcard.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETPAYMENTTYPEREDIRECTURL_FAILED = new MessageCode("ERR_PAYMENT_GETPAYMENTTYPEREDIRECTURL_FAILED", "Error encountered while trying to get payment type redirect url.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETPAYPALREDIRECTURL_FAILED = new MessageCode("ERR_PAYMENT_GETPAYPALREDIRECTURL_FAILED", "Error encountered while trying to get PayPal redirect url.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETINGENICOREDIRECTURL_FAILED = new MessageCode("ERR_PAYMENT_GETINGENICOREDIRECTURL_FAILED", "Error encountered while trying to get Ingenico redirect url.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETCREDITCARDREDIRECTURL_FAILED = new MessageCode("ERR_PAYMENT_GETCREDITCARDREDIRECTURL_FAILED ", "Error encountered while trying to get CreditCard redirect url.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETCREDITCARDS_FAILED = new MessageCode("ERR_PAYMENT_GETCREDITCARDS_FAILED ", "Error encountered while trying to get CreditCards.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_CONFIRMHOSTEDCHECKOUT_FAILED = new MessageCode("ERR_PAYMENT_CONFIRMHOSTEDCHECKOUT_FAILED ", "Error encountered while trying to confirm HostedCheckout", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETDEVICEPROVIDER_FAILED = new MessageCode("ERR_PAYMENT_GETDEVICEPROVIDER_FAILED ", "Error encountered while trying to get provider and device type for currenet device.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_POSTPAYMENT_FAILED = new MessageCode("ERR_PAYMENT_POSTPAYMENT_FAILED ", "Error encountered while trying to create Payment.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_PUTPAYMENT_FAILED = new MessageCode("ERR_PAYMENT_PUTPAYMENT_FAILED ", "Error encountered while trying to update Payment ID {0}.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PAYMENT_DATA_REQUIRED = new MessageCode("VLD_PAYMENT_DATA_REQUIRED", "Valid payment data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_AMOUNT_REQUIRED = new MessageCode("VLD_PAYMENT_AMOUNT_REQUIRED", "Valid payment amount is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_DATE_OUT_OF_RANGE = new MessageCode("VLD_PAYMENT_DATE_OUT_OF_RANGE", "Valid payment Date is required.Please check the date entered", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_REFERENCE_DATA_REQUIRED = new MessageCode("VLD_PAYMENT_REFERENCE_DATA_REQUIRED", "Valid payment reference is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_AUTHORIZATION_CODE_REQUIRED = new MessageCode("VLD_PAYMENT_AUTHORIZATION_CODE_REQUIRED", "Valid credit card authorization code is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_TRANSACTION_ID_REQUIRED = new MessageCode("VLD_PAYMENT_TRANSACTION_ID_REQUIRED", "Valid PayPal transaction ID is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_BANK_TRANSACTIONCODE_REQUIRED = new MessageCode("VLD_PAYMENT_BANK_TRANSACTIONCODE_REQUIRED", "Valid  Bank TransactionCode is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_POSTAL_SLIP_REF_REQUIRED = new MessageCode("VLD_PAYMENT_POSTAL_SLIP_REF_REQUIRED", "Valid  Postal slip reference is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_POST_OFFICE_REQUIRED = new MessageCode("VLD_PAYMENT_POST_OFFICE_REQUIRED", "Valid  Postal office is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_VCC_REQUIRED = new MessageCode("VLD_PAYMENT_VCC_REQUIRED", "Valid  VCC is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_ORDERS_REQUIRED = new MessageCode("VLD_PAYMENT_ORDERS_REQUIRED", "Valid  order(s) required.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PAYMENT_NOT_ENTIRELY_UTILIZED = new MessageCode("VLD_PAYMENT_NOT_ENTIRELY_UTILIZED", "Payment value not entirely utilized.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_EXCEED_ORDER_AMOUNT = new MessageCode("VLD_PAYMENT_EXCEED_ORDER_AMOUNT", "Payment exceed orderr amount.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ORDER_PAYMENT_STATUS_NOT_UPDATED = new MessageCode("ERR_ORDER_PAYMENT_STATUS_NOT_UPDATED", "Order payment status not updated for OrderID {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_PAYMENTS_FAILED = new MessageCode("ERR_GET_PAYMENTS_FAILED", "Error retreiving Payments", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_PAYMENT_FAILED = new MessageCode("ERR_GET_PAYMENT_FAILED", "Error retreiving Payment ID {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PAYMENT_TYPE_NOT_EXISTS = new MessageCode("VLD_PAYMENT_TYPE_NOT_EXISTS", "Payment type not exists", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_TYPE_NOT_SYNCHRONOUS = new MessageCode("VLD_PAYMENT_TYPE_NOT_SYNCHRONOUS", "Payment type not synchronous", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_TYPE_NOT_TOKENIZED = new MessageCode("VLD_PAYMENT_TYPE_NOT_TOKENIZED", "Payment type not tokenized", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SETPAID_CALLBACK_FAILED = new MessageCode("ERR_SETPAID_CALLBACK_FAILED", "Error encountered in set paid callback.", MessageCode.enMessageType.Error);


        public static MessageCode VLD_PAYMENT_FILE_TYPE_REQUIRED = new MessageCode("VLD_PAYMENT_FILE_TYPE_REQUIRED", "Valid Payment file type required ", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_FILE_SIZE_REQUIRED = new MessageCode("VLD_PAYMENT_FILE_VALID_SIZE_REQUIRED", "Valid Payment file size required ", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_FILE_FILENAME_REQUIRED = new MessageCode("VLD_PAYMENT_FILE_VALID_FILENAME_REQUIRED", "Valid Payment filename required as name provided {0} already exists for the company{1} ", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_FILE_EXTENSION_REQUIRED = new MessageCode("VLD_PAYMENT_FILE_EXTENSION_REQUIRED", "Valid Payment file extension required ", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_FILE_DATA_REQUIRED = new MessageCode("VLD_PAYMENT_FILE_DATA_REQUIRED", "Valid Payment file data required ", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_POSTPAYMENTFILE_STORAGE_FAILED = new MessageCode("ERR_PAYMENT_POSTPAYMENTFILE_STORAGE_FAILED", "Error encountered while storing the Payment File", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_POSTPAYMENTFILE_FAILED = new MessageCode("ERR_PAYMENT_POSTPAYMENTFILE_FAILED", "Error encountered during creation of Payment File ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETPAYMENT_FILE_TYPES_FAILED = new MessageCode("ERR_PAYMENT_GETPAYMENT_FILE_TYPES_FAILED", "Error encountered while getting Payment File types ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETPAYMENTFILES_FAILED = new MessageCode("ERR_PAYMENT_GETPAYMENTFILES_FAILED", "Error encountered while getting Payment Files ", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_GETDEVICES_FAILED = new MessageCode("ERR_PAYMENT_GETDEVICES_FAILED", "Error encountered while getting devices for automatic payments ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETDEVICE_FAILED = new MessageCode("ERR_PAYMENT_GETDEVICE_FAILED", "Error encountered while getting the requested device", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETDEVICESERVICES_FAILED = new MessageCode("ERR_PAYMENT_GETDEVICESERVICES_FAILED", "Error encountered while getting services for device payments ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETDEVICESERVICES_WRONG_OWNER = new MessageCode("ERR_PAYMENT_GETDEVICESERVICES_WRONG_OWNER", "Device is not assigned to current user", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_REPLACEDEVICEPAYMENT_FAILED = new MessageCode("ERR_PAYMENT_REPLACEDEVICEPAYMENT_FAILED", "Error encountered while replacing device payment ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_REPLACEDEVICEPAYMENT_CHANGE_FAILED = new MessageCode("ERR_PAYMENT_REPLACEDEVICEPAYMENT_CHANGE_FAILED", "Error encountered while replacing device payment ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_REPLACEDEVICEPAYMENT_DELETE_DEVICE_FAILED = new MessageCode("ERR_PAYMENT_REPLACEDEVICEPAYMENT_DELETE_DEVICE_FAILED", "Error encountered while delete device payment ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED = new MessageCode("ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED", "Error encountered while changing status of automatic payments ", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_REPLACEDEVICEPAYMENT_DATA_REQUIRED = new MessageCode("VLD_PAYMENT_REPLACEDEVICEPAYMENT_DATA_REQUIRED", "Valid ReplaceDevicePayment model required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_REPLACEDEVICEPAYMENT_DEVICEID_REQUIRED = new MessageCode("VLD_PAYMENT_REPLACEDEVICEPAYMENT_DEVICEID_REQUIRED", "DeviceId for source and destination are required.", MessageCode.enMessageType.Error);


        public static MessageCode VLD_PAYMENT_PUTAUTOMATICRENEWAL_EXPIRE_DATE_OUT_OF_RANGE = new MessageCode("VLD_PAYMENT_PUTAUTOMATICRENEWAL_EXPIRE_DATE_OUT_OF_RANGE", "Cannot set an automatic renewal for services that expires soon.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_PUTAUTOMATICRENEWAL_ALREADY_ENABLED = new MessageCode("VLD_PAYMENT_PUTAUTOMATICRENEWAL_ALREADY_ENABLED", "This service has already an association with a payment device", MessageCode.enMessageType.Error);

        public static MessageCode ERR_ADDARUBAPAYMENT_PAYMENTSUBTYPE_REQUIRED = new MessageCode("ERR_ADDARUBAPAYMENT_PAYMENTSUBTYPE_REQUIRED", "Error encountered while trying to add Aruba Pagamenti, paymentSubTypes required for this PaymentType.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_GETPAYMENTREDIRECTURL_FAILED = new MessageCode("ERR_PAYMENT_GETPAYMENTREDIRECTURL_FAILED", "Error encountered while retreive payment redirect url", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_ORDER_JUST_PAID = new MessageCode("ERR_PAYMENT_ORDER_JUST_PAID", "OrderId={0} just paid", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_PAYMENTSLIP_FOR_ORDER_NOTALLOWED_CUSTOMER = new MessageCode("ERR_GET_PAYMENTSLIP_FOR_ORDER_NOTALLOWED_CUSTOMER", "Customer not allowed to download payment slip for OrderId={0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_PAYMENTSLIP_FOR_ORDER_CUSTOMER_NOTFOUND = new MessageCode("ERR_GET_PAYMENTSLIP_FOR_ORDER_CUSTOMER_NOTFOUND", "CustomerId={0} not found", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_PAYMENTSLIP_FOR_ORDER_ORDER_NOTFOUND = new MessageCode("ERR_GET_PAYMENTSLIP_FOR_ORDER_ORDER_NOTFOUND", "OrderId={0} not found", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_GETALLOWEDPAYMENTTYPES_FAILED = new MessageCode("ERR_PAYMENT_GETALLOWEDPAYMENTTYPES_FAILED", "GetAllowedPaymentTypes failed", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GETFRAUDRISKASSESSMENT_FAILED = new MessageCode("ERR_GETFRAUDRISKASSESSMENT_FAILED", "GetFraudRiskAssessment failed", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SETFRAUDRISKASSESSMENTORDER_FAILED = new MessageCode("ERR_SETFRAUDRISKASSESSMENTORDER_FAILED", "SetRiskAssessmentOrder failed", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_GETSERVICEAUTOMATICPAYMENTSAUTHAMOUNT_ADDEBITIERROR = new MessageCode("ERR_PAYMENT_GETSERVICEAUTOMATICPAYMENTSAUTHAMOUNT_ADDEBITIERROR", "Error returned from Addebiti/GetServiceRenewOrderCostByService. Code: {0} Message: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETSERVICEAUTOMATICPAYMENTSAUTHAMOUNT_FAILED = new MessageCode("ERR_PAYMENT_GETSERVICEAUTOMATICPAYMENTSAUTHAMOUNT_FAILED", "Error encountered while getting service payment authentication amount.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_DEVICETYPENOTALLOWED = new MessageCode("VLD_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_DEVICETYPENOTALLOWED", "Specified device type '{0}' is not allowed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_AUTHORIZATIONFAILURE = new MessageCode("ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_AUTHORIZATIONFAILURE", "Unable to authorize payment. CBA/AuthorizeAutomaticPayments returned error ({0}): {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_AUTHORIZATIONSTATEUNKNOWN = new MessageCode("ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_AUTHORIZATIONSTATEUNKNOWN", "Unknown authorization state.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_REQUESTTYPEUNKNOWN = new MessageCode("ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_REQUESTTYPEUNKNOWN", "Unable to determine request type (incomplete input parameters).", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_PRODUCTFAMILYUNKNOWN = new MessageCode("ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_PRODUCTFAMILYUNKNOWN", "Unable to determine product family for service type '{0}'.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_CUSTOMERDATAFAILURE = new MessageCode("ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_CUSTOMERDATAFAILURE", "Unable to retrieve customer data.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_FAILED = new MessageCode("ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_FAILED", "Unexpected error was encountered while processing operation. See SystemException for more details.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_GETDEVICEAUTOMATICPAYMENTSAUTHAMOUNT_FAILED = new MessageCode("ERR_PAYMENT_GETDEVICEAUTOMATICPAYMENTSAUTHAMOUNT_FAILED", "Error encountered while getting device payment authentication amount.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETDEVICEAUTOMATICPAYMENTSAUTHAMOUNT_ADDEBITIERROR = new MessageCode("ERR_PAYMENT_GETDEVICEAUTOMATICPAYMENTSAUTHAMOUNT_ADDEBITIERROR", "Error returned from Addebiti/CalculateMaxAutoRenewAmount. Code: {0} Message: {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_GETLOGINAUTOMATICPAYMENTSAUTHAMOUNT_FAILED = new MessageCode("ERR_PAYMENT_GETLOGINAUTOMATICPAYMENTSAUTHAMOUNT_FAILED", "Error encountered while getting login payment authentication amount.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETLOGINAUTOMATICPAYMENTSAUTHAMOUNT_ADDEBITIERROR = new MessageCode("ERR_PAYMENT_GETLOGINAUTOMATICPAYMENTSAUTHAMOUNT_ADDEBITIERROR", "Error returned from Addebiti/CalculateMaxAutoRenewAmount. Code: {0} Message: {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_MAPDEVICETYPE_FAILED = new MessageCode("ERR_PAYMENT_MAPDEVICETYPE_FAILED", "Error encountered while map device type", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_POSTCREATEMANDATESDD_FAILED = new MessageCode("ERR_PAYMENT_POSTCREATEMANDATESDD_FAILED", "Error encountered while create mandate sdd.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETSDDDEVICEINFO_FAILED = new MessageCode("ERR_PAYMENT_GETSDDDEVICEINFO_FAILED", "Error encountered while getting SDD device info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_IDANAGRAFICA_NOT_FOUND = new MessageCode("ERR_PAYMENT_IDANAGRAFICA_NOT_FOUND", "IDAnagrafica: {0} not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_IDANAGRAFICA_ISNULL = new MessageCode("ERR_PAYMENT_IDANAGRAFICA_ISNULL", "IDAnagrafica is null", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETPAGAMENTISDD_BYORDERID = new MessageCode("ERR_PAYMENT_GETPAGAMENTISDD_BYORDERID", "Error while getting mandateId", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PAYMENT_GETPSD2ALERTS_DATA_REQUIRED = new MessageCode("VLD_PAYMENT_GETPSD2ALERTS_DATA_REQUIRED", "Valid data required ", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PAYMENT_GETPSD2ALERTS_ALERTTYPE_REQUIRED = new MessageCode("VLD_PAYMENT_GETPSD2ALERTS_ALERTTYPE_REQUIRED", "Alert type required. AlertType: {0} ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_GETPSD2ALERTS_FAILED = new MessageCode("ERR_PAYMENT_GETPSD2ALERTS_FAILED", "Error encountered while getting PSD2 alerts.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_DELETEDEVICE_ADDEBITIPROCESSFAILED = new MessageCode("ERR_PAYMENT_DELETEDEVICE_ADDEBITIPROCESSFAILED ", "Error encountered while calling method AddebitiService.CBADeleteCard. ResultCode:{0} ResultMessage:{1}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_DELETEDEVICE_FAILED = new MessageCode("ERR_PAYMENT_DELETEDEVICE_FAILED ", "Error encountered while trying to delete device. Details: (DeviceId:{0}, DeviceType:{1}).", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_DELETEDEVICE_PREPAREDEVICEFAILED = new MessageCode("ERR_PAYMENT_DELETEDEVICE_PREPAREDEVICEFAILED ", "Error encountered while trying get device from CBA", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PAYMENT_DELETEDEVICE_INVALIDCBADEVICE = new MessageCode("ERR_PAYMENT_DELETEDEVICE_INVALIDCBADEVICE ", "Invalid device return from CBA (DeviceId:{2},DeviceType:{3}) for parameters to delete. Details: (DeviceId:{0}, DeviceType:{1}).", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PAYMENT_SDDPAYMENTPERMISSION_FAILED = new MessageCode("ERR_PAYMENT_SDDPAYMENTPERMISSION_FAILED", "Error encountered while getting sdd payment permission.", MessageCode.enMessageType.Error);
    
        public static MessageCode VLD_POSTCREATEMANDATESDD_IBANDOESNOTMATCHACCOUNTHOLDER = new MessageCode("VLD_POSTCREATEMANDATESDD_IBANDOESNOTMATCHACCOUNTHOLDER", "Error encountered while trying to create mandate sdd. Wrong IBAN ({0}) - does not match account holder", MessageCode.enMessageType.Error);
    }
}
