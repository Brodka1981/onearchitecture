namespace Aruba
{
    public class MessageCodesOtp
    {
        public static MessageCode ERR_SEND_OTP_FAILED = new MessageCode("ERR_SEND_OTP_FAILED", "Error encountered while send OTP '{0}'", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CHECK_OTP_FAILED = new MessageCode("ERR_CHECK_OTP_FAILED", "Error encountered while check OTP '{0}'", MessageCode.enMessageType.Error);
    }
}