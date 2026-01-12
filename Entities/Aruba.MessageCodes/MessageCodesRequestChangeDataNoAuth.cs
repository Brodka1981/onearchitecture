namespace Aruba
{
    public class MessageCodesRequestChangeDataNoAuth
    {
        public static MessageCode ERR_ACCEPT_REQUEST_AUTO = new MessageCode("ERR_ACCEPT_REQUEST_AUTO", "Error encountered '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ACCEPT_REQUEST_MANUAL = new MessageCode("ERR_ACCEPT_REQUEST_MANUAL", "Error encountered '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_OR_UPDATE_REQUEST = new MessageCode("ERR_CREATE_OR_UPDATE_REQUEST", "Error encountered '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_TRANSACTION= new MessageCode("ERR_CREATE_TRANSACTION", "Error encountered in method CreateTransaction", MessageCode.enMessageType.Error);
        public static MessageCode ERR_UPDATE_DOSSIER= new MessageCode("ERR_UPDATE_DOSSIER", "Error encountered in UpdateDossier workflow", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_DOSSIER = new MessageCode("ERR_CREATE_DOSSIER", "Error encountered in CreateDossier workflow", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CAMBIO_DATI_PEC_DOSSIER = new MessageCode("ERR_CAMBIO_DATI_PEC_DOSSIER", "Error encountered in RequestChangeDataNoAuthOnline_CambioDatiPEC workflow", MessageCode.enMessageType.Error);
        public static MessageCode ERR_JOB_COMMUNICATIONS = new MessageCode("ERR_JOB_COMMUNICATIONS", "Error encountered in communications JOB", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ELIMINATE_DOSSIER = new MessageCode("ERR_ELIMINATE_DOSSIER", "Error encountered in RequestChangeDataNoAuthOnline JOB EliminateDossier", MessageCode.enMessageType.Error);
        public static MessageCode ERR_TAKE_OVER_REQUEST = new MessageCode("ERR_TAKE_OVER_REQUEST", "Error encountered", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DELETE_REQUEST = new MessageCode("ERR_DELETE_REQUEST", "Error encountered", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INSERT_NOTE = new MessageCode("ERR_INSERT_NOTE", "Error encountered '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_REJECT_REQUEST = new MessageCode("ERR_REJECT_REQUEST", "Error encountered '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SET_ESCALATION_FLAG = new MessageCode("ERR_SET_ESCALATION_FLAG", "Error encountered", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUBMIT_REQUEST = new MessageCode("ERR_SUBMIT_REQUEST", "Error encountered '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_REQUEST_DETAILS = new MessageCode("ERR_GET_REQUEST_DETAILS", "Error encountered", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_REQUESTS = new MessageCode("ERR_GET_REQUESTS", "Error encountered", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_REQUEST_ATTACHMENT_PATHSHARE = new MessageCode("ERR_GET_REQUEST_ATTACHMENT_PATHSHARE", "Error encountered while getting the attachment from pathshare", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_REQUEST_ATTACHMENT_DOCFLY = new MessageCode("ERR_GET_REQUEST_ATTACHMENT_DOCFLY", "Error encountered while getting the attachment from docfly", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_REQUEST_ATTACHMENT_OBJECTSTORAGE = new MessageCode("ERR_GET_REQUEST_ATTACHMENT_OBJECTSTORAGE", "Error encountered while getting the attachment from shared object storage", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_REQUEST_ATTACHMENT_NOREFERENCES = new MessageCode("ERR_GET_REQUEST_ATTACHMENT_NOREFERENCES", "No reference found for attachment", MessageCode.enMessageType.Error);
        public static MessageCode VLD_FILE_CONTENT_INVALID = new MessageCode("VLD_FILE_CONTENT_INVALID", "File not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ADD_REQUEST_ATTACHMENT = new MessageCode("ERR_ADD_REQUEST_ATTACHMENT", "Error in Add Request Attachment {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_REQUEST_ATTACHMENT_FILE_UPLOADED = new MessageCode("ERR_GET_REQUEST_ATTACHMENT_FILE_UPLOADED", "GetRequestAttachmentFileUploaded returns NULL", MessageCode.enMessageType.Error);
        public static MessageCode ERR_POST_STORAGE_OBJECT = new MessageCode("ERR_POST_STORAGE_OBJECT", "Error durring the call of PostStorageObject method", MessageCode.enMessageType.Error);
        public static MessageCode ERR_POST_STORAGE_OBJECT_RESPONSE = new MessageCode("ERR_POST_STORAGE_OBJECT_RESPONSE", "Error in PostStorageObject method response. Response: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_NOT_ALLOWED_IN_STATE = new MessageCode("ERR_NOT_ALLOWED_IN_STATE", "Operation Not Allowed in State {0}", MessageCode.enMessageType.Error);
                                                                                                    
        public static MessageCode DISPLAY_GET_OTP_ERROR = new MessageCode("DISPLAY_GET_OTP_ERROR", "Error Status GET API with OTP: {0} Details: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_NOT_ALLOWED_FOR_OPERATOR = new MessageCode("ERR_NOT_ALLOWED_FOR_OPERATOR", "Operation Not Allowed for Operator {0}/{1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_RESET_PROGRESSTIME = new MessageCode("ERR_RESET_PROGRESSTIME", "Error in reset Progress Time", MessageCode.enMessageType.Error);

        public static MessageCode VLD_ATTACHMENT_FILE_CONTENT_INVALID = new MessageCode("VLD_ATTACHMENT_FILE_CONTENT_INVALID", "File Not valid", MessageCode.enMessageType.Error);

        public static MessageCode ERR_PROCESS_DOCFLY_ATTACHMENTS = new MessageCode("ERR_PROCESS_DOCFLY_ATTACHMENTS", "Error during process docfly documents {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_UPLOAD_DOCFLY_ATTACHMENTS = new MessageCode("ERR_UPLOAD_DOCFLY_ATTACHMENTS", "Error in UploadInDocFly: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DELETE_EXPIRED_REQUESTS = new MessageCode("ERR_DELETE_EXPIRED_REQUESTS", "Error during delete requests", MessageCode.enMessageType.Error);
        public static MessageCode JUST_TAKEN = new MessageCode("JUST_TAKEN", "Error during take over request. The request is just taken in progress by {0}/{1}", MessageCode.enMessageType.Error);
        public static MessageCode REQUEST_NOT_FOUND = new MessageCode("REQUEST_NOT_FOUND", "Request {0} not found", MessageCode.enMessageType.Error);
        public static MessageCode CUSTOMER_NOT_UNIQUE = new MessageCode("CUSTOMER_NOT_UNIQUE", "Request '{0}' can't accepted Auto because Customer is not unique", MessageCode.enMessageType.Error);
        public static MessageCode DISPLAY_TRUE_OTP_ERROR = new MessageCode("DISPLAY_TRUE_OTP_ERROR", "Error Status true but type is diffirent from DISPLAY  with OTP: {0}", MessageCode.enMessageType.Error);
        public static MessageCode CUSTOMER_DATA_ERROR = new MessageCode("CUSTOMER_DATA_ERROR", "Error with CustomerData: {0}", MessageCode.enMessageType.Error);
        public static MessageCode DISPLAY_OTP_ERROR = new MessageCode("DISPLAY_OTP_ERROR", "Error with DisplayOtp: {0} Errors {1}", MessageCode.enMessageType.Error);
        public static MessageCode DISPLAY_OTP_ERROR_LOG = new MessageCode("DISPLAY_OTP_ERROR_LOG", "Error with DisplayOtp: {0} with log: {1}", MessageCode.enMessageType.Error);
        public static MessageCode CUSTOMER_UPDATE_ERROR = new MessageCode("CUSTOMER_UPDATE_ERROR", "Update Customer error '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_AND_SET_PEC_CONTACT = new MessageCode("ERR_GET_AND_SET_PEC_CONTACT", "Error in SetPecCoreContacts: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_AND_SET_SUPERVISORE360_CONTACT = new MessageCode("ERR_GET_AND_SET_SUPERVISORE360_CONTACT", "Error in SetPecCoreContacts: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ATTACHMENTS_NOTFOUND = new MessageCode("ATTACHMENTS_NOTFOUND", "Attachments not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOCFLY_UPLOAD_PDA = new MessageCode("ERR_DOCFLY_UPLOAD_PDA", "Upload PDA Failed {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOCFLY_UPLOAD_IPDV = new MessageCode("ERR_DOCFLY_UPLOAD_IPDV", "Upload IPDV Failed {0}", MessageCode.enMessageType.Error);
        public static MessageCode CUSTOMER_NOT_FOUND = new MessageCode("CUSTOMER_NOT_FOUND", "Customers not found in Request", MessageCode.enMessageType.Error);
        public static MessageCode CUSTOMERID_NOT_PROVIDED = new MessageCode("CUSTOMERID_NOT_PROVIDED", "Parameter CustomerId not found or customer not found in Request", MessageCode.enMessageType.Error);
        public static MessageCode SUBMIT_REQUEST_VALIDATION = new MessageCode("SUBMIT_REQUEST_VALIDATION", "Submit Request validation error: '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_AND_SET_PEC_CONTACT_CONSUMER = new MessageCode("ERR_GET_AND_SET_PEC_CONTACT_CONSUMER", "GetOldMailAndUpdatePECConsumerContacts error: '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode VLD_IP_FORMAT_INVALID = new MessageCode("VLD_IP_FORMAT_INVALID", "Value of IP column is invalid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DELETE_DOSSIER = new MessageCode("ERR_DELETE_DOSSIER", "Error in DeleteDossier workflow", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DELETE_DOSSIER_TRANSACTION = new MessageCode("ERR_DELETE_DOSSIER_TRANSACTION", "Error in DeleteTransaction from DeleteDossier workflow", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ID_TRANSACTION_NOT_FOUND = new MessageCode("ERR_ID_TRANSACTION_NOT_FOUND", "Id transaction not found in local database", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ID_TRANSACTION_NOT_FOUND_CIAM = new MessageCode("ERR_ID_TRANSACTION_NOT_FOUND", "Id transaction not found in CIAM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SET_IDS_TRANSACTION_STATUS = new MessageCode("ERR_SET_IDS_TRANSACTION_STATUS", "Error in SetIdsTransactionStatus", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONSERVATION_REMEDIATION = new MessageCode("ERR_CONSERVATION_REMEDIATION", "Error encountered '{0}'", MessageCode.enMessageType.Error);
    }
}

