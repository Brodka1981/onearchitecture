using Aruba.Business.DTO.CONNECTIVITY.MessageNet;
using Aruba.Interfaces.Connectivity.Acs;
using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using AcsInterface = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common
{
    public class IntegrationHelper
    {
        private readonly int workOrderId;
        private readonly IWorkflowBase parentWorkflow;
        private readonly FiberVoiceProvisioningHelper provisioningHelper;

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        internal IMessageNetServiceProvider MessageNetServiceProvider { get; set; }
        internal IApiClient AcsClient { get; set; }

        public IntegrationHelper(
            DELIVERY_ModelInterface deliveryModelInterface,
            DELIVERY_ReadModelInterface deliveryReadModelInterface,
            int workOrderId,
            IWorkflowBase parentWorkflow)
        {
            this.deliveryModelInterface = deliveryModelInterface;
            this.deliveryReadModelInterface = deliveryReadModelInterface;
            this.workOrderId = workOrderId;
            this.parentWorkflow = parentWorkflow;
            this.provisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);

            this.AcsClient = new AcsInterface.ApiClient();
            this.MessageNetServiceProvider = MessageNetServiceProviderFactory.GetProvider();
        }

        public bool MNActivateVoice(string userId, int flatId, out string uri)
        {
            uri = null;

            try
            {
                var activateUriRequest = new MNActivateUriRequest
                {
                    UserId = userId,
                };

                var activateUriResponse = MessageNetServiceProvider.ActivateUri(activateUriRequest);
                if (!activateUriResponse.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                        activateUriResponse, false,
                        DTO.Enums.FiberServiceEventType.VoiceMNConfigurationError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    activateUriResponse, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNActivateUri);

                uri = activateUriResponse.ResponseContent.Uri;

                var addFlatRequest = new MNAddFlatRequest
                {
                    Uri = uri,
                    FlatId = flatId,

#pragma warning disable CS0618 // Type or member is obsolete. For Mock interoperability
                    MockedUserId = userId
#pragma warning restore CS0618 // Type or member is obsolete. For Mock interoperability
                };

                var addFlatResult = MessageNetServiceProvider.AddFlat(addFlatRequest);
                if (!addFlatResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                       addFlatResult, false,
                       DTO.Enums.FiberServiceEventType.VoiceMNConfigurationError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    addFlatResult, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNConfigured);

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceMNConfigurationError, ex);

                return false;
            }
        }

        public bool MNStartNumberPortabilityProcess(int serviceId, ReadModel.CustomerInfoContactData anagrafica, string istatCode, string uri, out string npId)
        {
            npId = null;

            try
            {
                var service = deliveryReadModelInterface.GetFiberService(serviceId);
                var voiceService = deliveryReadModelInterface.GetFiberServiceVoice(serviceId);

                var isDel82 = service.ActivationType == ReadModel.Enums.FiberServiceActivationType.Migration
                    && voiceService.RequestedFrom == ReadModel.Enums.TypologyRequestedFrom.Carrello;

                var createRequestRequest = new MNCreateRequestRequest
                {
                    UserId = voiceService.MessageNetUserId,
                    PortedNumber = voiceService.PhoneNumber,
                    Type = string.Empty,
                    Service = "VOIP",
                    AdditionalNumber = 0,
                    MigrationCode = voiceService.MigrationCode,
                    SurnameCompanyName = anagrafica.LastName,
                    CFoPI = anagrafica.FiscalCode,
                    Address = service.ActivationAddress,
                    HouseNumber = service.ActivationAddressNumber,
                    Size = 1,
                    CodIstat = istatCode,
                    Del82 = isDel82 ? 1 : 0,
                    Uri = uri
                };

                var createRequestResponse = MessageNetServiceProvider.CreatePortabilityRequest(createRequestRequest);
                if (!createRequestResponse.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                       createRequestResponse, false,
                       DTO.Enums.FiberServiceEventType.VoiceNPProcessFailed);

                    return false;
                }

                npId = createRequestResponse.ResponseContent.Id;

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    createRequestResponse, true,
                    DTO.Enums.FiberServiceEventType.VoiceNPProcessStarted);

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceNPProcessFailed, ex);

                return false;
            }
        }

        public bool MNSendPrenotification(string npId, string whsCode, DateTime dac)
        {
            try
            {
                var sendPrenotificationRequest = new MNSendPrenotificationRequest
                {
                    NpId = npId,
                    CodiceOrdineWhs = whsCode,
                    Dac = dac
                };

                var sendPrenotificationResponse = MessageNetServiceProvider.SendPrenotification(sendPrenotificationRequest);
                if (!sendPrenotificationResponse.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                        sendPrenotificationResponse, false,
                        DTO.Enums.FiberServiceEventType.VoiceMNPrenotificationError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    sendPrenotificationResponse, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNPrenotificationSent);

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceMNPrenotificationError, ex);

                return false;
            }
        }

        public bool MNSendExecution(string npId)
        {
            try
            {
                var sendExecutionRequest = new MNSendExecutionRequest
                {
                    NpId = npId,
                };

                var sendExecutionResponse = MessageNetServiceProvider.SendExecution(sendExecutionRequest);
                if (!sendExecutionResponse.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                        sendExecutionResponse, false,
                        DTO.Enums.FiberServiceEventType.VoiceMNExecutionError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    sendExecutionResponse, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNExecutionSent);

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceMNExecutionError, ex);

                return false;
            }
        }

        public bool MNUploadDocumentIdentity(string userId, int customerDocumentId, out string messageNetDocumentId)
        {
            var networkShareLocation = ConfigurationManager.AppSettings["CustomerDocumentPath"];

            var document = deliveryReadModelInterface.GetCustomerDocumentById(customerDocumentId);
            var files = deliveryReadModelInterface.GetCustomerDocumentInternalFiles(customerDocumentId, networkShareLocation,
                ReadModel.Enums.CustomerDocumentFileStatus.Valid)
                .Where(x => x.FileType == ReadModel.Enums.CustomerDocumentFileType.Identity);

            var documentType = document.DocumentType == ReadModel.Enums.CustomerDocumentType.DrivingLicense
                ? "GUIDA"
                : "ID";

            return MNUploadDocumentIdentity(userId, document.DocumentType,
                DateTime.Parse(document.IssueDate.GetClearTextValue()), document.ExpiringDate.GetValueOrDefault(),
                document.Number.GetClearTextValue(),
                files.Select(x => new FormAttachment(x.SourceFileName, x.Content.GetClearValue())).ToList(),
                out messageNetDocumentId);
        }

        public bool MNUploadDocumentIdentity(string userId, ReadModel.Enums.CustomerDocumentType type, DateTime issueDate, DateTime expiringDate, string documentNumber, List<FormAttachment> attachments, out string messageNetDocumentId)
        {
            var documentType = type == ReadModel.Enums.CustomerDocumentType.DrivingLicense
                ? "GUIDA"
                : "ID";

            messageNetDocumentId = null;

            try
            {
                var uploadDocumentRequest = new MNUploadDocumentRequest
                {
                    UserId = userId,
                    Type = documentType,
                    DocumentIssueDate = issueDate,
                    DocumentExpiringDate = expiringDate,
                    DocumentNumber = documentNumber,
                    Metadata = "{}",
                    DocumentAttachments = attachments
                };

                var uploadDocumentResponse = MessageNetServiceProvider.UploadDocument(uploadDocumentRequest);
                if (!uploadDocumentResponse.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                        uploadDocumentResponse, false,
                        DTO.Enums.FiberServiceEventType.VoiceMNDocumentUploadError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    uploadDocumentResponse, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNDocumentUploaded);

                messageNetDocumentId = uploadDocumentResponse.ResponseContent.DocumentId;

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceMNDocumentUploadError, ex);

                return false;
            }
        }

        public bool MNUploadDocumentPortability(string userId, string npId, int customerDocumentId, int customerDocumentFileId, string operatorName, out string messageNetDocumentId)
        {
            var networkShareLocation = ConfigurationManager.AppSettings["CustomerDocumentPath"];

            var document = deliveryReadModelInterface.GetCustomerDocumentById(customerDocumentId);
            var files = deliveryReadModelInterface.GetCustomerDocumentInternalFiles(customerDocumentId, networkShareLocation, null);
            var file = files.First(x => x.FileId == customerDocumentFileId);

            messageNetDocumentId = null;

            try
            {
                var uploadDocumentNpRequest = new MNUploadDocumentNpRequest
                {
                    UserId = userId,
                    NpId = npId,
                    Type = "MODULO",
                    DocumentIssueDate = DateTime.Now,
                    DocumentExpiringDate = DateTime.Now,
                    Metadata = "{}",
                    DocumentAttachments = new List<FormAttachment> { new FormAttachment(file.SourceFileName, file.Content.GetClearValue()) }
                };

                var uploadDocumentNpResponse = MessageNetServiceProvider.UploadDocumentNp(uploadDocumentNpRequest);
                if (!uploadDocumentNpResponse.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                        uploadDocumentNpResponse, false,
                        DTO.Enums.FiberServiceEventType.VoiceMNNPDocumentUploadError);

                    return false;
                }

                deliveryModelInterface.UpdateCustomerDocumentFileStatus(customerDocumentFileId, customerDocumentId,
                    DTO.Enums.CustomerDocumentFileStatus.Inserted,
                    operatorName, DateTime.UtcNow);

                File.Delete(Path.Combine(networkShareLocation, file.RepositoryFileName));

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    uploadDocumentNpResponse, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNNPDocumentUploaded);

                messageNetDocumentId = uploadDocumentNpResponse.ResponseContent.DocumentId;

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceMNNPDocumentUploadError, ex);

                return false;
            }
        }

        public bool MNCreateUser(ReadModel.CustomerInfoContactData anagrafica, out string userId)
        {
            userId = null;

            try
            {
                var subjectLegalTypeId = ((DTO.Enums.SubjectLegalType?)anagrafica.SubjectLegalTypeID) ?? DTO.Enums.SubjectLegalType.Individual;
                var isBusiness = DTO.Enums.Ex.IsAzienda(subjectLegalTypeId);

                if (!string.IsNullOrEmpty(anagrafica.LastName) && !string.IsNullOrEmpty(anagrafica.FirstName))
                    anagrafica.BusinessName = "";

                var createUserRequest = new MNCreateUserRequest
                {
                    FirstName = anagrafica.FirstName,
                    LastName = anagrafica.LastName,
                    Email = anagrafica.Email,
                    Private = isBusiness ? 0 : 1,
                    CF = anagrafica.FiscalCode,
                    VatNumber = anagrafica.VatNumber1,
                    Address = anagrafica.StreetAddress,
                    City = anagrafica.City,
                    Province = anagrafica.Province,
                    Company = anagrafica.BusinessName,
                    ZipCode = anagrafica.ZipCode,
                    Gender = anagrafica.Gender?.ToString(),
                    Nationality = anagrafica.CountryCode,
                };

                var createUserResult = MessageNetServiceProvider.CreateUser(createUserRequest);
                if (!createUserResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                        createUserResult, false,
                        DTO.Enums.FiberServiceEventType.VoiceMNUserCreationFailed);

                    return false;
                }

                userId = createUserResult.ResponseContent.UserId;

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    createUserResult, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNUserCreated);

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceMNUserCreationFailed, ex);

                return false;
            }
        }

        public bool MNDeleteUser(string messageNetUserId)
        {
            try
            {
                var deleteUserResult = MessageNetServiceProvider.DeleteUser(messageNetUserId);

                if (!deleteUserResult.IsSuccess && IsMNUserNotFound(deleteUserResult))
                {
                    deleteUserResult.IsSuccess = true; // we want this operation to be visible as a success in the event log
                }

                if (!deleteUserResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                        deleteUserResult, false,
                        DTO.Enums.FiberServiceEventType.VoiceMNUserDeletionFailed);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    deleteUserResult, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNUserDeleted);

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceMNUserDeletionFailed, ex);

                return false;
            }
        }

        public bool IsMNUserNotFound(Interfaces.Connectivity.MessageNet.ApiResult apiResult)
        {
            string apiErrorDescription = ConfigurationManager.AppSettings.Get("Fiber.Voice.MessageNetApiUserNotFoundError");

            return !string.IsNullOrWhiteSpace(apiErrorDescription) && string.Equals(apiResult?.ErrorDescription, apiErrorDescription, StringComparison.InvariantCultureIgnoreCase);
        }

        public bool AcsDeleteConfiguration(string provisioningCode)
        {
            try
            {
                var checkServiceResult = AcsClient.CheckServiceStatus(provisioningCode);
                if (!checkServiceResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         checkServiceResult, false,
                         DTO.Enums.FiberServiceEventType.VoiceAcsDeconfigurationError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    checkServiceResult, true,
                    DTO.Enums.FiberServiceEventType.VoiceAcsCheckServiceStatus);

                if (!checkServiceResult.ResultData.IsDevicePresent)
                {
                    provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                        checkServiceResult.ResponseContent, true,
                        DTO.Enums.FiberServiceEventType.VoiceAcsDeconfigurationError,
                        details: "No device found in Acs configuration.");

                    return true;
                }

                string deviceId = checkServiceResult.ResultData.DeviceId;

                var removeGroupResult = AcsClient.RemoveFromVoiceGroup(deviceId);
                if (!removeGroupResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         removeGroupResult, false,
                         DTO.Enums.FiberServiceEventType.VoiceAcsDeconfigurationError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                     removeGroupResult, true,
                     DTO.Enums.FiberServiceEventType.VoiceAcsRemoveFromVoiceGroup);


                var voipConfigurationResult = AcsClient.RemoveVoipConfiguration(provisioningCode);
                if (!voipConfigurationResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         voipConfigurationResult, false,
                         DTO.Enums.FiberServiceEventType.VoiceAcsDeconfigurationError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                     voipConfigurationResult, true,
                     DTO.Enums.FiberServiceEventType.VoiceAcsDeleteConfiguration);


                var reprovisionResult = AcsClient.DeviceReprovision(deviceId);
                if (!reprovisionResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         reprovisionResult, false,
                         DTO.Enums.FiberServiceEventType.VoiceAcsDeconfigurationError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    reprovisionResult, true,
                    DTO.Enums.FiberServiceEventType.VoiceAcsDeconfigured);

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceAcsDeconfigurationError, ex);

                return false;
            }
        }

        public bool AcsCreateConfiguration(string provisioningCode, string virtualNumber, string uri, string messageNetUserId)
        {
            try
            {
                var userInfoMessageNet = MessageNetServiceProvider.GetUserInfo(messageNetUserId);
                var uriMessageNet = userInfoMessageNet.ResponseContent.Uris.First(uriMn => uriMn.Uri == uri);

                var voipConfigurationResult = AcsClient.AddVoipConfiguration(provisioningCode, virtualNumber, uri, uriMessageNet.Password);
                if (!voipConfigurationResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         voipConfigurationResult, false,
                         DTO.Enums.FiberServiceEventType.VoiceAcsConfigurationError);
                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    voipConfigurationResult, true,
                    DTO.Enums.FiberServiceEventType.VoiceAcsAddVoipConfiguration);


                var checkServiceResult = AcsClient.CheckServiceStatus(provisioningCode);
                if (!checkServiceResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         checkServiceResult, false,
                         DTO.Enums.FiberServiceEventType.VoiceAcsConfigurationError);
                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    checkServiceResult, true,
                    DTO.Enums.FiberServiceEventType.VoiceAcsCheckServiceStatus);

                if (!checkServiceResult.ResultData.IsDevicePresent)
                {
                    provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                        checkServiceResult.ResponseContent, true,
                        DTO.Enums.FiberServiceEventType.VoiceAcsConfigurationError,
                        details: "No device found in Acs configuration.");
                    return true;
                }

                string deviceId = checkServiceResult.ResultData.DeviceId;

                var reprovisionResult = AcsClient.DeviceReprovision(deviceId);
                if (!reprovisionResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         reprovisionResult, false,
                         DTO.Enums.FiberServiceEventType.VoiceAcsConfigurationError);
                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    reprovisionResult, true,
                    DTO.Enums.FiberServiceEventType.VoiceAcsDeviceReprovision);


                var addGroupResult = AcsClient.AddToVoiceGroup(deviceId);
                if (!addGroupResult.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         addGroupResult, false,
                         DTO.Enums.FiberServiceEventType.VoiceAcsConfigurationError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    addGroupResult, true,
                    DTO.Enums.FiberServiceEventType.VoiceAcsConfigured);

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceAcsConfigurationError, ex);

                return false;
            }
        }

        public bool MNStartActivateNumberProcess(string userId, string uri, string prefix, string cap, string istatCode, string address, out string number)
        {
            number = null;

            try
            {
                var bookVoipNumberRequest = new MNBookVoipNumberRequest
                {
                    UserId = userId,
                    Prefix = prefix
                };

                var bookVoipNumberResponse = MessageNetServiceProvider.BookVoipNumber(bookVoipNumberRequest);
                if (!bookVoipNumberResponse.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         bookVoipNumberResponse, false,
                         DTO.Enums.FiberServiceEventType.VoiceMNActivateNumberError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    bookVoipNumberResponse, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNBookVoipNumber);

                number = bookVoipNumberResponse.ResponseContent.Numero;

                var bindAddressToNumbersRequest = new MNBindAddressToNumberRequest
                {
                    Number = number,
                    Address = address,
                    Cap = cap,
                    Town = istatCode
                };

                var bindAddressToNumberResponse = MessageNetServiceProvider.BindAddressToNumber(bindAddressToNumbersRequest);
                if (!bindAddressToNumberResponse.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         bindAddressToNumberResponse, false,
                         DTO.Enums.FiberServiceEventType.VoiceMNActivateNumberError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    bindAddressToNumberResponse, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNBindAddressToNumber);

                var activateVoipNumberRequest = new MNActivateVoipNumberRequest
                {
                    Number = number,
                    Prefix = prefix,
                    UserId = userId,
                    Uri = uri,
                };

                var activateVoipNumberResponse = MessageNetServiceProvider.ActivateVoipNumber(activateVoipNumberRequest);
                if (!activateVoipNumberResponse.IsSuccess)
                {
                    provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                         activateVoipNumberResponse, false,
                         DTO.Enums.FiberServiceEventType.VoiceMNActivateNumberError);

                    return false;
                }

                provisioningHelper.AddOperationResult(parentWorkflow, workOrderId,
                    activateVoipNumberResponse, true,
                    DTO.Enums.FiberServiceEventType.VoiceMNActivateNumberCompleted);

                return true;
            }
            catch (Exception ex)
            {
                provisioningHelper.AddOperation(parentWorkflow, workOrderId,
                    ex.Message, false,
                    DTO.Enums.FiberServiceEventType.VoiceMNActivateNumberError, ex);

                return false;
            }

        }

    }
}
