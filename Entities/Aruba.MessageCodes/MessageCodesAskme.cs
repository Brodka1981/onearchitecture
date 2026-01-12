namespace Aruba
{
    public class MessageCodesAskme
    {
        public static MessageCode ERR_SUPPORTREQUEST_APICALL_FAILED = new MessageCode("ERR_SUPPORTREQUEST_APICALL_FAILED", "Error encountered while making call to askme server.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUPPORTREQUEST_ADD_COMMENT_FAILED = new MessageCode("ERR_SUPPORTREQUEST_ADD_COMMENT_FAILED", "Error encountered while adding comment to request.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUPPORTREQUEST_ADD_REQUEST_FAILED = new MessageCode("ERR_SUPPORTREQUEST_ADD_REQUEST_FAILED", "Error encountered while adding support request.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUPPORTREQUEST_GET_USER_FAILED = new MessageCode("ERR_SUPPORTREQUEST_GET_USER_FAILED", "Error encountered while getting user to add comment.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUPPORTREQUEST_GET_SUPPORTREQUESTS_FAILED = new MessageCode("ERR_SUPPORTREQUEST_GET_SUPPORTREQUESTS_FAILED", "Error encountered while getting support requests.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUPPORTREQUEST_GET_SUPPORTREQUEST_FAILED = new MessageCode("ERR_SUPPORTREQUEST_GET_SUPPORTREQUEST_FAILED", "Error encountered while getting support request.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SUPPORTREQUEST_GET_SUPPORTREQUESTFILE_FAILED = new MessageCode("ERR_SUPPORTREQUEST_GET_SUPPORTREQUESTFILE_FAILED", "Error encountered while getting support request attachment.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_SUPPORTREQUEST_INVALID_PARAMETERS = new MessageCode("VLD_SUPPORTREQUEST_INVALID_PARAMETERS", "Invalid parameters.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SUPPORTREQUEST_DESCRIPTION_REQUIRED = new MessageCode("VLD_SUPPORTREQUEST_DESCRIPTION_REQUIRED", "Parameter 'Description' is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SUPPORTREQUEST_SUBJECT_REQUIRED = new MessageCode("VLD_SUPPORTREQUEST_SUBJECT_REQUIRED", "Parameter 'Subject' is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SUPPORTREQUEST_PRIORITYCODE_REQUIRED = new MessageCode("VLD_SUPPORTREQUEST_PRIORITYCODE_REQUIRED", "Parameter 'PriorityCode' is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SUPPORTREQUEST_PARENTCODE_REQUIRED = new MessageCode("VLD_SUPPORTREQUEST_PARENTCODE_REQUIRED", "Parameter 'ParentCode' is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SUPPORTREQUEST_REQUESTTYPECODE_REQUIRED = new MessageCode("VLD_SUPPORTREQUEST_REQUESTTYPECODE_REQUIRED", "Parameter 'RequestTypeCode' is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SUPPORTREQUEST_SERVICECODE_REQUIRED = new MessageCode("VLD_SUPPORTREQUEST_SERVICECODE_REQUIRED", "Parameter 'ServiceCode' is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SUPPORTREQUEST_REQUESTID_REQUIRED = new MessageCode("VLD_SUPPORTREQUEST_REQUESTID_REQUIRED", "Parameter 'RequestId' is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SUPPORTREQUEST_NOTE_REQUIRED = new MessageCode("VLD_SUPPORTREQUEST_NOTE_REQUIRED", "Parameter 'Note' is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SUPPORTREQUEST_INVALID_USER_TYPE = new MessageCode("VLD_SUPPORTREQUEST_INVALID_USER_TYPE", "Action not allowed  for cloud user", MessageCode.enMessageType.Error);

    }
}