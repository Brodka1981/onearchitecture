using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Connectivity.Controllers.IdentityDocument.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Configuration;
using System.Globalization;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.IdentityDocument
{
    public class FiberIdentityDocumentController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberIdentityDocumentSecureDto> GetSelfVerificationDocument(string sessionId)
        {
            var response = new ApiResponse<ReadModel.FiberIdentityDocumentSecureDto>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                
                ReadModel.FiberServiceIdentityDocumentSelfVerification documentSelfVerification = deliveryReadModelInterface.GetFiberServiceIdentityDocumentSelfVerification(
                    sessionId: sessionId,
                    loginId: UserContext.IDLoginTechnorail.Value,
                    encryptionKey: ConfigurationManager.AppSettings.Get("Fiber.IdentityDocument.StorageEncryptionKey"));

                if (documentSelfVerification != null)
                {
                    response.Body = new ReadModel.FiberIdentityDocumentSecureDto
                    {
                        DocumentType = documentSelfVerification.DocumentType,
                        DocumentNumber = new SecureString(documentSelfVerification.DocumentNumber),
                        IssueDate = new SecureString(documentSelfVerification.IssueDate),
                        ExpirationDate = new SecureString(documentSelfVerification.ExpirationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                        FirstName = new SecureString(documentSelfVerification.FirstName),
                        LastName = new SecureString(documentSelfVerification.LastName)
                    };
                }

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_GETSELFVERIFICATIONDOCUMENT_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberIdentityDocumentSelfVerificationRequestResult> RequestSelfVerification([FromBody] DTO.FiberIdentityDocumentSelfVerificationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberIdentityDocumentSelfVerificationRequest, ReadModel.FiberIdentityDocumentSelfVerificationRequestResult>(request, new RequestSelfVerificationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberIdentityDocumentSelfVerificationCompletionResult> CompleteSelfVerification([FromBody] DTO.FiberIdentityDocumentSelfVerificationCompletionRequest request)
        {
            return ExecuteWorkflow<DTO.FiberIdentityDocumentSelfVerificationCompletionRequest, ReadModel.FiberIdentityDocumentSelfVerificationCompletionResult>(request, new CompleteSelfVerificationValidator(this));
        }

        public ApiResponse<ReadModel.FiberIdentityDocumentSecureDto> GetServiceDocument(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberIdentityDocumentSecureDto>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberIdentityDocumentSecureDto serviceDocument = null;

                ReadModel.FiberServiceOwnership serviceOwnership = deliveryReadModelInterface.GetFiberServiceOwnership(serviceId);
                if (serviceOwnership != null && (IsOperator || IsCustomer && UserContext.UserName == serviceOwnership.Login))
                {
                    ReadModel.FiberServiceIdentityDocument identityDocument = deliveryReadModelInterface.GetFiberServiceIdentityDocument(
                        serviceId: serviceId,
                        encryptionKey: ConfigurationManager.AppSettings.Get("Fiber.IdentityDocument.StorageEncryptionKey"));

                    if (identityDocument != null)
                    {
                        serviceDocument = new ReadModel.FiberIdentityDocumentSecureDto
                        {
                            DocumentType = identityDocument.DocumentType,
                            DocumentNumber = new SecureString(identityDocument.DocumentNumber),
                            IssueDate = new SecureString(identityDocument.IssueDate),
                            ExpirationDate = new SecureString(identityDocument.ExpirationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                            FirstName = new SecureString(identityDocument.FirstName),
                            LastName = new SecureString(identityDocument.LastName),

                            SelfVerifyOnUtc = identityDocument.SelfVerifyOnUtc,
                            SelfVerifyPhoneNumber = new SecureString(identityDocument.SelfVerifyPhoneNumber)
                        };
                    }
                }

                response.Body = serviceDocument;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_GETSERVICEDOCUMENT_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}
