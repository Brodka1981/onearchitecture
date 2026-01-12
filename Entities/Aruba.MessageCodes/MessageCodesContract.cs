using System;

namespace Aruba
{
    public static class MessageCodesContract
    {
        public static MessageCode VLD_CONTRACT_SIGNATURE_DATA_REQUIRED = new MessageCode("VLD_CONTRACT_SIGNATURE_DATA_REQUIRED", "Contract signature data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTRACT_CODE_REQUIRED = new MessageCode("VLD_CONTRACT_SIGNATURE_CONTRACT_CODE_REQUIRED", "Contract code is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTRACT_SIGNATURE_CONTENT_REQUIRED = new MessageCode("VLD_CONTRACT_SIGNATURE_CONTENT_REQUIRED", "Signature content is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTRACT_SIGN_REQUIRED = new MessageCode("VLD_CONTRACT_SIGN_REQUIRED", "Contract must be signed because it is mandatory.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTRACT_SIGNATURE_WORKFLOWID_OR_PRODUCTFAMILYID_REQUIRED = new MessageCode("VLD_CONTRACT_SIGNATURE_WORKFLOWID_OR_PRODUCTFAMILYID_REQUIRED", "WorkflowID or ProductFamilyID is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTRACT_SIGNATURE_ID_REQUIRED = new MessageCode("VLD_CONTRACT_SIGNATURE_ID_REQUIRED", "Contract signature ID is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CONTRACT_SIGNATURE_COMPANY_ID_REQUIRED = new MessageCode("VLD_CONTRACT_SIGNATURE_COMPANY_ID_REQUIRED", "Contract signature company ID is required.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CONTRACT_SIGNATURE_UPDATE_FAILED = new MessageCode("ERR_CONTRACT_SIGNATURE_UPDATE_FAILED", "Error encountered while trying to update contract signature.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_SIGNATURE_CREATE_FAILED = new MessageCode("ERR_CONTRACT_SIGNATURE_CREATE_FAILED", "Error encountered while trying to create contract signature.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_SIGNATURE_DELETE_FAILED = new MessageCode("ERR_CONTRACT_SIGNATURE_DELETE_FAILED", "Error encountered while trying to delete contract signature.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_CREATE_PRODUCT_FAILED = new MessageCode("ERR_CONTRACT_CREATE_PRODUCT_FAILED", "Error encountered while trying to create product contract.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_CREATE_WORKFLOW_FAILED = new MessageCode("ERR_CONTRACT_CREATE_WORKFLOW_FAILED", "Error encountered while trying to create workflow contract.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CONTRACT_LEGAL_FETCH_FAILED = new MessageCode("ERR_CONTRACT_LEGAL_FETCH_FAILED", "Error encountered while retrieving legal contracts data.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_SIGNATURE_FETCH_FAILED = new MessageCode("ERR_CONTRACT_SIGNATURE_FETCH_FAILED", "Error encountered while retrieving contract signature data.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_GDPR_LEGAL_CONTRACTS_FETCH_FAILED = new MessageCode("GET_GDPR_LEGAL_CONTRACTS_FAILED", "Error encountered while retrieving gdpr legal contracts data.", MessageCode.enMessageType.Error);        
        public static MessageCode ERR_GET_GDPR_LEGAL_CONTRACTS_FAILED = new MessageCode("GET_GDPR_LEGAL_CONTRACTS_FAILED", "Invalid response from GDPR asmx service - GetContracts. ResultCode: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SET_GDPR_LEGAL_CONTRACTS_CONSENSUS_FAILED = new MessageCode("ERR_SET_GDPR_LEGAL_CONTRACTS_CONSENSUS_FAILED", "Invalid response from GDPR asmx service - SetContractsConcensus. ResultCode: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_GDPR_CONTRACTS_INFO_FAILED = new MessageCode("ERR_GET_GDPR_CONTRACTS_INFO_FAILED", "Invalid response from GDPR asmx service - GetContractInfoByIds. ResultCode: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_GDPR_REMOVE_MARKETING_CONSENSUS = new MessageCode("ERR_GET_GDPR_REMOVE_MARKETING_CONSENSUS", "Error encountered while calling gdprService.RemoveMarketingConsensus. ResultCode: {0} ResultMessage: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_GDPR_GET_PRIVACY = new MessageCode("ERR_GET_GDPR_GET_PRIVACY", "Error encountered while calling gdprService.GetGdprPrivacy. ResultCode: {0} ResultMessage: {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CONTRACT_CUSTOMER_ID_MISMATCH = new MessageCode("ERR_CONTRACT_CUSTOMER_ID_MISMATCH", "Error encountered while retrieving contract signature data, customer Id mismatch.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_HTTPCONTEXT_VALUE_MISSING = new MessageCode("ERR_CONTRACT_HTTPCONTEXT_VALUE_MISSING", "Error encountered while retrieving contract signature data, HttpContext value missing.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CONTRACT_GET_FAILED = new MessageCode("ERR_CONTRACT_GET_FAILED", "Error encountered while retrieving contracts.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CONTRACT_ACTIVATE_CONTRACT_FAILED = new MessageCode("ERR_CONTRACT_ACTIVATE_CONTRACT_FAILED", "Error encountered while contract activate.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_REVERSE_ACTIVATE_CONTRACT_FAILED = new MessageCode("ERR_CONTRACT_REVERSE_ACTIVATE_CONTRACT_FAILED", "Error encountered while reverse contract activate.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_REVERSE_CREATE_SERVICE_FAILED = new MessageCode("ERR_CONTRACT_REVERSE_CREATE_SERVICE_FAILED", "Error encountered while reverse create services.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CONTRACT_REVERSE_MAP_CONTRACT_SERVICES_FAILED = new MessageCode("ERR_CONTRACT_REVERSE_MAP_CONTRACT_SERVICES_FAILED", "Error encountered while reverse mapping contract with services.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CONTRACT_ALERT_EXPIRING_CONTRACTS_FAILED = new MessageCode("ERR_CONTRACT_ALERT_EXPIRING_CONTRACTS_FAILED", "Error encountered while alerting customers of expiring contracts.", MessageCode.enMessageType.Error);


        public static MessageCode ERR_CONTRACT_DELETE_MARKETING_CONSENSUS_CUSTOMER_NOT_FOUND = new MessageCode("ERR_CONTRACT_DELETE_MARKETING_CONSENSUS_CUSTOMER_NOT_FOUND", "Error deleting marketing consensus for customer: not found a customer with IdAnagrafica: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_DELETE_MARKETING_CONSENSUS_INVALID_MAIL_HASH = new MessageCode("ERR_CONTRACT_DELETE_MARKETING_CONSENSUS_INVALID_MAIL_HASH", "Error deleting marketing consensus for customer: customer mail hash and request input hash don't match.", MessageCode.enMessageType.Error);
    }
}