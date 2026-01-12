namespace Aruba
{
    public static class MessageCodesOperatorServiceInfo
    {
        public static MessageCode ERR_OPERATORSERVICEINFO_GETDEDICATEDSERVERINFO_FAILED = new MessageCode("ERR_OPERATORSERVICEINFO_GETDEDICATEDSERVERINFO_FAILED", "Error encountered while getting dedicated server info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATORSERVICEINFO_GETSERVERLISTBYRACKPOSITION_FAILED = new MessageCode("ERR_OPERATORSERVICEINFO_GETSERVERLISTBYRACKPOSITION_FAILED", "Error encountered while getting list of server in rack.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATORSERVICEINFO_GETSERVERLISTBYRACKPOSITION_REQUIREDFIELD = new MessageCode("ERR_OPERATORSERVICEINFO_GETSERVERLISTBYRACKPOSITION_REQUIREDFIELD", "The serverFarmCode field cannot be null.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATORSERVICEINFO_GetDedicatedServerUpDowngrade_FAILED = new MessageCode("ERR_OPERATORSERVICEINFO_GetDedicatedServerUpDowngrade_FAILED", "Error encountered while getting dedicated server info.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_OPERATORSERVICEINFO_GETLOGINSERVICES_LOGINREQUIRED = new MessageCode("VLD_OPERATORSERVICEINFO_GETLOGINSERVICES_LOGINREQUIRED", "The login parameter is required.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATORSERVICEINFO_GETLOGINSERVICES_FAILED = new MessageCode("ERR_OPERATORSERVICEINFO_GETLOGINSERVICES_FAILED", "Error encountered while getting login services.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_OPERATORSERVICEINFO_GETEXPIREDSERVICES_FAILED = new MessageCode("ERR_OPERATORSERVICEINFO_GETEXPIREDSERVICES_FAILED", "Error encountered while getting expired services info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATORSERVICEINFO_GETSERVICESTOENABLE_FAILED = new MessageCode("ERR_OPERATORSERVICEINFO_GETSERVICESTOENABLE_FAILED", "Error encountered while getting services to enable info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATORSERVICEINFO_GETSERVICEDETAIL_FAILED = new MessageCode("ERR_OPERATORSERVICEINFO_GETSERVICEDETAIL_FAILED", "Error encountered while getting service details info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_OPERATORSERVICEINFO_GETMULTIORDERSERVICES_FAILED = new MessageCode("ERR_OPERATORSERVICEINFO_GETMULTIORDERSERVICES_FAILED", "Error encountered while getting multiorder services info.", MessageCode.enMessageType.Error);

    }
}