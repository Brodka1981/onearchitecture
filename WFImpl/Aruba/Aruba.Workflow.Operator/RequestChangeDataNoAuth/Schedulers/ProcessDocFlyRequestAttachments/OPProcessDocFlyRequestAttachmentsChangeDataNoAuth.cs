using Aruba.Business.ReadModel;
using Aruba.Interfaces.Helpers;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPProcessDocFlyRequestAttachmentsChangeDataNoAuth : OperationBase<DTO.ProcessDocFlyRequestAttachmentsChangeDataNoAuthParameter, ProcessDocFlyRequestAttachmentsChangeDataNoAuthResult, NullWorkflowOperationValidator<DTO.ProcessDocFlyRequestAttachmentsChangeDataNoAuthParameter>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPProcessDocFlyRequestAttachmentsChangeDataNoAuth(DTO.ProcessDocFlyRequestAttachmentsChangeDataNoAuthParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = new ProcessDocFlyRequestAttachmentsChangeDataNoAuthResult() { Details = new List<ProcessDocFlyRequestAttachmentsChangeDataNoAuthResultDetail>() };


                var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                var requestsToProcess = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_GetRequestAttachmentToProcessDocFly();
                Result.PositionsFound = requestsToProcess.Count;
              
                var docUtils = new RequestChangeDataNoAuthUtils(procedureInterne_ModelInterface);
                string keyCloakApiUrlBase = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ApiBaseUrl");
                string keyCloakClientId = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientId");
                string keyCloakClientSecret = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientSecret");
                var baseUrlApi = ConfigurationManager.AppSettings.Get("SharedObjectStorage.ApiBaseUrl");
                var tenantName = ConfigurationManager.AppSettings.Get("SharedObjectStorage.tenant-name");
                
                var keyCloackInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);
                var accessToken = keyCloackInterface.GetAccessToken();

                var sharedObjectStorageInterface = new SharedObjectStorageInterface(baseUrlApi, accessToken, tenantName);
                var docFlyHelperAruba = docUtils.GetDocFlyChangeDataNoAuthHelperInstance(ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin);
                var docFlyHelperPEC = docUtils.GetDocFlyChangeDataNoAuthHelperInstance(ReadModel.Enums.RequestChangeDataNoAuthType.PECConsumer);

                //Remove from list not uploaded files.
                requestsToProcess = requestsToProcess.Where(r => !r.Attachments.Any(a => a.PdaId.StartsWith("NO_"))).ToList();

                foreach (var request in requestsToProcess)
                {

                    string error = null;
                    bool isProcessed = false;

                    try
                    {
                        ConservationDocumentInfoWithLog documents = null;
                        var pdaId = request.Attachments.FirstOrDefault().PdaId;

                        if (request.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                        {
                            documents = docFlyHelperAruba.GetDocumentsByPda(pdaId);
                            Result.CheckFlusso = Result.CheckFlusso + $" PdaId: {pdaId} Error: {documents.LogError} ";
                        }
                        else
                        {
                            documents = docFlyHelperPEC.GetDocumentsByPda(pdaId);
                            Result.CheckFlusso = Result.CheckFlusso + $" PdaId: {pdaId} Error: {documents.LogError} ";
                        }

                        if (documents.listConservationDocumentInfo != null && documents.listConservationDocumentInfo.Any())
                        {
                            foreach (var attachment in request.Attachments)
                            {
                                var document = documents.listConservationDocumentInfo.FirstOrDefault(d => d.FileName.ToLowerInvariant() == attachment.Name.ToLowerInvariant());
                                if (document != null)
                                {
                                    if (!string.IsNullOrWhiteSpace(attachment.PathShare))
                                    {
                                        var resultDeleteInShare = procedureInterne_ModelInterface.RequestChangeDataNoAuth_DeleteAttachmentFileInShare(attachment.PathShare);

                                        if (resultDeleteInShare)
                                        {
                                            procedureInterne_ModelInterface.RequestChangeDataNoAuth_UpdateRequestAttachment(request.RequestId, attachment.Name, null, attachment.PdaId, document.DocNodeRef);
                                            isProcessed = true;
                                        }
                                        else
                                        {
                                            throw new Exception(string.Format("Delete file in share Failed filename: {0}", attachment.Name));
                                        }
                                    }
                                    else if (!string.IsNullOrWhiteSpace(attachment.IdObjectStorage))
                                    {
                                        var removed = sharedObjectStorageInterface.RequestChangeDataNoAuth_DeleteAttachmentFileInSharedObjectStorage(attachment.IdObjectStorage);
                                        if (removed)
                                        {
                                            procedureInterne_ModelInterface.RequestChangeDataNoAuth_UpdateRequestAttachment(request.RequestId, attachment.Name, null, attachment.PdaId, document.DocNodeRef, null);
                                            isProcessed = true;
                                        }
                                        else
                                        {
                                            throw new Exception(string.Format("Delete file in share Failed filename: {0}", attachment.Name));
                                        }
                                    }
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        error = ex.Message;
                    }
                    finally
                    {
                        if (isProcessed || !string.IsNullOrWhiteSpace(error))
                        {
                            Result.Details.Add(new ProcessDocFlyRequestAttachmentsChangeDataNoAuthResultDetail()
                            {
                                PracticeId = request.PracticeId,
                                Error = error,
                                Processed = isProcessed
                            });
                        }
                    }

                }

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_PROCESS_DOCFLY_ATTACHMENTS, e))
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }

}