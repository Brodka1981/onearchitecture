using Aruba.Business.DTO.CONNECTIVITY.MessageNet;
using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using Aruba.Managment.DAL.ReadDAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading;

namespace Aruba.Interfaces.Connectivity.MessageNet
{
    public class MessageNetServiceProviderMock : IMessageNetServiceProvider
    {
        private const string MNPriceListId = "60442";
        private const string MNPriceListDescription = "Listino VOIP - Utenti Aruba - Protezione (No Estero)";
        private const string MNDocumentToBeValidated = "da_validare";

        private const float VatValue = 1.22f;

        private readonly DbContext arubaDeliveryDbContext;

        internal MessageNetServiceProviderMock()
        {
            arubaDeliveryDbContext = new ArubaDeliveryReadDAL().Context;
        }

        #region User

        public ApiResult<MNCreateUserResult> CreateUser(MNCreateUserRequest request)
        {
            return RunSafe(() =>
            {
                var user = new MockedUserInfo
                {
                    UserInfo = new MNUserInfoResult
                    {
                        UserId = GetNextId(),
                        Documents = new Dictionary<string, MNDocumentInfo>(),
                        Uris = new List<MNUriInfo>(),
                        Balance = new MNBalanceInfo
                        {
                            Balance = 0,
                            BalanceNet = 0,
                            TaxPercentage = "22"
                        },
                        IsActive = "0",
                        IsPrepaid = "0",
                        IsPrivacyLogVoip = "0",
                        Note = string.Empty
                    },
                    PortabilityInfo = null,
                    PortabilityDocuments = new List<MNPortabilityDocumentInfo>(),
                    MigrationCode = $"MC_{Guid.NewGuid()}"
                };

                UpdateMockedUserInfo(user.UserInfo.UserId, user);

                var result = new MNCreateUserResult() { UserId = user.UserInfo.UserId };
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNDeleteUserResult> DeleteUser(string userId)
        {
            return RunSafe(() =>
            {
                RemoveMockedUserInfo(userId);

                var result = new MNDeleteUserResult() { UserDeleted = true };
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNUserInfoResult> GetUserInfo(string userId)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(userId);
                return CreateSuccessResult(user.UserInfo);
            });
        }

        public ApiResult<MNUploadDocumentResult> UploadDocument(MNUploadDocumentRequest request)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(request.UserId);

                var documentId = GetNextId();
                var document = new MNDocumentInfo
                {
                    Type = request.Type,
                    Status = MNDocumentToBeValidated,
                    StatusDescription = "documento da validare",
                    IsValid = "0"
                };

                user.UserInfo.Documents.Add(documentId, document);
                UpdateMockedUserInfo(request.UserId, user);

                var result = new MNUploadDocumentResult { DocumentId = documentId };
                return CreateSuccessResult(result);
            });
        }

        #endregion

        #region Credit

        public ApiResult<MNAddUserCreditResult> AddUserCredit(string userId, float amount)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(userId);

                user.UserInfo.Balance.BalanceNet += amount;
                user.UserInfo.Balance.Balance += amount * VatValue;

                UpdateMockedUserInfo(userId, user);

                var result = new MNAddUserCreditResult { NewCredit = user.UserInfo.Balance.BalanceNet };
                return CreateSuccessResult(result);
            });
        }

#pragma warning disable CS0618 // Type or member is obsolete. Do not use request.Uri to get MockedUserInfo, at this point the DB is not updated yet
        public ApiResult<MNAddFlatResult> AddFlat(MNAddFlatRequest request)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(request.MockedUserId);

                var uriFlat = new MNUriFlat
                {
                    Id = GetNextId(),
                    Uri = request.Uri,
                    Status = "attivo_mocked",
                    FlatId = request.FlatId,
                    FlatName = "MockedStuff",
                    EndDate = DateTime.UtcNow.AddYears(1)
                };

                if (user.UriFlats == null)
                {
                    user.UriFlats = new List<MNUriFlat>();
                }

                user.UriFlats.Add(uriFlat);

                UpdateMockedUserInfo(request.MockedUserId, user);

                var result = new MNAddFlatResult() { Flat = uriFlat };
                return CreateSuccessResult(result);
            });
        }
