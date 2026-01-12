namespace Aruba
{
    public class MessageCodesRequestChangeDataNoAuthOnline
    {
        public static MessageCode ERR_NULL_GUID = new MessageCode("ERR_NULL_GUID", "No Guid is provided'{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVALID_GUID_FORMAT = new MessageCode("ERR_INVALID_GUID_FORMAT", "Invalid Guid format '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_FILLUP_PDF_FILE_ANDSAVE = new MessageCode("ERR_FILLUP_PDF_FILE_ANDSAVE", "Error while creating or saving PDF ", MessageCode.enMessageType.Error);
    }
}

