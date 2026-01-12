using System;

namespace Aruba
{
    public static class MessageCodesServiceContract
    {
        public static MessageCode ERR_CONTRACTS_GET_FAILED = new MessageCode("ERR_CONTRACTS_GET_FAILED", "Error encountered while retrieving contracts.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_GET_FAILED = new MessageCode("ERR_CONTRACT_GET_FAILED", "Error encountered while retrieving contract.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_NOT_EXIST = new MessageCode("ERR_CONTRACT_NOT_EXIST", "Contract with ID={0} does not exist.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CONTRACT_NOT_EXIST_FOR_CUSTOMER = new MessageCode("ERR_CONTRACT_NOT_EXIST_FOR_CUSTOMER", "Contract with ID={0} does not exist for given customer.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_SERVICECONTRACTELEMENTSTATUS_SIGNATURE_DATA_REQUIRED = new MessageCode("VLD_SERVICECONTRACTELEMENTSTATUS_SIGNATURE_DATA_REQUIRED", "No valid contract element status.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICECONTRACTSTATUS_SIGNATURE_DATA_REQUIRED = new MessageCode("VLD_SERVICECONTRACTSTATUS_SIGNATURE_DATA_REQUIRED", "No valid contract status.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICECONTRACTELEMENT_NOT_MANUALLY_PROVISIONED = new MessageCode("VLD_SERVICECONTRACTELEMENT_NOT_MANUALLY_PROVISIONED", "ServiceContractElement not manually provisioned", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICECONTRACTELEMENT_STATUS_NOT_MANAGED = new MessageCode("VLD_SERVICECONTRACTELEMENT_STATUS_NOT_MANAGED", "ServiceContractElement Status and IsProcessing not managed", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICECONTRACTSTATUS_INPUT_NOT_VALID = new MessageCode("VLD_SERVICECONTRACTELEMENT_STATUS_NOT_MANAGED", "ServiceContract Status and IsProcessing not managed", MessageCode.enMessageType.Error);
        
        public static MessageCode ERR_PUT_SERVICECONTRACTSTATUS_FAILED = new MessageCode("ERR_PUT_SERVICECONTRACTSTATUS_FAILED", "Error updating Service Contract Status.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PUT_SERVICECONTRACTELEMENTSTATUS_FAILED = new MessageCode("ERR_PUT_SERVICECONTRACTELEMENTSTATUS_FAILED", "Error updating Service Contract element Status.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_POST_SERVICECONTRACTNOTE_FAILED = new MessageCode("ERR_POST_SERVICECONTRACTNOTE_FAILED", "Error posting contract note.", MessageCode.enMessageType.Error);



    }
}