#pragma warning restore CS0618 // Type or member is obsolete

        public ApiResult<MNAvailableFlatsResult> GetAvailableFlats()
        {
            var result = new MNAvailableFlatsResult()
            {
                Flats = new List<AvaliableFlat>
                {
                    new AvaliableFlat()
                    {
                        Id = "1",
                        Description = "MockedStuff"
                    }
                }
            };

            return CreateSuccessResult(result);
        }

        public ApiResult<MNShowFlatsResult> GetUriFlats(string uri)
        {
            return RunSafe(() =>
            {
                var userId = GetMessageNetUserIdFromMessageNetUri(uri);
                var user = GetMockedUserInfo(userId);

                var result = new MNShowFlatsResult() { Flats = user.UriFlats };
                return CreateSuccessResult(result);
            });
        }

        #endregion

        #region Voip

        public ApiResult<MNActivateUriResult> ActivateUri(MNActivateUriRequest request)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(request.UserId);

                var uriId = GetNextId();
                var uri = new MNUriInfo
                {
                    Uri = uriId,
                    UserId = user.UserInfo.UserId,
                    Cli = "DISABLED",
                    VirtualNumber = uriId,
                    GeographicNumbers = new Dictionary<string, MNGeographicNumberInfo>(),
                    Password = $"PSW_{Guid.NewGuid():N}",
                    PriceListId = MNPriceListId,
                    PriceListDescription = MNPriceListDescription
                };

                user.UserInfo.Uris.Add(uri);
                UpdateMockedUserInfo(request.UserId, user);

                var result = new MNActivateUriResult { Uri = uriId };
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNActivateVoipNumberResult> ActivateVoipNumber(MNActivateVoipNumberRequest request)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(request.UserId);
                var uri = user.UserInfo.Uris.First(x => x.Uri == request.Uri);

                uri.Cli = request.Number;
                uri.GeographicNumbers.Add(request.Number, new MNGeographicNumberInfo
                {
                    Source = "MNET",
                    Pool = "MNET5945_Mocked",
                    Status = "2",
                    Prefix = "999"
                });

                UpdateMockedUserInfo(request.UserId, user);

                var result = new MNActivateVoipNumberResult();
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNBindAddressToNumberResult> BindAddressToNumber(MNBindAddressToNumberRequest request)
        {
            return RunSafe(() =>
            {
                var result = new MNBindAddressToNumberResult();
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNBookVoipNumberResult> BookVoipNumber(MNBookVoipNumberRequest request)
        {
            return RunSafe(() =>
            {
                var result = new MNBookVoipNumberResult { Numero = GenerateNumber(request.Prefix) };
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNNumberInfoResult> GetNumberInfo(string number)
        {
            return RunSafe(() =>
            {
                var result = new MNNumberInfoResult { MigrationCode = $"MC_{Guid.NewGuid():N}" };
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNSetPriceListResult> SetPriceList(string uri, string priceList)
        {
            return RunSafe(() =>
            {
                var userId = GetMessageNetUserIdFromMessageNetUri(uri);
                var user = GetMockedUserInfo(userId);
                var uriObj = user.UserInfo.Uris.First(x => x.Uri == uri);

                uriObj.PriceListId = priceList;
                uriObj.PriceListDescription = "Changed priceList";

                UpdateMockedUserInfo(userId, user);

                var result = new MNSetPriceListResult();
                return CreateSuccessResult(result);
            });
        }

        #endregion

        #region Number Portability

        public ApiResult<MNCreateRequestResult> CreatePortabilityRequest(MNCreateRequestRequest request)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(request.UserId);

                var npId = GetNextId();
                user.PortabilityInfo = new MNPortabilityInfoResult
                {
                    Id = npId,
                    ContractDate = DateTime.Now,
                    UserId = request.UserId,
                    MigrationCode = request.MigrationCode,
                    Status = "missing_docs",
                    RejectReason = string.Empty,
                };

                UpdateMockedUserInfo(request.UserId, user);

                var result = new MNCreateRequestResult { Id = npId, Name = "???" };
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNPortabilityInfoResult> GetPortabilityInfo(string portabilityId)
        {
            return RunSafe(() =>
            {
                var userId = GetMessageNetUserIdFromMessageNetNpId(portabilityId);
                var user = GetMockedUserInfo(userId);

                return CreateSuccessResult(user.PortabilityInfo);
            });
        }

        public ApiResult<MNPortabilityDocumentsResult> GetPortabilityDocuments(string userId = null, string portabilityId = null, string documentId = null)
        {
            return RunSafe(() =>
            {
                if (userId == null)
                    userId = GetMessageNetUserIdFromMessageNetNpId(portabilityId);
                var user = GetMockedUserInfo(userId);

                var result = new MNPortabilityDocumentsResult { Documents = user.PortabilityDocuments };
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNUploadDocumentNpResult> UploadDocumentNp(MNUploadDocumentNpRequest request)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(request.UserId);

                var documentId = GetNextId();
                var document = new MNPortabilityDocumentInfo
                {
                    DocumentId = documentId,
                    PortabilityId = user.PortabilityInfo.Id,
                    Type = request.Type,
                    CreationDate = request.DocumentIssueDate,
                    ExpirationDate = request.DocumentExpiringDate,
                    Description = string.Empty,
                    StatusCode = MNDocumentToBeValidated,
                    RejectedReason = string.Empty,
                    IsValid = "0"
                };

                user.PortabilityDocuments.Add(document);
                UpdateMockedUserInfo(request.UserId, user);

                var result = new MNUploadDocumentNpResult { DocumentId = documentId };
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNSendPrenotificationResult> SendPrenotification(MNSendPrenotificationRequest request)
        {
            return RunSafe(() =>
            {
                var userId = GetMessageNetUserIdFromMessageNetNpId(request.NpId);
                var user = GetMockedUserInfo(userId);

                var result = new MNSendPrenotificationResult() { Id = user.PortabilityInfo.Id, Name = "MockedName" };
                return CreateSuccessResult(result);
            });
        }

        public ApiResult<MNSendExecutionResult> SendExecution(MNSendExecutionRequest request)
        {
            return RunSafe(() =>
            {
                var userId = GetMessageNetUserIdFromMessageNetNpId(request.NpId);
                var user = GetMockedUserInfo(userId);

                var result = new MNSendExecutionResult() { Id = user.PortabilityInfo.Id, Name = "MockedName" };
                return CreateSuccessResult(result);
            });
        }

        #endregion

        #region Reports

        public MNCallHistoryRawResult GetCallHistory(string userId, DateTimeOffset dateFrom, DateTimeOffset dateTo)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(userId);

                if (string.IsNullOrEmpty(user.RawReports))
                    return null;

                var result = new MNCallHistoryRawResult { CsvRows = user.RawReports.Split('\n') };
                return CreateSuccessResult(result);
            }).ResponseContent;
        }

        public ApiResult<MNCallHistoryReportsResult> GetCallHistoryReports(string userId)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(userId);

                if (string.IsNullOrEmpty(user.RawReports))
                    return null;

                var result = new MNCallHistoryReportsResult
                {
                    Reports = new List<MNCallHistoryReportInfo>
                    {
                        new MNCallHistoryReportInfo
                        {
                            ReportId = "MOCK123456",
                            UserId = userId,
                            StartDate = DateTime.MinValue,
                            EndDate = DateTime.MaxValue
                        }
                    }
                };
                return CreateSuccessResult(result);
            });
        }

        public MNCallHistoryRawResult GetCallHistoryReport(string reportId, string userId)
        {
            return RunSafe(() =>
            {
                var user = GetMockedUserInfo(userId);

                var result = new MNCallHistoryRawResult
                {
                    CsvRows = user.RawReports?.Split('\n') ?? new string[0]
                };
                return CreateSuccessResult(result);
            }).ResponseContent;
        }

        #endregion

        #region Logic

        private ApiResult<T> RunSafe<T>(Func<ApiResult<T>> func)
        {
            using (var dbTransaction = arubaDeliveryDbContext.Database.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    var result = func();
                    dbTransaction.Commit();

                    return result;
                }
                catch (Exception ex)
                {
                    dbTransaction.Rollback();

                    var result = CreateErrorResult(default(T));
                    result.ResponseRaw = ex.ToString();
                    result.ErrorDescription = ex.ToString();

                    return result;
                }
            }
        }

        private static ApiResult<T> CreateSuccessResult<T>(T content)
        {
            var result = new ApiResult<T>
            {
                ResponseContent = content,
                ResponseContentRaw = JsonConvert.SerializeObject(content),
                IsSuccess = true
            };

            return result;
        }

        private static ApiResult<T> CreateErrorResult<T>(T content)
        {
            var result = new ApiResult<T>
            {
                ResponseContent = content,
                IsSuccess = false
            };

            return result;
        }

        private MockedUserInfo GetMockedUserInfo(string messageNetUserId)
        {
            var raw = arubaDeliveryDbContext.Database.SqlQuery<string>("SELECT MessageNetMockedData " +
                "FROM FiberServiceVoiceData WITH (UPDLOCK) " +
                "WHERE Id=@p0", messageNetUserId)
                .First();

            return GetMockedUserInfoSafe(raw);
        }

        private void UpdateMockedUserInfo(string messageNetUserId, MockedUserInfo userInfo)
        {
            var raw = JsonConvert.SerializeObject(userInfo, Formatting.Indented);
            var rows = arubaDeliveryDbContext.Database.ExecuteSqlCommand("UPDATE FiberServiceVoiceData " +
                "SET MessageNetMockedData=@p1 " +
                "WHERE Id=@p0", messageNetUserId, raw);

            if (rows == 0) // No row updated
            {
                arubaDeliveryDbContext.Database.ExecuteSqlCommand("INSERT INTO FiberServiceVoiceData (Id, MessageNetMockedData)" +
                    "VALUES (@p0, @p1)", messageNetUserId, raw);
            }
        }

        private void RemoveMockedUserInfo(string messageNetUserId)
        {
            arubaDeliveryDbContext.Database.ExecuteSqlCommand("UPDATE FiberServiceVoiceData " +
                "SET MessageNetMockedData=NULL " +
                "WHERE Id=@p0", messageNetUserId);
        }

        private MockedUserInfo GetMockedUserInfoSafe(string raw)
        {
            MockedUserInfo userInfo;
            try
            {
                userInfo = JsonConvert.DeserializeObject<MockedUserInfo>(raw);
            }
            catch
            {
                userInfo = null;
            }

            // ensure compatibility with previously mocked data:

            if (userInfo?.UserInfo?.Balance != null && userInfo.UserInfo.Balance.TaxPercentage == null)
            {
                userInfo.UserInfo.Balance.TaxPercentage = "22";
            }

            return userInfo;
        }

        private string GetMessageNetUserIdFromMessageNetUri(string messageNetUri)
        {
            return arubaDeliveryDbContext.Database.SqlQuery<string>("SELECT MessageNetUserId " +
                "FROM FiberServiceVoices " +
                "WHERE MessageNetUri=@p0", messageNetUri)
                .FirstAsync().GetAwaiter().GetResult();
        }

        private string GetMessageNetUserIdFromMessageNetNpId(string npId)
        {
            return arubaDeliveryDbContext.Database.SqlQuery<string>("SELECT MessageNetUserId " +
                "FROM FiberServiceVoices " +
                "WHERE NumberPortabilityId=@p0", npId)
                .FirstAsync().GetAwaiter().GetResult();
        }

        private string GetNextId()
        {
            var builder = new StringBuilder();
            var now = DateTime.UtcNow;

            builder.Append($"{now.Year:X}");
            builder.Append($"{now.Month:X}");
            builder.Append($"{now.Day:00}");
            builder.Append($"{now.Hour:00}");
            builder.Append($"{now.Minute:00}");
            builder.Append($"{now.Second:00}");
            builder.Append($"{now.Millisecond:X}".PadLeft(3, '0'));

            Thread.Sleep(1); // To ensure uniqueness

            return builder.ToString();
        }

        private string GenerateNumber(string prefix)
        {
            var random = new Random();
            var builder = new StringBuilder();

            builder.Append(prefix);

            for (int i = prefix.Length; i < 9; i++)
            {
                builder.Append(random.Next(0, 10));
            }

            return builder.ToString();
        }

        #endregion
    }
}
