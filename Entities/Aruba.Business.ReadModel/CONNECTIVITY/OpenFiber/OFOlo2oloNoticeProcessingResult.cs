namespace Aruba.Business.ReadModel
{
    public class OFOlo2oloNoticeProcessingResult
    {
        public bool Result { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
    }

    public static class OFOlo2oloNoticeProcessingResultReasonCode
    {
        public static readonly string[] ValidOptions = { GeneralServiceError, FormalValidationError, ProcessingValidationError };

        public const string GeneralServiceError = nameof(GeneralServiceError);
        public const string FormalValidationError = nameof(FormalValidationError);
        public const string ProcessingValidationError = nameof(ProcessingValidationError);
    }
}