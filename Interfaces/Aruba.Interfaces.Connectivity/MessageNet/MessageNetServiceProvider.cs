using Aruba.Business.DTO.CONNECTIVITY.MessageNet;
using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace Aruba.Interfaces.Connectivity.MessageNet
{
    public class MessageNetServiceProvider : IMessageNetServiceProvider
    {
        public string FormFieldPropertyNameValue<T>(string propertyName)
        {
            var att = typeof(T)
              .GetProperty(propertyName)
              .GetCustomAttribute<FormFieldPropertyNameAttribute>(false);

            return att.Name;

        }

        private readonly ApiClient apiClient;

        internal MessageNetServiceProvider()
        {
            apiClient = new ApiClient();
        }

        public ApiResult<MNUserInfoResult> GetUserInfo(string userId)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(CommonFormKeyNames.UserId, userId)
            };

            return apiClient.SubmitForm<MNUserInfoResult>(new[] { "api", "get_user_info" }, formFields);
        }

        public ApiResult<MNNumberInfoResult> GetNumberInfo(string number)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(CommonFormKeyNames.Number, number)
            };

            return apiClient.SubmitForm<MNNumberInfoResult>(new[] { "api", "get_number_info" }, formFields);
        }

        public ApiResult<MNPortabilityDocumentsResult> GetPortabilityDocuments(string userId = null, string portabilityId = null, string documentId = null)
        {
            var formFields = new List<KeyValuePair<string, string>>();

            if (!string.IsNullOrEmpty(userId))
                formFields.Add(new KeyValuePair<string, string>(CommonFormKeyNames.UserId, userId));
            else if (!string.IsNullOrEmpty(portabilityId))
                formFields.Add(new KeyValuePair<string, string>(CommonFormKeyNames.NpId, portabilityId));
            else if (!string.IsNullOrEmpty(documentId))
                formFields.Add(new KeyValuePair<string, string>(CommonFormKeyNames.Id, documentId));
            else
                throw new InvalidOperationException("At least one filter is required");

            return apiClient.SubmitForm<MNPortabilityDocumentsResult>(new[] { "np", "list_documents" }, formFields);
        }

        public ApiResult<MNPortabilityInfoResult> GetPortabilityInfo(string portabilityId)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(CommonFormKeyNames.NpId, portabilityId)
            };

            return apiClient.SubmitForm<MNPortabilityInfoResult>(new[] { "np", "get_np_info" }, formFields);
        }

        public MNCallHistoryRawResult GetCallHistory(string userId, DateTimeOffset dateFrom, DateTimeOffset dateTo)
        {
            const string DateTimeFormat = "yyyy-MM-dd";

            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(CommonFormKeyNames.UserId, userId),
                new KeyValuePair<string, string>(CommonFormKeyNames.From, dateFrom.UtcDateTime.ToString(DateTimeFormat)),
                new KeyValuePair<string, string>(CommonFormKeyNames.To, dateTo.UtcDateTime.ToString(DateTimeFormat)),
                //new KeyValuePair<string, string>(CommonFormKeyNames.FullDest, "0")
            };

            var result = apiClient.SubmitFormCsv(new[] { "api", "current_voip_report" }, formFields);
            result.EnsureSuccess();

            return new MNCallHistoryRawResult
            {
                CsvRows = result.ResponseContentRaw.Split('\n')
            };
        }

        public ApiResult<MNCallHistoryReportsResult> GetCallHistoryReports(string userId)
        {
            var formFields = new List<KeyValuePair<string, string>>();
            if (!string.IsNullOrEmpty(userId))
            {
                formFields.Add(new KeyValuePair<string, string>(CommonFormKeyNames.UserId, userId));
            }

            return apiClient.SubmitForm<MNCallHistoryReportsResult>(new[] { "api", "list_voip_reports" }, formFields);
        }

        public MNCallHistoryRawResult GetCallHistoryReport(string reportId, string userId)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(CommonFormKeyNames.Id, reportId)
            };

            if (!string.IsNullOrEmpty(userId))
            {
                formFields.Add(new KeyValuePair<string, string>(CommonFormKeyNames.UserId, userId));
            }

            var result = apiClient.SubmitFormCsv(new[] { "api", "download_voip_report" }, formFields);
            result.EnsureSuccess();

            return new MNCallHistoryRawResult
            {
                CsvRows = result.ResponseContentRaw.Split('\n')
            };
        }
        public ApiResult<MNSendPrenotificationResult> SendPrenotification(MNSendPrenotificationRequest request)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNSendPrenotificationRequest>(nameof(request.NpId)), request.NpId),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNSendPrenotificationRequest>(nameof(request.CodiceOrdineWhs)), request.CodiceOrdineWhs),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNSendPrenotificationRequest>(nameof(request.Dac)), request.Dac.ToString("s")),
            };

            return apiClient.SubmitForm<MNSendPrenotificationResult>(new[] { "np", "send_prenotification" }, formFields);
        }

        public ApiResult<MNSendExecutionResult> SendExecution(MNSendExecutionRequest request)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNSendExecutionRequest>(nameof(request.NpId)), request.NpId),
            };

            return apiClient.SubmitForm<MNSendExecutionResult>(new[] { "np", "send_execution" }, formFields);
        }

        public ApiResult<MNAddUserCreditResult> AddUserCredit(string userId, float amount)
        {
            var amountNormalized = Math.Round(amount * 100.0f, 2).ToString(CultureInfo.InvariantCulture.NumberFormat);

            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(CommonFormKeyNames.UserId, userId),
                new KeyValuePair<string, string>("amount", amountNormalized)
            };

            var result = apiClient.SubmitForm<MNAddUserCreditResult>(new[] { "api", "add_credit_to_user" }, formFields);

            return result;
        }

        public ApiResult<MNSetPriceListResult> SetPriceList(string uri, string priceList)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("uri", uri),
                new KeyValuePair<string, string>("listino", priceList)
            };

            var result = apiClient.SubmitForm<MNSetPriceListResult>(new[] { "api", "set_price_list" }, formFields);

            return result;
        }

        public ApiResult<MNDeleteUserResult> DeleteUser(string userId)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(CommonFormKeyNames.UserId, userId)
            };

            var result = apiClient.SubmitForm<MNDeleteUserResult>(new[] { "api", "delete_user" }, formFields);

            return result;
        }

        public ApiResult<MNCreateUserResult> CreateUser(MNCreateUserRequest request)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.FirstName)), request.FirstName),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.LastName)), request.LastName),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.Email)), request.Email),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.Private)), request.Private.ToString()),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.CF)), request.CF),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.VatNumber)), request.VatNumber),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.Address)), request.Address),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.City)), request.City),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.Province)), request.Province),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.Company)), request.Company),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.ZipCode)), request.ZipCode),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.Gender)), request.Gender),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateUserRequest>(nameof(request.Nationality)), request.Nationality),
            };

            return apiClient.SubmitForm<MNCreateUserResult>(new[] { "api", "create_user" }, formFields);
        }

        public ApiResult<MNUploadDocumentResult> UploadDocument(MNUploadDocumentRequest request)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentRequest>(nameof(request.UserId)), request.UserId),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentRequest>(nameof(request.Type)), request.Type),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentRequest>(nameof(request.DocumentNumber)), request.DocumentNumber),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentRequest>(nameof(request.Metadata)), request.Metadata),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentRequest>(nameof(request.DocumentIssueDate)), request.DocumentIssueDate.ToString("s")),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentRequest>(nameof(request.DocumentExpiringDate)), request.DocumentExpiringDate.ToString("s")),
            };

            return apiClient.SubmitForm<MNUploadDocumentResult>(new[] { "api", "upload_document" }, formFields, request.DocumentAttachments);
        }

        public ApiResult<MNActivateUriResult> ActivateUri(MNActivateUriRequest request)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNActivateUriRequest>(nameof(request.UserId)), request.UserId),
            };

            if (request.Uri != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Uri)), request.Uri.ToString()));

            if (request.Source != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Source)), request.Source));

            if (request.Password != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Uri)), request.Password));

            return apiClient.SubmitForm<MNActivateUriResult>(new[] { "api", "activate_uri" }, formFields);
        }

        public ApiResult<MNAddFlatResult> AddFlat(MNAddFlatRequest request)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNAddFlatRequest>(nameof(request.Uri)), request.Uri),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNAddFlatRequest>(nameof(request.FlatId)), request.FlatId.ToString()),
            };

            return apiClient.SubmitForm<MNAddFlatResult>(new[] { "api", "add_flat" }, formFields);
        }

        public ApiResult<MNAvailableFlatsResult> GetAvailableFlats()
        {
            var formFields = new List<KeyValuePair<string, string>>();

            return apiClient.SubmitForm<MNAvailableFlatsResult>(new[] { "api", "available_flats" }, formFields);
        }

        public ApiResult<MNBookVoipNumberResult> BookVoipNumber(MNBookVoipNumberRequest request)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNBookVoipNumberRequest>(nameof(request.UserId)), request.UserId),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNBookVoipNumberRequest>(nameof(request.Prefix)), request.Prefix),
            };

            return apiClient.SubmitForm<MNBookVoipNumberResult>(new[] { "api", "book_voip_number" }, formFields);
        }

        public ApiResult<MNBindAddressToNumberResult> BindAddressToNumber(MNBindAddressToNumberRequest request)
        {
            var town = request.Town.TrimStart('0');

            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNBindAddressToNumberRequest>(nameof(request.Number)), request.Number),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNBindAddressToNumberRequest>(nameof(request.Town)), town),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNBindAddressToNumberRequest>(nameof(request.Address)), request.Address),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNBindAddressToNumberRequest>(nameof(request.Cap)), request.Cap),
            };

            if (request.Location != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNBindAddressToNumberRequest>(nameof(request.Location)), request.Location));


            return apiClient.SubmitForm<MNBindAddressToNumberResult>(new[] { "api", "bind_address_to_number" }, formFields);
        }

        public ApiResult<MNActivateVoipNumberResult> ActivateVoipNumber(MNActivateVoipNumberRequest request)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNActivateVoipNumberRequest>(nameof(request.UserId)), request.UserId),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNActivateVoipNumberRequest>(nameof(request.Uri)), request.Uri),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNActivateVoipNumberRequest>(nameof(request.Number)), request.Number),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNActivateVoipNumberRequest>(nameof(request.Prefix)), request.Prefix)
            };

            if (request.Source != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Source)), request.Source));

            if (request.Pool != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Pool)), request.Pool));

            return apiClient.SubmitForm<MNActivateVoipNumberResult>(new[] { "api", "activate_voip_number" }, formFields);
        }

        public ApiResult<MNUploadDocumentNpResult> UploadDocumentNp(MNUploadDocumentNpRequest request)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentNpRequest>(nameof(request.UserId)), request.UserId),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentNpRequest>(nameof(request.Type)), request.Type),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentNpRequest>(nameof(request.NpId)), request.NpId),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentNpRequest>(nameof(request.Metadata)), request.Metadata),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentNpRequest>(nameof(request.DocumentIssueDate)), request.DocumentIssueDate.ToString("s")),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNUploadDocumentNpRequest>(nameof(request.DocumentExpiringDate)), request.DocumentExpiringDate.ToString("s")),
            };

            return apiClient.SubmitForm<MNUploadDocumentNpResult>(new[] { "np", "upload_document" }, formFields, request.DocumentAttachments);
        }

        public ApiResult<MNCreateRequestResult> CreatePortabilityRequest(MNCreateRequestRequest request)
        {
            var istatCode = request.CodIstat.TrimStart('0');

            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.UserId)), request.UserId),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.PortedNumber)), request.PortedNumber),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Type)), request.Type),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.AdditionalNumber)), request.AdditionalNumber.ToString()),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.MigrationCode)), request.MigrationCode),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.SurnameCompanyName)), request.SurnameCompanyName),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.CFoPI)), request.CFoPI),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Address)), request.Address),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.HouseNumber)), request.HouseNumber),
                new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.CodIstat)), istatCode),
            };

            if (request.Service != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Service)), request.Service));

            if (request.Del82 != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Del82)), request.Del82.ToString()));

            if (request.Dac != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Dac)), request.Dac.Value.ToString("s")));

            if (request.Mobile != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Mobile)), request.Mobile.ToString()));

            if (request.Size != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Size)), request.Size.ToString()));

            if (request.Root != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Root)), request.Root.ToString()));

            if (request.Uri != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Uri)), request.Uri));

            if (request.Place != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Place)), request.Place));

            if (request.Name != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.Name)), request.Name));

            if (request.AddServ != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.AddServ)), request.AddServ));

            if (request.AddNum != null)
                formFields.Add(new KeyValuePair<string, string>(FormFieldPropertyNameValue<MNCreateRequestRequest>(nameof(request.AddNum)), request.AddNum));

            return apiClient.SubmitForm<MNCreateRequestResult>(new[] { "np", "create_request" }, formFields);
        }

        public ApiResult<MNShowFlatsResult> GetUriFlats(string uri)
        {
            var formFields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("uri", uri),
            };

            var result = apiClient.SubmitForm<MNShowFlatsResult>(new[] { "api", "show_flats" }, formFields);

            return result;
        }
    }
}
