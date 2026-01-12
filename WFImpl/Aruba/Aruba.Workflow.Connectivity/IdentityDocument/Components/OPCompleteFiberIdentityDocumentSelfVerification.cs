using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;
using OtpManagerApi = Aruba.Interfaces.Connectivity.OtpManager;
using ReadModel = Aruba.Business.ReadModel;
using VerificationResult = Aruba.Business.ReadModel.FiberIdentityDocumentSelfVerificationCompletionResult.Result;

namespace Aruba.Workflow.Connectivity
{
    public class OPCompleteFiberIdentityDocumentSelfVerification : OperationBase<DTO.FiberIdentityDocumentSelfVerificationCompletionRequest, ReadModel.FiberIdentityDocumentSelfVerificationCompletionResult, NullWorkflowOperationValidator<DTO.FiberIdentityDocumentSelfVerificationCompletionRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPCompleteFiberIdentityDocumentSelfVerification(DTO.FiberIdentityDocumentSelfVerificationCompletionRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                string verificationCode = GetVerificationCode();
                ReadModel.FiberServiceIdentityDocumentSelfVerification verification = GetVerification();

                VerificationResult result = VerifyOtpCode(verification, verificationCode);

                if (result == VerificationResult.Completed)
                {
                    MarkVerificationAsCompleted(verification);
                }

                Result = new ReadModel.FiberIdentityDocumentSelfVerificationCompletionResult
                {
                    VerificationResult = result
                };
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

        private string GetVerificationCode()
        {
            string verificationCode = GetDecryptedParameter(Parameter.VerificationCode, nameof(Parameter.VerificationCode));

            if (string.IsNullOrWhiteSpace(verificationCode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_VERIFICATIONCODENOTSPECIFIED);
            }

            if (verificationCode.Length > 16)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(Parameter.VerificationCode)));
            }

            return verificationCode.Trim();
        }

        private ReadModel.FiberServiceIdentityDocumentSelfVerification GetVerification()
        {
            ReadModel.FiberServiceIdentityDocumentSelfVerification verification = deliveryReadModelInterface.GetFiberServiceIdentityDocumentSelfVerification(
                sessionId: Parameter.SessionId,
                loginId: UserContext.IDLoginTechnorail.Value
            );

            if (verification == null) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_VERIFICATIONNOTPENDING);
            if (verification.VerificationId != Parameter.VerificationId) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_VERIFICATIONIDNOTVALID);
            if (string.IsNullOrWhiteSpace(verification.OtpAuthRequestId)) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_OTPAUTHREQUESTNOTAVAILABLE);
            if (verification.IsVerified) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_VERIFICATIONCOMPLETED);

            return verification;
        }

        private VerificationResult VerifyOtpCode(ReadModel.FiberServiceIdentityDocumentSelfVerification verification, string verificationCode)
        {
            if (IsFakeOtpCodeVerfication(verificationCode)) return VerificationResult.Completed;

            string otpCode = Regex.Replace(verificationCode, @"[^0-9]", "X");

            var otpRequest = new OtpManagerApi.CheckOtpRequest
            {
                AuthRequestId = verification.OtpAuthRequestId,
                OperationType = ConfigurationManager.AppSettings.Get("Fiber.IdentityDocument.SelfVerification.OtpOperationType"),
                VerificationCode = otpCode,
                UserId = verification.Login,
                Consumed = true
            };

            var otpClient = new OtpManagerApi.ApiClient(GetOtpManagerAccessToken());
            var otpResult = otpClient.CheckOtp(otpRequest);

            if (!otpResult.IsSuccess)
            {
                if (otpResult.ResultError?.Is(OtpManagerApi.ApiError.AuthorizationStatusInvalid) == true) return VerificationResult.Expired;

                throw otpResult.AsException();
            }

            if (!otpResult.ResultData.Success && otpResult.ResultData.RemainingAttempts > 0) return VerificationResult.Invalid;
            if (!otpResult.ResultData.Success) return VerificationResult.Failed;

            return VerificationResult.Completed;
        }

        private void MarkVerificationAsCompleted(ReadModel.FiberServiceIdentityDocumentSelfVerification verification)
        {
            bool isCurrentVerification = deliveryModelInterface.SetFiberServiceIdentityDocumentSelfVerificationCompleted(
                sessionId: verification.SessionId,
                loginId: verification.LoginId,
                verificationId: verification.VerificationId,
                verifiedOnUtc: DateTime.UtcNow
            );

            if (!isCurrentVerification) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_VERIFICATIONOVERWRITTEN);
        }

        private bool IsFakeOtpCodeVerfication(string verificationCode)
        {
            try
            {
                List<ReadModel.Enums.FiberServiceCustomerFlag> customerFlags = deliveryReadModelInterface.GetFiberServiceCustomerFlags(customerId: UserContext.IDAnagraficaTechnorail.Value);

                if (customerFlags.Contains(ReadModel.Enums.FiberServiceCustomerFlag.IdentityDocumentSelfVerificationFakeOtpCodeEnabled))
                {
                    string fakeOtpCode = ConfigurationManager.AppSettings.Get("Fiber.IdentityDocument.SelfVerification.FakeOtpCode");

                    return !string.IsNullOrWhiteSpace(fakeOtpCode) && string.Equals(verificationCode, fakeOtpCode);
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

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

        public override void Reverse()
        {
        }
    }
}
