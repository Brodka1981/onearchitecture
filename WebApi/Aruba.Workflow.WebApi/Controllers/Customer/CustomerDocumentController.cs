using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Customer
{
    public class CustomerDocumentController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<bool> UploadCustomerDocumentFile([FromUri] int customerDocumentId, CustomerDocumentFileType customerDocumentFileType)
        {
            var response = new ApiResponse<bool>() { Success = true };
            DELIVERY_ModelInterface modelInterface = new DELIVERY_ModelInterface(UserContext);
            try
            {
                DateTime processingDateTimeUtc = DateTime.UtcNow;
                var customerDocumentFile = GetCustomerDocumentFile(customerDocumentId, customerDocumentFileType).GetAwaiter().GetResult();
                CreateCustomerDocumentFileValidator validator = new CreateCustomerDocumentFileValidator(this);
                validator.Validate(customerDocumentFile);
                response.Body = modelInterface.UploadCustomerDocument(ConfigurationManager.AppSettings["CustomerDocumentPath"], customerDocumentFile, processingDateTimeUtc);

                return response;
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();

                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<bool>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_FILE_UPLOAD_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpPost]
        public ApiResponse<bool> ValidateCustomerDocumentFile([FromUri] CustomerDocumentFileType customerDocumentFileType, [FromUri] int customerDocumentId = -1)
        {
            var response = new ApiResponse<bool>() { Success = true };
            DELIVERY_ModelInterface modelInterface = new DELIVERY_ModelInterface(UserContext);
            try
            {
                DateTime processingDateTimeUtc = DateTime.UtcNow;
                var customerDocumentFile = GetCustomerDocumentFile(customerDocumentId, customerDocumentFileType).GetAwaiter().GetResult();
                CreateCustomerDocumentFileValidator validator = new CreateCustomerDocumentFileValidator(this);
                validator.Validate(customerDocumentFile);
                response.Body = true;

                return response;
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();

                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<bool>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_FILE_UPLOAD_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpPost]
        public ApiResponse<int> PostCustomerDocument([FromBody] CreateCustomerDocumentRequest request)
        {
            try
            {
                CreateCustomerDocumentRequestInternal requestInternal = new CreateCustomerDocumentRequestInternal(request)
                {
                    UploadIPAddress = new SecureString(Helper.GetApiRequest().ClientIP),
                    LoginId = UserContext.IDLoginTechnorail.Value,
                    Login = UserContext.UserName,
                    ValidationStatus = CustomerDocumentValidationStatus.Incomplete                    
                };

                return ExecuteWorkflow<DTO.CreateCustomerDocumentRequestInternal, int>(requestInternal, new CreateCustomerDocumentValidator(this));
            }
            catch (Exception e)
            {
                return new ApiResponse<int>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_POST_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpPut]
        public ApiResponse<int> PutCustomerDocument([FromBody] UpdateCustomerDocumentRequest request)
        {
            try
            {
                DELIVERY_ReadModelInterface readModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var customerDocument = readModelInterface.GetCustomerDocumentById(request.CustomerDocumentId);
                UpdateCustomerDocumentRequestInternal requestInternal = new UpdateCustomerDocumentRequestInternal(request)
                {

                    UploadIPAddress = new SecureString(Helper.GetApiRequest().ClientIP),
                    LoginId = UserContext.IDLoginTechnorail.Value,
                    Login = UserContext.UserName,
                    ValidationStatus = (CustomerDocumentValidationStatus)customerDocument.ValidationStatus
                };

                return ExecuteWorkflow<DTO.UpdateCustomerDocumentRequestInternal, int>(requestInternal, new UpdateCustomerDocumentValidator(this));
            }
            catch (Exception e)
            {
                return new ApiResponse<int>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_POST_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpPut]
        public ApiResponse<int> PutConfirmCustomerDocumentChanges([FromBody] ConfirmCustomerDocumentChangesRequest request)
        {
            try
            {
                return ExecuteWorkflow<DTO.ConfirmCustomerDocumentChangesRequest, int>(request);
            }
            catch (Exception e)
            {
                return new ApiResponse<int>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_CONFIRM_DOCUMENT_CHANGES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpPut]
        public ApiResponse<bool> UpdateCustomerDocumentStatus([FromBody] SetCustomerDocumentStatus request)
        {
            try
            {
                return ExecuteWorkflow<DTO.SetCustomerDocumentStatus, bool>(request);
            }
            catch (Exception e)
            {
                return new ApiResponse<bool>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_UPDATE_STATUS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpPut]
        public ApiResponse<bool> UpdateCustomerDocumentFileStatus([FromBody] SetCustomerDocumentFileStatus request)
        {
            try
            {
                return ExecuteWorkflow<DTO.SetCustomerDocumentFileStatus, bool>(request);
            }
            catch (Exception e)
            {
                return new ApiResponse<bool>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_UPDATE_FILE_STATUS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpPut]
        public ApiResponse<bool> UpdateCustomerDocumentMISEStatus([FromBody] SetCustomerDocumentMISEStatus request)
        {
            try
            {
                return ExecuteWorkflow<DTO.SetCustomerDocumentMISEStatus, bool>(request);
            }
            catch (Exception e)
            {
                return new ApiResponse<bool>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_UPDATE_MISE_STATUS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }


        [HttpGet]
        public ApiResponse<ReadModel.CustomerDocument> GetCustomerDocumentByServiceId(int serviceId, ReadModel.Enums.ServiceType serviceType)
        {
            var response = new ApiResponse<ReadModel.CustomerDocument>() { Success = true };
            DELIVERY_ReadModelInterface readModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            try
            {
                response.Body = readModelInterface.GetCustomerDocumentByServiceId(serviceId, serviceType);
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.CustomerDocument>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<ReadModel.CustomerDocument> GetCustomerDocumentById(int customerDocumentId, string operatorName)
        {
            var response = new ApiResponse<ReadModel.CustomerDocument>() { Success = true };
            DELIVERY_ReadModelInterface readModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            DELIVERY_ModelInterface modelInterface = new DELIVERY_ModelInterface(UserContext);
            try
            {
                response.Body = readModelInterface.GetCustomerDocumentById(customerDocumentId);

                modelInterface.CreateCustomerDocumentLogEvent(
                      customerDocumentId,
                      DTO.Enums.CustomerDocumentLogEventTypes.ViewedDocument,
                      HttpUtility.HtmlDecode(operatorName),
                      "Displayed documents details",
                      DateTime.UtcNow
                      );

                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.CustomerDocument>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<ReadModel.CustomerDocumentStatus> GetCustomerDocumentStatus(int? customerDocumentId, int? loginId, string operatorName)
        {
            var response = new ApiResponse<ReadModel.CustomerDocumentStatus>() { Success = true };
            DELIVERY_ReadModelInterface readModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            DELIVERY_ModelInterface modelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                if (customerDocumentId.HasValue)
                {
                    response.Body = readModelInterface.GetCustomerDocumentStatusById(customerDocumentId.Value);
                }
                else if (loginId.HasValue)
                {
                    response.Body = readModelInterface.GetCustomerDocumentStatusByLoginId(loginId.Value);
                }

                if (response.Success && response.Body != null)
                {
                    modelInterface.CreateCustomerDocumentLogEvent(
                        response.Body.CustomerDocumentId,
                        DTO.Enums.CustomerDocumentLogEventTypes.ViewedDocument,
                        HttpUtility.HtmlDecode(operatorName),
                        "Displayed document status details",
                        DateTime.UtcNow
                        );
                }

                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.CustomerDocumentStatus>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_STATUS_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<ReadModel.CustomerDocumentResult> GetCustomerDocuments(string login = null, ReadModel.Enums.CustomerDocumentValidationStatus? status = null, ReadModel.Enums.CustomerDocumentConservationStatus? conservationStatus = null, ReadModel.Enums.CustomerDocumentMISEStatus? MISEStatus = null, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            DELIVERY_ReadModelInterface readModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            TECHNO_CUST_ReadModelInterface technoReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            List<ReadModel.Enums.CustomerDocumentValidationStatus> statuses = new List<ReadModel.Enums.CustomerDocumentValidationStatus>();
            List<ReadModel.Enums.CustomerDocumentConservationStatus> conservationStatuses = new List<ReadModel.Enums.CustomerDocumentConservationStatus>();
            List<ReadModel.Enums.CustomerDocumentMISEStatus> MISEStatuses = new List<ReadModel.Enums.CustomerDocumentMISEStatus>();
            int? loginId = null;

            var response = new ApiResponse<ReadModel.CustomerDocumentResult>()
            {
                Success = true,
                Body = new ReadModel.CustomerDocumentResult()
            };

            try
            {
                if (!string.IsNullOrEmpty(login))
                {
                    loginId = technoReadModelInterface.GetIDLoginByLogin(login);
                    if (loginId == null)
                        return response;
                }


                if (status != null)
                    statuses.Add(status.Value);
                else
                {
                    statuses.Add(ReadModel.Enums.CustomerDocumentValidationStatus.Invalid);
                    statuses.Add(ReadModel.Enums.CustomerDocumentValidationStatus.Valid);
                    statuses.Add(ReadModel.Enums.CustomerDocumentValidationStatus.Waiting);
                }

                if (conservationStatus != null)
                {
                    conservationStatuses.Add(conservationStatus.Value);
                }

                if (MISEStatus != null)
                {
                    MISEStatuses.Add(MISEStatus.Value);
                }

                response.Body = readModelInterface.GetCustomerDocuments(loginId, statuses, conservationStatuses, MISEStatuses, sortBy, sortMode, currentPage, pageSize);
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.CustomerDocumentResult>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<ReadModel.CustomerDocumentFileInternal> GetCustomerDocumentAttachment(int customerDocumentId, int fileId, string operatorName)
        {
            var response = new ApiResponse<ReadModel.CustomerDocumentFileInternal>() { Success = true };
            DELIVERY_ReadModelInterface readModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            DELIVERY_ModelInterface modelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                response.Body = readModelInterface.GetCustomerDocumentInternalFiles(customerDocumentId, ConfigurationManager.AppSettings["CustomerDocumentPath"], ReadModel.Enums.CustomerDocumentFileStatus.Inserted, ReadModel.Enums.CustomerDocumentFileStatus.Invalid, ReadModel.Enums.CustomerDocumentFileStatus.Valid)
                    .Where(f => f.FileId == fileId)
                    .FirstOrDefault();

                modelInterface.CreateCustomerDocumentLogEvent(customerDocumentId,
                    DTO.Enums.CustomerDocumentLogEventTypes.ViewedAttachment,
                    HttpUtility.HtmlDecode(operatorName),
                    $"Displayed attachments {response.Body.SourceFileName}",
                    DateTime.UtcNow
                );
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.CustomerDocumentFileInternal>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_GET_ATTACHMENT_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<ReadModel.ConservationDocumentPDD> GetConservationDocumentPDD(int customerDocumentId, string operatorName)
        {
            var response = new ApiResponse<ReadModel.ConservationDocumentPDD>() { Success = true };
            DELIVERY_ReadModelInterface readModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            DOCFLY_ReadModelInterface docflyReadModelInterface = new DOCFLY_ReadModelInterface(UserContext);
            DELIVERY_ModelInterface modelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                var customerDocument = readModelInterface.GetCustomerDocumentById(customerDocumentId);
                var pdaState = docflyReadModelInterface.GetStateByPda(customerDocument.PdaId);
                response.Body = docflyReadModelInterface.DownloadPDD(pdaState.PdaNoderef);

                modelInterface.CreateCustomerDocumentLogEvent(customerDocumentId,
                   DTO.Enums.CustomerDocumentLogEventTypes.ViewedAttachment,
                   HttpUtility.HtmlDecode(operatorName),
                   $"Download PDD attachment {response.Body.FileName}",
                   DateTime.UtcNow
               );

                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.ConservationDocumentPDD>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        private async Task<CreateCustomerDocumentFileRequest> GetCustomerDocumentFile(int customerDocumentId, CustomerDocumentFileType customerDocumentFileType)
        {
            CreateCustomerDocumentFileRequest file = null;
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
                    file = new CreateCustomerDocumentFileRequest
                    {
                        CustomerDocumentId = customerDocumentId,
                        SecureContent = new SecureBinary(await content.ReadAsByteArrayAsync()),
                        SourceFileName = content.Headers.ContentDisposition.FileName.Replace("\\", "").Replace("\"", ""),
                        Login = UserContext.UserName,
                        LoginId = UserContext.IDLoginTechnorail ?? 0,
                        CustomerDocumentFileType = customerDocumentFileType
                    };
                    return file;
                }
            }

            return file;
        }

        [HttpGet]
        public ApiResponse<ReadModel.CustomerDocumentsControlReportResult> GetCustomerDocumentsControlReport(DateTime initDate, DateTime endDate)
        {
            DELIVERY_ReadModelInterface readModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            var response = new ApiResponse<ReadModel.CustomerDocumentsControlReportResult>()
            {
                Success = true,
                Body = new ReadModel.CustomerDocumentsControlReportResult()
            };

            try
            {
                response.Body = readModelInterface.GetCustomerDocumentsControlReport(initDate, endDate);
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.CustomerDocumentsControlReportResult>(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

    }
}
