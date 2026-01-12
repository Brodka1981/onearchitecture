namespace Aruba.Business.ReadModel
{
    public class OFNoticeProcessingResult
    {
        public string NotificationId { get; set; }
        public string Result { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
    }

    public static class OFNoticeProcessingResultCode
    {
        public static readonly string[] ValidOptions = { Success, Failure };

        public const string Success = "0";
        public const string Failure = "1";
    }

    public static class OFNoticeProcessingResultReasonCode
    {
        public static readonly string[] ValidOptions = { GeneralProcessingError, RequiredValueValidationError, InvalidValueValidationError, NoticeProcessingError };

        public const string GeneralProcessingError = "A00";
        public const string RequiredValueValidationError = "A01";
        public const string InvalidValueValidationError = "A02";
        public const string NoticeProcessingError = "A03";
    }
}