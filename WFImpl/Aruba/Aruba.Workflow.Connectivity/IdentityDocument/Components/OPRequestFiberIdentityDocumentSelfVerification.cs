using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Globalization;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;
using OtpManagerApi = Aruba.Interfaces.Connectivity.OtpManager;
using ReadModel = Aruba.Business.ReadModel;
using VerificationResult = Aruba.Business.ReadModel.FiberIdentityDocumentSelfVerificationRequestResult.Result;

namespace Aruba.Workflow.Connectivity
{
    public class OPRequestFiberIdentityDocumentSelfVerification : OperationBase<DTO.FiberIdentityDocumentSelfVerificationRequest, ReadModel.FiberIdentityDocumentSelfVerificationRequestResult, NullWorkflowOperationValidator<DTO.FiberIdentityDocumentSelfVerificationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPRequestFiberIdentityDocumentSelfVerification(DTO.FiberIdentityDocumentSelfVerificationRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        private readonly string storageEncryptionKey = ConfigurationManager.AppSettings.Get("Fiber.IdentityDocument.StorageEncryptionKey");

        public override void Run()
        {
            if (string.IsNullOrWhiteSpace(storageEncryptionKey)) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_STORAGEENCRYPTIONKEYNOTSET);

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                Result = Verify();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_OPERATIONFAILURE, ex);
            }
        }

        private ReadModel.FiberIdentityDocumentSelfVerificationRequestResult Verify()
        {
            DTO.FiberServiceIdentityDocumentSelfVerification requestedVerification = GetRequestedVerification();
            ReadModel.FiberServiceIdentityDocumentSelfVerification savedVerification = GetSavedVerification(requestedVerification);

            int verificationAttempt = savedVerification?.VerificationAttempt ?? 1;
            bool isSameDocumentData = IsSameDocumentData(savedVerification, requestedVerification);

            if (isSameDocumentData && savedVerification.IsVerified)
            {
                return new ReadModel.FiberIdentityDocumentSelfVerificationRequestResult
                {
                    VerificationId = savedVerification.VerificationId,
                    VerificationResult = VerificationResult.Completed
                };
            }

            if (string.IsNullOrWhiteSpace(requestedVerification.PhoneNumber) || !Regex.IsMatch(requestedVerification.PhoneNumber, @"^\+[0-9]{7,21}$"))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PHONENUMBERNOTVALID);
            }

            if (!isSameDocumentData || requestedVerification.PhoneNumber != savedVerification.PhoneNumber || string.IsNullOrWhiteSpace(savedVerification.OtpAuthRequestId))
            {
                verificationAttempt = SaveVerification(requestedVerification);
            }
            else
            {
                requestedVerification.VerificationId = savedVerification.VerificationId;
            }

            VerificationResult result = RequestOtpConfirmation(requestedVerification);

            return new ReadModel.FiberIdentityDocumentSelfVerificationRequestResult
            {
                VerificationId = requestedVerification.VerificationId,
                VerificationResult = result
            };
        }

        private DTO.FiberServiceIdentityDocumentSelfVerification GetRequestedVerification()
        {
            DateTime? expirationDate = GetDateParameter(GetDecryptedParameter(Parameter.ExpirationDate, nameof(Parameter.ExpirationDate)));
            if (!expirationDate.HasValue || expirationDate.Value.Date < DateTime.Today.AddDays(10) || expirationDate.Value.Date > DateTime.Today.AddYears(11))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(Parameter.ExpirationDate)));
            }

            var requestedVerification = new DTO.FiberServiceIdentityDocumentSelfVerification
            {
                SessionId = Parameter.SessionId,
                LoginId = UserContext.IDLoginTechnorail.Value,
                Login = UserContext.UserName,

                VerificationId = Guid.NewGuid().ToString(),
                VerificationRequestedOnUtc = DateTime.UtcNow,

                DocumentType = Parameter.DocumentType,
                DocumentNumber = GetDecryptedParameter(Parameter.DocumentNumber, nameof(Parameter.DocumentNumber))?.Trim(),
                IssueDate = GetDecryptedParameter(Parameter.IssueDate, nameof(Parameter.IssueDate))?.Trim(),
                ExpirationDate = expirationDate.Value,
                FirstName = GetDecryptedParameter(Parameter.FirstName, nameof(Parameter.FirstName))?.Trim(),
                LastName = GetDecryptedParameter(Parameter.LastName, nameof(Parameter.LastName))?.Trim(),
                PhoneNumber = Parameter.PhoneNumber != null ? GetDecryptedParameter(Parameter.PhoneNumber, nameof(Parameter.PhoneNumber)) : null // strict validation, no trimming needed
            };

            if (string.IsNullOrWhiteSpace(requestedVerification.DocumentNumber) || !Regex.IsMatch(requestedVerification.DocumentNumber, @"^[a-zA-Z][a-zA-Z0-9]{7,9}$"))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(requestedVerification.DocumentNumber)));
            }

            DateTime? issueDate = GetDateParameter(requestedVerification.IssueDate);
            if (!issueDate.HasValue || issueDate.Value.Date > DateTime.Today || issueDate.Value.Date < DateTime.Today.AddYears(-10))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(requestedVerification.IssueDate)));
            }

            if (string.IsNullOrWhiteSpace(requestedVerification.FirstName) || requestedVerification.FirstName.Length > 100 || requestedVerification.FirstName.IndexOfAny("1234567890!#$%^*()+=-[];,{}|\":<>?&£§°_@/\\.€".ToCharArray()) > -1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(requestedVerification.FirstName)));
            }

            if (string.IsNullOrWhiteSpace(requestedVerification.LastName) || requestedVerification.LastName.Length > 100 || requestedVerification.LastName.IndexOfAny("1234567890!#$%^*()+=-[];,{}|\":<>?&£§°_@/\\.€".ToCharArray()) > -1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(requestedVerification.LastName)));
            }

            return requestedVerification;
        }

        private ReadModel.FiberServiceIdentityDocumentSelfVerification GetSavedVerification(DTO.FiberServiceIdentityDocumentSelfVerification requestedVerification)
        {
            return deliveryReadModelInterface.GetFiberServiceIdentityDocumentSelfVerification(
                sessionId: requestedVerification.SessionId,
                loginId: requestedVerification.LoginId,
                encryptionKey: storageEncryptionKey
            );
        }

        private int SaveVerification(DTO.FiberServiceIdentityDocumentSelfVerification verification)
        {
            int verificationAttempt = deliveryModelInterface.SaveFiberServiceIdentityDocumentSelfVerification(new DTO.FiberServiceIdentityDocumentSelfVerification
            {
                SessionId = verification.SessionId,
                LoginId = verification.LoginId,
                Login = verification.Login,
                DocumentType = verification.DocumentType,
                DocumentNumber = verification.DocumentNumber.Encrypt(storageEncryptionKey),
                IssueDate = verification.IssueDate.Encrypt(storageEncryptionKey),
                ExpirationDate = verification.ExpirationDate,
                FirstName = verification.FirstName.Encrypt(storageEncryptionKey),
                LastName = verification.LastName.Encrypt(storageEncryptionKey),
                PhoneNumber = verification.PhoneNumber.Encrypt(storageEncryptionKey),
                VerificationId = verification.VerificationId,
                VerificationRequestedOnUtc = verification.VerificationRequestedOnUtc
            });

            return verificationAttempt;
        }

        private VerificationResult RequestOtpConfirmation(DTO.FiberServiceIdentityDocumentSelfVerification verification)
        {
            if (IsVerificationDisabled()) return VerificationResult.Completed;

            var otpRequest = new OtpManagerApi.SendOtpRequest
            {
                AppId = ConfigurationManager.AppSettings.Get("Fiber.IdentityDocument.SelfVerification.OtpAppId"),
                OperationType = ConfigurationManager.AppSettings.Get("Fiber.IdentityDocument.SelfVerification.OtpOperationType"),
                Channel = ConfigurationManager.AppSettings.Get("Fiber.IdentityDocument.SelfVerification.OtpChannel"),
                ChannelInfo = verification.PhoneNumber,
                UserId = verification.Login,
                LanguageIsoCode = "IT"
            };

            var otpClient = new OtpManagerApi.ApiClient(GetOtpManagerAccessToken());
            var otpResult = otpClient.SendOtp(otpRequest);

            if (!otpResult.IsSuccess)
            {
                if (otpResult.ResultError?.Is(OtpManagerApi.ApiError.AuthorizationMinimumCreationInterval) == true) return VerificationResult.BlockedByFrequency;
                if (otpResult.ResultError?.Is(OtpManagerApi.ApiError.AuthorizationMaximumConcurrentOperation) == true) return VerificationResult.BlockedByAmount;

                throw otpResult.AsException();
            }

            SaveOtpRequestResult(verification, otpResult.ResultData);
            return VerificationResult.Requested;
        }

        private void SaveOtpRequestResult(DTO.FiberServiceIdentityDocumentSelfVerification verification, OtpManagerApi.SendOtpResult otpResult)
        {
            bool isCurrentVerification = deliveryModelInterface.SetFiberServiceIdentityDocumentSelfVerificationOtpAuthRequest(
                sessionId: verification.SessionId,
                loginId: verification.LoginId,
                verificationId: verification.VerificationId,
                otpAuthRequestId: otpResult?.AuthRequestId
            );

            if (!isCurrentVerification) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_VERIFICATIONOVERWRITTEN);
        }

        private bool IsVerificationDisabled()
        {
            try
            {
                var customerFlags = deliveryReadModelInterface.GetFiberServiceCustomerFlags(customerId: UserContext.IDAnagraficaTechnorail.Value);
                return customerFlags.Contains(ReadModel.Enums.FiberServiceCustomerFlag.IdentityDocumentSelfVerificationDisabled);
            }
            catch
            {
                return false;
            }
        }

        private static bool IsSameDocumentData(ReadModel.FiberServiceIdentityDocumentSelfVerification savedVerification, DTO.FiberServiceIdentityDocumentSelfVerification requestedVerification) =>
            savedVerification != null && requestedVerification != null
            && (int)savedVerification.DocumentType == (int)requestedVerification.DocumentType
            && savedVerification.DocumentNumber == requestedVerification.DocumentNumber
            && savedVerification.IssueDate == requestedVerification.IssueDate
            && savedVerification.ExpirationDate == requestedVerification.ExpirationDate
            && savedVerification.FirstName == requestedVerification.FirstName
            && savedVerification.LastName == requestedVerification.LastName;

        private static string GetOtpManagerAccessToken()
        {
            var keycloakInterface = new KeyCloakInterface(
                apiUrlBase: ConfigurationManager.AppSettings.Get("Fiber.Keycloak.Url"),
                clientId: ConfigurationManager.AppSettings.Get("Fiber.Keycloak.ClientId"),
                clientSecret: ConfigurationManager.AppSettings.Get("Fiber.Keycloak.ClientSecret"),
                scope: ConfigurationManager.AppSettings.Get("Fiber.OtpManagerApi.AuthScope")
            );

            string accessToken;
            try
            {
                accessToken = keycloakInterface.GetAccessToken();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_OTPACCESSTOKENNOTACQUIRED, ex);
            }

            return accessToken;
        }

        private static string GetDecryptedParameter(SecureString parameter, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(parameter?.SecureData) || parameter?.IsCrypted != true)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_SECUREPARAMPAYLOADINCOMPLETE.AddPar(parameterName));
            }

            string decryptedValue;
            try
            {
                decryptedValue = parameter.GetClearTextValue();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_SECUREPARAMDECRYPTIMPOSSIBLE.AddPar(parameterName), ex);
            }

            if (decryptedValue == parameter.SecureData)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_SECUREPARAMDECRYPTNOTPERFORMED.AddPar(parameterName));
            }

            return decryptedValue;
        }

        private static DateTime? GetDateParameter(string parameter)
        {
            DateTime parsedDate;
            if (DateTime.TryParseExact(parameter, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite, out parsedDate)) return parsedDate;

            return null;
        }

        public override void Reverse()
        {
        }
    }
}
