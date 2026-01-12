using Aruba.Business.DTO.CONNECTIVITY.MessageNet;
using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.Connectivity.MessageNet
{
    public interface IMessageNetServiceProvider
    {
        MNCallHistoryRawResult GetCallHistory(string userId, DateTimeOffset dateFrom, DateTimeOffset dateTo);
        MNCallHistoryRawResult GetCallHistoryReport(string reportId, string userId);
        ApiResult<MNCallHistoryReportsResult> GetCallHistoryReports(string userId);
        ApiResult<MNPortabilityDocumentsResult> GetPortabilityDocuments(string userId = null, string portabilityId = null, string documentId = null);
        ApiResult<MNPortabilityInfoResult> GetPortabilityInfo(string portabilityId);
        ApiResult<MNUserInfoResult> GetUserInfo(string userId);
        ApiResult<MNNumberInfoResult> GetNumberInfo(string number);
        ApiResult<MNAddUserCreditResult> AddUserCredit(string userId, float amount);
        ApiResult<MNDeleteUserResult> DeleteUser(string userId);
        ApiResult<MNSetPriceListResult> SetPriceList(string uri, string priceList);
        ApiResult<MNSendPrenotificationResult> SendPrenotification(MNSendPrenotificationRequest request);
        ApiResult<MNSendExecutionResult> SendExecution(MNSendExecutionRequest request);
        ApiResult<MNCreateUserResult> CreateUser(MNCreateUserRequest request);
        ApiResult<MNUploadDocumentResult> UploadDocument(MNUploadDocumentRequest request);
        ApiResult<MNActivateUriResult> ActivateUri(MNActivateUriRequest request);
        ApiResult<MNAddFlatResult> AddFlat(MNAddFlatRequest request);
        ApiResult<MNAvailableFlatsResult> GetAvailableFlats();
        ApiResult<MNShowFlatsResult> GetUriFlats(string uri);
        ApiResult<MNBookVoipNumberResult> BookVoipNumber(MNBookVoipNumberRequest request);
        ApiResult<MNBindAddressToNumberResult> BindAddressToNumber(MNBindAddressToNumberRequest request);
        ApiResult<MNActivateVoipNumberResult> ActivateVoipNumber(MNActivateVoipNumberRequest request);
        ApiResult<MNUploadDocumentNpResult> UploadDocumentNp(MNUploadDocumentNpRequest request);
        ApiResult<MNCreateRequestResult> CreatePortabilityRequest(MNCreateRequestRequest request);
    }
}