namespace Aruba
{
    public class MessageCodesCloudBackup
    {
        public static MessageCode ERR_CLOUDBACKUP_GET_BACKUP_ACCOUNT = new MessageCode("ERR_CLOUDBACKUP_GET_BACKUP_ACCOUNT", "Error while trying get user backup account", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDBACKUP_GET_STATISTICS_FAILED = new MessageCode("ERR_CLOUDBACKUP_GET_STATISTICS_FAILED", "Error while trying get statistics", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CLOUDBACKUP_ACCESS_DENIED = new MessageCode("VLD_CLOUDBACKUP_ACCESS_DENIED", "Backup account not belong to user", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUDBACKUP_BACKUPID_IS_NULL = new MessageCode("VLD_CLOUDBACKUP_BACKUPID_IS_NULL", "Backup account id cannot be null", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUDBACKUP_DATA_REQUIRED = new MessageCode("VLD_CLOUDBACKUP_DATA_REQUIRED", "Backup data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_CLOUDBACKUP_SERVICEID_REQUIRED = new MessageCode("VLD_CLOUDBACKUP_SERVICEID_REQUIRED", "Service id is required.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUDBACKUP_RESTORE_ACCOUNT_FAILED = new MessageCode("ERR_CLOUDBACKUP_RESTORE_ACCOUNT_FAILED", "Error while trying to set backup account atatus as active", MessageCode.enMessageType.Error);

    }
}
