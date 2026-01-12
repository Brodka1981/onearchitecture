
namespace Aruba
{
    public static class MessageCodesIntranetOperator
    {
        public static MessageCode ERR_IMPORT_INTRANET_OPERATORS_FAILED = new MessageCode("ERR_IMPORT_INTRANET_OPERATORS_FAILED", "Error encountered while importing intranet operators.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_CERBERO_LOGIN_FAILED = new MessageCode("ERR_CREATE_CERBERO_LOGIN_FAILED", "Error encountered while creating login in Cerbero.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SFTP_SYNC_REMOTE_GETFILES = new MessageCode("ERR_SFTP_SYNC_REMOTE_GETFILES", "Error encountered while Get files from Sftp, Message: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SFTP_SYNC_LOCAL_GETFILES = new MessageCode("ERR_SFTP_SYNC_LOCAL_GETFILES", "Error encountered while Get files from local folder, Message: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SFTP_SYNC_GET_NEWER = new MessageCode("ERR_SFTP_SYNC_GET_NEWER", "Error encountered while Get newer files, Message: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SFTP_SYNC_DOWNLOAD_AND_MOVE_FILE = new MessageCode("ERR_SFTP_SYNC_GET_NEWER", "Error encountered while Get newer files, Message: {0}", MessageCode.enMessageType.Error);
    }
}
