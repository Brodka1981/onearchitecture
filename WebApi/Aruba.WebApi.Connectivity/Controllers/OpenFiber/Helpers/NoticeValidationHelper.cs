using System;
using System.Collections;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers
{
    class NoticeValidationHelper
    {
        private readonly INoticeValidationResultFormatter resultFormatter;

        public NoticeValidationHelper(INoticeValidationResultFormatter resultFormatter)
        {
            this.resultFormatter = resultFormatter;
        }

        public void ValidateString(string ofFieldName, string oneArchFieldName, string value, bool isRequired, int maxLength, int? minLength = null)
        {
            if (isRequired && string.IsNullOrWhiteSpace(value))
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar($"{oneArchFieldName} ({ofFieldName})"),
                    resultFormatter.RequiredValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar(ofFieldName).Message
                );
            }

            if (value != null && value.Length > maxLength)
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUETOOLONG.AddPar($"{oneArchFieldName} ({ofFieldName})", maxLength),
                    resultFormatter.InvalidValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUETOOLONG.AddPar(ofFieldName, maxLength).Message
                );
            }

            if (value != null && minLength.HasValue && value.Length < minLength.Value)
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUETOOSHORT.AddPar($"{oneArchFieldName} ({ofFieldName})", minLength.Value),
                    resultFormatter.InvalidValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUETOOSHORT.AddPar(ofFieldName, minLength.Value).Message
                );
            }
        }

        public void ValidateNumber(string ofFieldName, string oneArchFieldName, int? value, bool isRequired, int minValue, int maxValue)
        {
            if (isRequired && !value.HasValue)
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar($"{oneArchFieldName} ({ofFieldName})"),
                    resultFormatter.RequiredValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar(ofFieldName).Message
                );
            }

            if (value.HasValue && (value.Value < minValue || value.Value > maxValue))
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEOUTOFRANGE.AddPar($"{oneArchFieldName} ({ofFieldName})", minValue, maxValue),
                    resultFormatter.InvalidValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEOUTOFRANGE.AddPar(ofFieldName, minValue, maxValue).Message
                );
            }
        }

        public void ValidateOption(string ofFieldName, string oneArchFieldName, string value, bool isRequired, string[] validOptions)
        {
            if (isRequired && string.IsNullOrWhiteSpace(value))
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar($"{oneArchFieldName} ({ofFieldName})"),
                    resultFormatter.RequiredValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar(ofFieldName).Message
                );
            }

            if (value != null && !validOptions.Any(validOption => string.Equals(validOption, value, StringComparison.InvariantCultureIgnoreCase)))
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar($"{oneArchFieldName} ({ofFieldName})"),
                    resultFormatter.InvalidValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar(ofFieldName).Message
                );
            }
        }

        public void ValidateDate(string ofFieldName, string oneArchFieldName, DateTime? value, bool isRequired)
        {
            if (isRequired && (!value.HasValue || value.Value == DateTime.MinValue))
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar($"{oneArchFieldName} ({ofFieldName})"),
                    resultFormatter.RequiredValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar(ofFieldName).Message
                );
            }

            if (value.HasValue && (value.Value < SqlDateTime.MinValue.Value || value.Value > SqlDateTime.MaxValue.Value))
            {
                string minValue = SqlDateTime.MinValue.Value.ToString("s", CultureInfo.InvariantCulture);
                string maxValue = SqlDateTime.MaxValue.Value.ToString("s", CultureInfo.InvariantCulture);

                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEOUTOFRANGE.AddPar($"{oneArchFieldName} ({ofFieldName})", minValue, maxValue),
                    resultFormatter.InvalidValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEOUTOFRANGE.AddPar(ofFieldName, minValue, maxValue).Message
                );
            }
        }

        public void ValidateTime(string ofFieldName, string oneArchFieldName, DateTime? value, bool isRequired)
        {
            if (isRequired && !value.HasValue)
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar($"{oneArchFieldName} ({ofFieldName})"),
                    resultFormatter.RequiredValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.AddPar(ofFieldName).Message
                );
            }
        }

        public void ValidateCollection(string ofFieldName, string oneArchFieldName, ICollection collection, int minCount, int? maxCount)
        {
            int count = collection?.Count ?? 0;

            if (count < minCount || maxCount.HasValue && count > maxCount.Value)
            {
                throw new NoticeValidationException(
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_COLLECTIONCOUNTNOTVALID.AddPar($"{oneArchFieldName} ({ofFieldName})", minCount, maxCount.HasValue ? maxCount.ToString() : "..."),
                    resultFormatter.InvalidValueValidationErrorCode,
                    MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_COLLECTIONCOUNTNOTVALID.AddPar(ofFieldName, minCount, maxCount.HasValue ? maxCount.ToString() : "...").Message
                );
            }
        }
    }

    class NoticeValidationException : ApplicationException
    {
        public MessageCode MessageCode { get; }
        public string ResultReasonCode { get; }
        public string ResultReasonMessage { get; }

        public NoticeValidationException(MessageCode messageCode, string resultReasonCode, string resultReasonMessage)
            : base("Processed notice is not valid.")
        {
            if (messageCode == null) throw new ArgumentNullException(nameof(messageCode));
            if (string.IsNullOrWhiteSpace(resultReasonCode)) throw new ArgumentNullException(nameof(resultReasonCode));
            if (string.IsNullOrWhiteSpace(resultReasonMessage)) throw new ArgumentNullException(nameof(resultReasonMessage));

            MessageCode = messageCode;
            ResultReasonCode = resultReasonCode;
            ResultReasonMessage = resultReasonMessage;
        }
    }

    interface INoticeValidationResultFormatter
    {
        string RequiredValueValidationErrorCode { get; }
        string InvalidValueValidationErrorCode { get; }
    }

    interface INoticeValidationResultFormatter<TOperationResult> : INoticeValidationResultFormatter
    {
        TOperationResult ToValidationResult(NoticeValidationException validationError, string notificationId);
    }

    class OpenFiberNoticeValidationResultFormatter : INoticeValidationResultFormatter<OFNoticeProcessingResult>
    {
        public string RequiredValueValidationErrorCode => OFNoticeProcessingResultReasonCode.RequiredValueValidationError;

        public string InvalidValueValidationErrorCode => OFNoticeProcessingResultReasonCode.InvalidValueValidationError;

        public OFNoticeProcessingResult ToValidationResult(NoticeValidationException validationError, string notificationId) => new OFNoticeProcessingResult
        {
            NotificationId = notificationId ?? string.Empty,
            Result = validationError.MessageCode == null ? OFNoticeProcessingResultCode.Success : OFNoticeProcessingResultCode.Failure,
            ResultReasonCode = validationError.ResultReasonCode,
            ResultReasonMessage = validationError.ResultReasonMessage
        };
    }

    class Olo2oloNoticeValidationResultFormatter : INoticeValidationResultFormatter<OFOlo2oloNoticeProcessingResult>
    {
        public string RequiredValueValidationErrorCode => OFOlo2oloNoticeProcessingResultReasonCode.FormalValidationError;

        public string InvalidValueValidationErrorCode => OFOlo2oloNoticeProcessingResultReasonCode.FormalValidationError;

        public OFOlo2oloNoticeProcessingResult ToValidationResult(NoticeValidationException validationError, string notificationId) => new OFOlo2oloNoticeProcessingResult
        {
            Result = validationError.MessageCode == null,
            ResultReasonCode = validationError.ResultReasonCode,
            ResultReasonMessage = validationError.ResultReasonMessage
        };
    }

    class FWManualNoticeValidationResultFormatter : INoticeValidationResultFormatter<FWManualDeliveryNoticeProcessingResult>
    {
        public string RequiredValueValidationErrorCode => MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUEREQUIRED.Code;

        public string InvalidValueValidationErrorCode => MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.Code;

        public FWManualDeliveryNoticeProcessingResult ToValidationResult(NoticeValidationException validationError, string notificationId) => new FWManualDeliveryNoticeProcessingResult();
    }
}