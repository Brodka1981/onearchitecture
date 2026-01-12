using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Config;
using Aruba.Workflow.WebApi.Controllers.Invoice;
using Aruba.Interfaces.Helpers.Invoices;
using System.Collections.Generic;

namespace Aruba.Workflow.WebApi.Controllers.Geography
{
    public class InvoiceController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CustomerInvoiceIdentity> GetCustomerInvoiceIdentity(ReadModel.enums.InvoiceServiceType serviceType, int? serviceId = null)
        {
            var response = new ApiResponse<ReadModel.CustomerInvoiceIdentity>() { Success = false };
            var result = new ReadModel.CustomerInvoiceIdentity();
            var apiRequest = Helper.GetApiRequest();
            try
            {
                var readModel = new INVOICE_ReadModelInterface(UserContext);
                var login = UserContext.UserName;
                var companyId = UserContext.CompanyID;
                result = readModel.GetCustomerInvoiceIdentity(login, companyId, serviceType, serviceId);
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.CustomerInvoiceIdentity>(MessageCodesInvoice.ERR_GETINVOICEINGDATA)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = result;
            response.Success = true;
            return response;
        }

        [HttpPost]
        public ApiResponse<bool> SetInvoiceData([FromBody]DTO.SetInvoiceDataDto par)
        {
            var validator = new SetInvoiceDataValidator(this);
            validator.Validate(par);

            var apiRequest = Helper.GetApiRequest(par);

            var req = new DTO.SetInvoicingDataRequest()
            {
                IDCompany = UserContext.CompanyID,
                AppName = apiRequest.AppName,
                ClientIP = apiRequest.ClientIP,
                Operator = UserContext.UserName,
                CustomerType = par.CustomerType,
                InvoicePec = par.InvoicePec,
                Login = UserContext.UserName,
                Orders = par.Orders,
                SdiCode = par.SdiCode,
                Services = par.Services,
                IsAutoRenew = par.IsAutoRenew,
            };

            ExecuteWorkflowEx<DTO.SetInvoicingDataRequest, ReadModel.SetInvoicingDataResponse>(req, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFInvoice.WFSetInvoiceData", true);

            return new ApiResponse<bool>()
            {
                Success = true,
                Body = true
            };
        }

        [HttpPost]
        public ApiResponse<bool> SetInvoiceDataAdmin([FromBody]DTO.SetInvoiceDataAdminDto par)
        {
            var apiRequest = Helper.GetApiRequest(par);

            var req = new DTO.SetInvoicingDataRequest()
            {
                IDCompany = UserContext.CompanyID,
                AppName = apiRequest.AppName,
                ClientIP = apiRequest.ClientIP,
                Operator = UserContext.UserName,
                CustomerType = par.CustomerType,
                InvoicePec = par.InvoicePec,
                Login = par.Login,
                Orders = par.Orders,
                SdiCode = par.SdiCode,
                Services = par.Services,
                IsAutoRenew = par.IsAutoRenew,
            };

            ExecuteWorkflowEx<DTO.SetInvoicingDataRequest, ReadModel.SetInvoicingDataResponse>(req, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFInvoice.WFSetInvoiceData", true);

            return new ApiResponse<bool>()
            {
                Success = true,
                Body = true
            };
        }

        
        [HttpGet]
        public ApiResponse<int[]> GetRejectedInvoiceDataIDs()
        {
            try
            {
                var invoiceReadModel = new INVOICE_ReadModelInterface(UserContext);
                int[] result = invoiceReadModel.GetRejectedInvoiceIDs();

                return new ApiResponse<int[]>()
                {
                    Success = true,
                    Body = result
                };
            }
            catch (WorkflowOperationException e)
            {
                return new ApiResponse<int[]>(MessageCodesInvoice.ERR_GETREJECTEDINVOICEIDS_WEBSERVICE_ERROR)
                {
                    ExceptionMessage = e.Message
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<int[]>(MessageCodesInvoice.ERR_GETREJECTEDINVOICEIDS)
                {
                    Success = false,
                    Body = null,
                    ExceptionMessage = MessageCodesInvoice.ERR_GETREJECTEDINVOICEIDS.AddPar(ex.Message).ToStringEx()
                };
            }
        }

        [HttpGet]
        public ApiResponse<ReadModel.INVOICE.GetRejectedInvoiceData> GetRejectedInvoiceData(int idInvoiceData)
        {
            try
            {
                var invoiceReadModel = new INVOICE_ReadModelInterface(UserContext);
                var rejectedInvoiceIDs = invoiceReadModel.GetRejectedInvoiceIDs();

                if (!rejectedInvoiceIDs.Contains(idInvoiceData))
                {
                    return new ApiResponse<ReadModel.INVOICE.GetRejectedInvoiceData>(MessageCodesInvoice.ERR_GETREJECTEDINVOICEDATA_WRONG_INVOICE_USER)
                    {
                        Success = false,
                        Body = null,
                        ExceptionMessage = MessageCodesInvoice.ERR_GETREJECTEDINVOICEDATA_WRONG_INVOICE_USER.AddPar(UserContext.UserName).ToStringEx()
                    };
                }

                var rejectedInvoiceData = invoiceReadModel.GetRejectedInvoiceData(idInvoiceData);
                var ordersDetail = invoiceReadModel.GetInvoiceOrderData(rejectedInvoiceData.Orders);
                invoiceReadModel.FillAddressCodesForUser(rejectedInvoiceData.InvoiceData);
                return new ApiResponse<ReadModel.INVOICE.GetRejectedInvoiceData>()
                {
                    Success = true,
                    Body = invoiceReadModel.MapRejectedInvoiceData(rejectedInvoiceData, ordersDetail)
                };
            }
            catch (WorkflowOperationException e)
            {
                return new ApiResponse<ReadModel.INVOICE.GetRejectedInvoiceData>(MessageCodesInvoice.ERR_GETREJECTEDINVOICEDATA_WEBSERVICE_ERROR)
                {
                    ExceptionMessage = e.Message
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.INVOICE.GetRejectedInvoiceData>(MessageCodesInvoice.ERR_GETREJECTEDINVOICEDATA)
                {
                    Success = false,
                    Body = null,
                    ExceptionMessage = MessageCodesInvoice.ERR_GETREJECTEDINVOICEDATA.AddPar(ex.Message).ToStringEx()
                };
            }
        }        

        [HttpPost]
        public ApiResponse<bool> SetCustomerAreaInvoiceData([FromBody]DTO.SetCustomerAreaInvoiceData invoiceData)
        {
            var responseValidation = this.ValidateParameter(invoiceData);
            if (!responseValidation.Success)
            {
                return new ApiResponse<bool>(responseValidation);
            }

            try
            {
                var validator = new SetCustomerAreaInvoiceDataValidator(this);
                validator.Validate(invoiceData);
            }
            catch (ValidationException ex)
            {
                return new ApiResponse<bool>(MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED)
                {
                    Body = false,
                    ExceptionMessage = ex.Message,
                    ValidationResultSummary = ex.ValidationSummary
                };
            }

            var apiRequest = Helper.GetApiRequest(invoiceData);

            var req = new DTO.SetCustomerAreaInvoiceDataRequest(invoiceData)
            {
                IDCompany = UserContext.CompanyID,
                Login = UserContext.UserName,
                Operator = UserContext.UserName,
                AppName = apiRequest.AppName,
                ClientIP = apiRequest.ClientIP
            };

            return ExecuteWorkflowEx<DTO.SetCustomerAreaInvoiceDataRequest, bool>(req, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFInvoice.WFSetCustomerAreaInvoiceData", false);

        }

        [HttpGet]
        public ApiResponse<ReadModel.InvoiceData> GetConsolidateInvoicingDataOrder(int idOrder)
        {
            try
            {
                var invoiceReadModel = new INVOICE_ReadModelInterface(UserContext);
                var invoiceData = invoiceReadModel.GetConsolidateInvoicingData(idOrder, UserContext.CompanyID);

                if (invoiceData != null && invoiceData.Login != UserContext.UserName)
                    throw new WorkflowOperationException(MessageCodesInvoice.ERR_GETCONSOLIDATEINVOCING_WRONG_INVOICE_USER);

                return new ApiResponse<ReadModel.InvoiceData>()
                {
                    Success = true,
                    Body = invoiceData
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.InvoiceData>(MessageCodesInvoice.ERR_GETCONSOLIDATEINVOCING)
                {
                    Success = false,
                    Body = null,
                    ExceptionMessage = MessageCodesInvoice.ERR_GETCONSOLIDATEINVOCING.AddPar(ex.Message).ToStringEx()
                };
            }
        }

        [HttpGet]
        public ApiResponse<byte[]> GetInvoiceDocument(int externalReferenceId, int idOrder)
        {            
            try
            {
                var invoiceReadModel = new INVOICE_ReadModelInterface(UserContext);
                var invoiceData = invoiceReadModel.GetConsolidateInvoicingData(idOrder, UserContext.CompanyID);

                if (invoiceData == null || 
                    (invoiceData != null && (invoiceData.Login != UserContext.UserName || invoiceData.ExternalReferenceID != externalReferenceId)))
                    throw new WorkflowOperationException(MessageCodesInvoice.ERR_GETCONSOLIDATEINVOCING_WRONG_INVOICE_USER);

                return new ApiResponse<byte[]>()
                {
                    Success = true,
                    Body = invoiceReadModel.GetInvoiceDocument(externalReferenceId)
                };                
            }            
            catch (Exception ex)
            {
                return new ApiResponse<byte[]>(MessageCodesInvoice.ERR_GETINVOICEDOCUMENT_NOTEXISTS)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.InvoiceResult>> GetInvoices(string orderIds)
        {
            var response = new ApiResponse<List<ReadModel.InvoiceResult>>();
            try
            {
                GetInvoicesRequest request = new GetInvoicesRequest(UserContext.UserName, orderIds);
                var apiClient = new ApiClient();
                var invoicesList = apiClient.GetInvoices(request);
                invoicesList.EnsureSuccess();

                response.Body = invoicesList.ResultData.Body.Data;
                response.Success = true;                
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesInvoice.ERR_INVOICEGATEWAY_GETINVOICES);
                response.ExceptionMessage = ex.ToString();                
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<SecureBinary> DownloadInvoice(int documentId, int userId)
        {
            var response = new ApiResponse<SecureBinary>();
            try
            {
                DownloadInvoiceRequest request = new DownloadInvoiceRequest(documentId, userId, Helper.GetApiRequest().ClientIP);
                var apiClient = new ApiClient();
                var invoiceContent = apiClient.DownloadInvoice(request);
                invoiceContent.EnsureSuccess();

                response.Body = new SecureBinary(invoiceContent.ResultData.Body);
                response.Success = true;                
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesInvoice.ERR_INVOICEGATEWAY_DOWNLOADINVOICE);
                response.ExceptionMessage = ex.ToString();
            }
            
            return response;
        }
    }
}