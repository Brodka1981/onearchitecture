namespace Aruba
{
    public static class MessageCodesPaymentReconciliation
    {
        public static MessageCode ERR_DIFFERENTPAYMENT_ERROR = new MessageCode("ERR_DIFFERENTPAYMENT_ERROR", "Payment '{0}' is assigned to order '{1}' while on stream order is specified '{2}'.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_UNEXPECTED_ERROR = new MessageCode("ERR_UNEXPECTED_ERROR", "Error encountered '{0}'.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATEPAYMENT_ERROR = new MessageCode("ERR_CREATEPAYMENT_ERROR", "Error encountered '{0}'.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ROLLBACK_CREATEPAYMENT_ERROR = new MessageCode("ERR_ROLLBACK_CREATEPAYMENT_ERROR", "Error encountered '{0}'.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATEPAYMENT_FAILED = new MessageCode("ERR_CREATEPAYMENT_FAILED", "Error while creating payment CodAuth:'{0}', cartDate:'{1}', Amount: '{2}'. Could not continue, try again later.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATEPAYMENT_NO_SCRAP_FAILED = new MessageCode("ERR_CREATEPAYMENT_NO_SCRAP_FAILED", "Error while creating payment, Scrap payment could not be created due to parameter 'enableScrapCreationTechnorail=false'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_UPDATEPAYMENT_FAILED = new MessageCode("ERR_UPDATEPAYMENT_FAILED", "Error while setting Account Statement Date (DataConto) for payment '{1}'. Could not continue, try again later.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CHECKISBUNDLE_HOSTING = new MessageCode("ERR_CHECKISBUNDLE_HOSTING", "Error while calling WCFBundleHosting. Error['{0}']", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETMAINORDERBYSECONDARY = new MessageCode("ERR_GETMAINORDERBYSECONDARY", "Error while searching the main orderId.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDORDERDATA_NOT_FOUND = new MessageCode("ERR_CLOUDORDERDATA_NOT_FOUND", "Error while searching the Order cloud. {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REFUNDPAYMENT_NOT_FOUND = new MessageCode("ERR_REFUNDPAYMENT_NOT_FOUND", "Error Refund payment not found on OrderIds '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SETPAID_FAILED = new MessageCode("ERR_SETPAID_FAILED", "Error during set paid on OrderIds '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_UPDATEORDERCOST_FAILED = new MessageCode("ERR_UPDATEORDERCOST_FAILED", "Error during order cost update on OrderIds '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CHECKPROCESS_FAILED = new MessageCode("ERR_CHECKPROCESS_FAILED", "Error encountered '{0}'.", MessageCode.enMessageType.Error);

    }
}
