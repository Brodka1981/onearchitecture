using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Controllers;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Operator.Controllers
{
    public class ChangeDataNoAuthController : ApiControllerBase
    {
        public ApiResponse<ReadModel.RequestChangeDataNoAuthDetail> CreateOrUpdateRequestDraft(RequestChangeDataNoAuthDraft request)
        {
            return ExecuteWorkflowEx<RequestChangeDataNoAuthDraft, ReadModel.RequestChangeDataNoAuthDetail>(request, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCreateOrUpdateRequestChangeDataNoAuthDraft", false);
        }

        [HttpPost]
        public ApiResponse<bool> DeleteRequestAttachment(RequestChangeDataNoAuthAttachmentDeleteRequest request)
        {
            var modelprocedureInterne = new ProcedureInterne_ModelInterface(UserContext);

            string keyCloakApiUrlBase = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ApiBaseUrl");
            string keyCloakClientId = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientId");
            string keyCloakClientSecret = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientSecret");
            request.BaseUrlApi = ConfigurationManager.AppSettings.Get("SharedObjectStorage.ApiBaseUrl");
            request.TenantName = ConfigurationManager.AppSettings.Get("SharedObjectStorage.tenant-name");

            var keyCloackInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);
            request.Token = keyCloackInterface.GetAccessToken();

            return ExecuteWorkflowEx<RequestChangeDataNoAuthAttachmentDeleteRequest, bool>(request, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFDeleteRequestChangeDataNoAuthAttachment", false);
        }

        public ApiResponse<bool> SubmitRequest(RequestChangeDataNoAuthSubmitRequest request)
        {
            return ExecuteWorkflowEx<RequestChangeDataNoAuthSubmitRequest, bool>(request, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSubmitRequestChangeDataNoAuth", false);
        }

        private byte[] GetAttachmentSharedeObjectStorage(string requestId)
        {
            var modelprocedureInterne = new ProcedureInterne_ModelInterface(UserContext);

            string keyCloakApiUrlBase = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ApiBaseUrl");
            string keyCloakClientId = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientId");
            string keyCloakClientSecret = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientSecret");
            string sosApiUrlBase = ConfigurationManager.AppSettings.Get("SharedObjectStorage.ApiBaseUrl");
            string tenantName = ConfigurationManager.AppSettings.Get("SharedObjectStorage.tenant-name");


            try
            {
                var keyCloackInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);
                var accessToken = keyCloackInterface.GetAccessToken();

                var model = new SharedObjectStorageInterface(sosApiUrlBase, accessToken, tenantName);
                return model.GetStorageObjectAsync(requestId);
            }
            catch (WorkflowOperationException ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// Metodo per aggiungere un allegato a una richiesta, salvandolo nello Shared Object Storage.
        /// </summary>
        /// <param name="requestId">ID della richiesta.</param>
        /// <param name="fileName">Nome originale del file.</param>
        /// <returns>ApiResponse con i dettagli dell'allegato.</returns>
        /// <exception cref="WorkflowOperationException">Errore nel workflow.</exception>
        public ApiResponse<ReadModel.RequestChangeDataNoAuthAttachment> AddRequestAttachment(Guid requestId, string fileName)
        {

            var response = new ApiResponse<ReadModel.RequestChangeDataNoAuthAttachment>();

            try
            {
                var modelprocedureInterne = new ProcedureInterne_ModelInterface(UserContext);
                string keyCloakApiUrlBase = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ApiBaseUrl");
                string keyCloakClientId = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientId");
                string keyCloakClientSecret = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientSecret");
                string sosApiUrlBase = ConfigurationManager.AppSettings.Get("SharedObjectStorage.ApiBaseUrl");
                string tenantName = ConfigurationManager.AppSettings.Get("SharedObjectStorage.tenant-name");

                var keyCloackInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);
                var accessToken = keyCloackInterface.GetAccessToken();

                string appName = null;
                try
                {
                    var apiRequest = Helper.GetApiRequest();
                    appName = apiRequest.AppName;
                }
                catch { }

                var model = new SharedObjectStorageInterface(sosApiUrlBase, accessToken, tenantName, keyCloakClientId, appName);
                var fileNameToInsert = NormalizeAttachmentFileName(fileName);
                var attachment = GetRequestAttachmentFileUploaded().GetAwaiter().GetResult();

                if (attachment == null)
                {
                    response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_ATTACHMENT_FILE_UPLOADED);
                    return response;
                }

                var validator = new ChangeDataNoAuthValidator();
                validator.ValidateAttachment(fileNameToInsert, attachment.SecureContent.GetClearValue());

                StorageObjectResponse storageResponse = null;
                try
                {
                    storageResponse = model.PostStorageObject(requestId, fileNameToInsert, attachment);
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_POST_STORAGE_OBJECT, ex);
                }

                Business.DTO.RequestChangeDataNoAuthAttachment legacyAttachment = null;
                if (storageResponse != null && !string.IsNullOrEmpty(storageResponse.objectId))
                {
                    legacyAttachment = new Business.DTO.RequestChangeDataNoAuthAttachment
                    {
                        Name = fileNameToInsert,
                        RequestId = requestId,
                        Size = attachment.Size,
                        IdObjectStorage = storageResponse?.objectId,
                    };
                    modelprocedureInterne.RequestChangeDataNoAuth_AddRequestAttachment(legacyAttachment);
                    response.Success = true;
                }
                else {
                    response.Success = false;
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_POST_STORAGE_OBJECT_RESPONSE.AddPar(storageResponse));
                }
            }
            catch (WorkflowOperationException ex)
            {
                response = new ApiResponse<ReadModel.RequestChangeDataNoAuthAttachment>(ex.MessageCode ?? MessageCodesRequestChangeDataNoAuth.ERR_ADD_REQUEST_ATTACHMENT)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
            catch (Exception ex)
            {
                response = new ApiResponse<ReadModel.RequestChangeDataNoAuthAttachment>(MessageCodesRequestChangeDataNoAuth.ERR_ADD_REQUEST_ATTACHMENT)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        private string NormalizeAttachmentFileName(string fileName)
        {
            string result = string.Empty;
            var onlyName = Path.GetFileNameWithoutExtension(fileName);
            var onlyExt = Path.GetExtension(fileName);

            Regex rgx = new Regex("[^a-zA-Z0-9-_]");
            var resultOnlyName = rgx.Replace(onlyName, "");

            if ((resultOnlyName.Length + onlyExt.Length) > 48)
            {
                result = resultOnlyName.Substring(0, (48 - onlyExt.Length) - 1) + onlyExt;
            }
            else
            {
                result = resultOnlyName + onlyExt;
            }

            return result;
        }

        private async Task<ReadModel.RequestChangeDataNoAuthAttachmentInternal> GetRequestAttachmentFileUploaded()
        {
            ReadModel.RequestChangeDataNoAuthAttachmentInternal file = null;
            var provider = new MultipartMemoryStreamProvider();

            Task.Factory
                .StartNew(() => Request.Content.ReadAsMultipartAsync(provider).Result,
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default)
            .Wait();

            foreach (var content in provider.Contents)
            {

                if (content.Headers.ContentDisposition.Name.Contains("File"))
                {
                    var contentFile = await content.ReadAsByteArrayAsync();
                    file = new ReadModel.RequestChangeDataNoAuthAttachmentInternal
                    {
                        SecureContent = new SecureBinary(contentFile),
                        SourceFileName = content.Headers.ContentDisposition.FileName.Replace("\\", "").Replace("\"", ""),
                        Size = contentFile.Length
                    };
                    return file;
                }
            }

            return file;
        }

        public ApiResponse<ReadModel.RequestChangeDataNoAuthAttachmentFile> GetRequestAttachment(Guid requestId, string name)
        {

            var response = new ApiResponse<ReadModel.RequestChangeDataNoAuthAttachmentFile>();

            var readModel = new ProcedureInterne_ReadModelInterface(UserContext);

            var attachment = readModel.RequestChangeDataNoAuth_GetRequestAttachment(
                requestId: requestId,
                name: name);

            if (attachment != null && !string.IsNullOrWhiteSpace(attachment.PathShare))
            {
                try
                {
                    var cryptedContent = File.ReadAllBytes(attachment.PathShare);
                    var clearContent = new SecureBinary(cryptedContent, true);
                    response.Body = new ReadModel.RequestChangeDataNoAuthAttachmentFile()
                    {
                        IdAttachment = attachment.IdAttachment,
                        Name = attachment.Name,
                        Content = clearContent.GetClearValue()
                    };
                }
                catch (Exception ex)
                {
                    response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_ATTACHMENT_PATHSHARE);
                    response.ExceptionMessage = ex.Message + "\n\t STACK_TRACE:" + ex.StackTrace.ToString();
                }
            }
            else if (attachment != null && attachment.IdObjectStorage != string.Empty && attachment.IdObjectStorage != null)
            {
                try
                {
                    response.Body = new ReadModel.RequestChangeDataNoAuthAttachmentFile()
                    {
                        IdAttachment = attachment.IdAttachment,
                        Name = attachment.Name,
                        Content = GetAttachmentSharedeObjectStorage(attachment.IdObjectStorage)
                    };
                }
                catch (Exception ex)
                {
                    response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_ATTACHMENT_OBJECTSTORAGE);
                    response.ExceptionMessage = ex.Message + "\n\t STACK_TRACE:" + ex.StackTrace.ToString();
                }
            }
            else if (attachment != null && !string.IsNullOrWhiteSpace(attachment.DocNodeRef))
            {
                try
                {
                    var docFlyHelper = GetDocFlyChangeDataNoAuthHelperInstance(requestId);
                    var contentFile = docFlyHelper.DownloadDocument(attachment.DocNodeRef);
                    response.Body = new ReadModel.RequestChangeDataNoAuthAttachmentFile()
                    {
                        IdAttachment = attachment.IdAttachment,
                        Name = attachment.Name,
                        Content = contentFile
                    };
                }
                catch (Exception ex)
                {
                    response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_ATTACHMENT_DOCFLY);
                    response.ExceptionMessage = ex.Message + "\n\t STACK_TRACE:" + ex.StackTrace.ToString();
                }
            }
            else
            {
                response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_ATTACHMENT_NOREFERENCES);
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_ATTACHMENT_NOREFERENCES);
            }

            response.Success = true;

            return response;
        }


        public ApiResponse<PaginatedResult<ReadModel.RequestChangeDataNoAuth>> GetRequests(
            Aruba.Business.ReadModel.Enums.RequestChangeDataNoAuthState? state = null,
            bool? escalationFlag = null,
            Aruba.Business.ReadModel.Enums.RequestChangeDataNoAuthUserType? userType = null,
            DateTime? dateInsFrom = null,
            DateTime? dateInsTo = null,
            DateTime? dateModFrom = null,
            DateTime? dateModTo = null,
            string login = null,
            string fiscalCode = null,
            string vatNumber = null,
            string firstName = null,
            string lastName = null,
            string businessName = null,
            string email = null,
            string mobilePhoneNumber = null,
            string notes = null,
            string operatorMod = null,
            string operatorModCompany = null,
            string includeOnlyStates = null,
            string excludeOnlyStates = null,
            string requestTypes = null,
            string practiceId = null,
            string pec = null,
            string sortBy = null,
            string sortType = null,
            int? pageSize = null,
            string userName = null,
            int? pageNum = null)
        {

            var response = new ApiResponse<PaginatedResult<ReadModel.RequestChangeDataNoAuth>>();

            try
            {
                var readModel = new ProcedureInterne_ReadModelInterface(UserContext);

                response.Body = readModel.RequestChangeDataNoAuth_GetRequests(
                    state: state,
                    escalationFlag: escalationFlag,
                    userType: userType,
                    dateInsFrom: dateInsFrom,
                    dateInsTo: dateInsTo,
                    dateModFrom: dateModFrom,
                    dateModTo: dateModTo,
                    login: login,
                    fiscalCode: fiscalCode,
                    vatNumber: vatNumber,
                    firstName: firstName,
                    lastName: lastName,
                    businessName: businessName,
                    email: email,
                    mobilePhoneNumber: mobilePhoneNumber,
                    notes: notes,
                    operatorMod: operatorMod,
                    operatorModCompany: operatorModCompany,
                    includeOnlyStates: includeOnlyStates,
                    excludeOnlyStates: excludeOnlyStates,
                    requestTypes: requestTypes,
                    practiceId: practiceId,
                    pec: pec,
                    sortBy: sortBy,
                    sortType: sortType,
                    pageSize: pageSize,
                    userName: userName,
                    pageNum: pageNum
                    );

                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUESTS);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }


        public ApiResponse<ReadModel.RequestChangeDataNoAuthDetail> GetRequestDetails(Guid requestId)
        {

            var response = new ApiResponse<ReadModel.RequestChangeDataNoAuthDetail>();

            try
            {
                var readModel = new ProcedureInterne_ReadModelInterface(UserContext);

                response.Body = readModel.RequestChangeDataNoAuth_GetRequestDetail(requestId);

                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_DETAILS);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<bool> TakeOverRequest(RequestChangeDataNoAuthTakeOver request)
        {
            return ExecuteWorkflowEx<RequestChangeDataNoAuthTakeOver, bool>(request, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFTakeOverRequestChangeDataNoAuth", false);
        }

        public ApiResponse<bool> InsertNote(Aruba.Business.DTO.RequestChangeDataNoAuthNote request)
        {
            return ExecuteWorkflowEx<Aruba.Business.DTO.RequestChangeDataNoAuthNote, bool>(request, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFInsertNoteRequestChangeDataNoAuth", false);
        }

        public ApiResponse<bool> SetEscalationFlag(RequestChangeDataNoAuthEscalationFlag request)
        {
            return ExecuteWorkflowEx<RequestChangeDataNoAuthEscalationFlag, bool>(request, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSetEscalationFlagRequestChangeDataNoAuth", false);
        }

        public ApiResponse<bool> AcceptRequestAuto(RequestChangeDataNoAuthAcceptRequestAuto request)
        {
            return ExecuteWorkflowEx<RequestChangeDataNoAuthAcceptRequestAuto, bool>(request, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFAcceptRequestAutoRequestChangeDataNoAuth", false);
        }

        public ApiResponse<bool> AcceptRequestManual(RequestChangeDataNoAuthAcceptRequestManual request)
        {
            return ExecuteWorkflowEx<RequestChangeDataNoAuthAcceptRequestManual, bool>(request, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFAcceptRequestManualRequestChangeDataNoAuth", false);
        }

        public ApiResponse<bool> RejectRequest(RequestChangeDataNoAuthRejected request)
        {
            return ExecuteWorkflowEx<RequestChangeDataNoAuthRejected, bool>(request, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFRejectRequestChangeDataNoAuth", false);
        }

        private ChangeDataNoAuthDocFlyConfiguration GetDocFlyChangeDataNoAuthConfiguration(Guid requestId)
        {
            var readModel = new ProcedureInterne_ReadModelInterface(UserContext);
            var detail = readModel.RequestChangeDataNoAuth_GetRequestDetail(requestId);
            string serviceType = string.Empty;
            switch (detail.RequestType)
            {
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin:
                    serviceType = "Aruba";
                    break;
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.PECConsumer:
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.PECPartner:
                    serviceType = "PEC";
                    break;
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer:
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Partner:
                    serviceType = "Supervisore360";
                    break;
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.PecActalis:
                    serviceType = "PECActalis";
                    break;
                default:
                    break;
            }

            return new ChangeDataNoAuthDocFlyConfiguration()
            {
                ApiUrl = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".ApiUrl"],
                RequestTimeoutSec = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".RequestTimeoutSec"].ToIntNull(),
                ServiceUsername = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".ServiceUsername"],
                ServicePassword = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".ServicePassword"],
                Owner = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".Owner"],
                DocClass = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".DocClass"],
                Prod = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".Prod"]
            };

        }

        public Interfaces.Helpers.DocFlyGenericProcessingHelper GetDocFlyChangeDataNoAuthHelperInstance(Guid requestId)
        {
            var docFlyConfiguration = GetDocFlyChangeDataNoAuthConfiguration(requestId);
            return new Interfaces.Helpers.DocFlyGenericProcessingHelper(docFlyConfiguration.ApiUrl, docFlyConfiguration.RequestTimeoutSec, docFlyConfiguration.ServiceUsername, docFlyConfiguration.ServicePassword, docFlyConfiguration.Owner, docFlyConfiguration.Prod);
        }
    }
}