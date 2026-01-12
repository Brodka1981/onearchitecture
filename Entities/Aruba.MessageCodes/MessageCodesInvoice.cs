namespace Aruba
{
    public static class MessageCodesInvoice
    {
        public static MessageCode ERR_SETINVOICEINGDATA = new MessageCode("ERR_SETINVOICEINGDATA", "Error during SetInvoicingData StatusCode:'{0}' Error:'{1}' Uri:'{2}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SETINVOICEINGDATA_GENERIC = new MessageCode("ERR_SETINVOICEINGDATA_GENERIC", "Error during SetInvoicingData", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETINVOICEINGDATA = new MessageCode("ERR_GETINVOICEINGDATA", "Error during GetInvoicingData StatusCode:'{0}' Error:'{1}' Uri:'{2}' ", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SETINVOICEDATA_INVALID_ORDER = new MessageCode("ERR_SETINVOICEDATA_INVALID_ORDER", "Error during SetInvoiceData, user {0} can't set invoice data for order {1}", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SETINVOICEDATA_INVALID_OWNER = new MessageCode("VLD_SETINVOICEDATA_INVALID_OWNER", "User is not invoice's owner", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SETINVOICEDATA_INVOICE_REQUIRED = new MessageCode("VLD_SETINVOICEDATA_INVOICE_REQUIRED", "Invoice is requiered", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SETINVOICEDATA_INVOICE_NOTEXISTS = new MessageCode("VLD_SETINVOICEDATA_INVOICE_NOTEXISTS", "Invoice not exist in remote system", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SETINVOICEDATA_SERVICES_LIST_IS_EMPTY = new MessageCode("VLD_SETINVOICEDATA_SERVICES_LIST_IS_EMPTY", "There aren't any service associated with invoice", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GETREJECTEDINVOICEDATA_WRONG_INVOICE_USER = new MessageCode("ERR_GETREJECTEDINVOICEDATA_WRONG_INVOICE_USER", "Requested invoice does not belong tu user {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SETCUSTOMERAREAINVOICEDATA_INVALID_ORDER = new MessageCode("ERR_SETCUSTOMERAREAINVOICEDATA_INVALID_ORDER", "Missing orders for invoiceId in SetCustomerAreaInvoiceData", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GETREJECTEDINVOICEIDS_WEBSERVICE_ERROR = new MessageCode("ERR_GETREJECTEDINVOICEIDS_WEBSERVICE_ERROR", "Error appeared in external web service with message: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETREJECTEDINVOICEDATA_WEBSERVICE_ERROR = new MessageCode("ERR_GETREJECTEDINVOICEDATA_WEBSERVICE_ERROR", "Error appeared in external web service with message: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETREJECTEDINVOICEIDS = new MessageCode("ERR_GETREJECTEDINVOICEIDS", "Error while getting rejected invoice ids: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETREJECTEDINVOICEDATA = new MessageCode("ERR_GETREJECTEDINVOICEDATA", "Error while getting rejected invoice data: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GETCONSOLIDATEINVOCING = new MessageCode("ERR_GETCONSOLIDATEINVOCING", "Error during GetConsolidateInvoicingData StatusCode:'{0}' Error:'{1}' Uri:'{2}' ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETCONSOLIDATEINVOCING_WRONG_INVOICE_USER = new MessageCode("ERR_GETCONSOLIDATEINVOCING_WRONG_INVOICE_USER", "Requested invoice does not belong tu user {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETINVOICEDOCUMENT_NOTEXISTS = new MessageCode("ERR_GETINVOICEDOCUMENT_NOTEXISTS", "Invoice document not exists", MessageCode.enMessageType.Error);

        public static MessageCode ERR_INVOICEGATEWAY_APIREQUESTFAILURE = new MessageCode("ERR_INVOICEGATEWAY_APIREQUESTFAILURE", "Unable to send request to invoice service. See Details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVOICEGATEWAY_GETINVOICES = new MessageCode("ERR_INVOICEGATEWAY_GETINVOICES", "Error during GetInvoices", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVOICEGATEWAY_DOWNLOADINVOICE = new MessageCode("ERR_INVOICEGATEWAY_DOWNLOADINVOICE", "Error during DownloadInvoice", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVOICEGATEWAY_GETINVOICES_RESPONSENOTVALID = new MessageCode("ERR_INVOICEGATEWAY_GETINVOICES_RESPONSENOTVALID", "Response returned by invoice API is not valid. Payload: {0}, Status: {1}, Content: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVOICEGATEWAY_GETINVOICES_REQUESTREJECTED = new MessageCode("ERR_INVOICEGATEWAY_GETINVOICES_REQUESTREJECTED", "Request was rejected by invoice API with error:  Payload: {0}, Response: {1}", MessageCode.enMessageType.Error);
    }
}