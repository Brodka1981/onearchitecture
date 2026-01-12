using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class SpidOTPServices : SpidCredential
    {
        /// <summary>
        /// 1 (SPID_OTP_MOBILE), 2 (SPID_OTP_DISPLAY), 3(SPID_OTP_USB), 4(SPID_OTP_DISPLAY_CARD)
        /// </summary>
        public SpidOtpType OTPType { get; set; }
    }
}
