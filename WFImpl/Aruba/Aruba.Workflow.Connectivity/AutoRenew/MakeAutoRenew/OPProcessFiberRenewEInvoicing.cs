using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberRenewEInvoicing : OperationBase<DTO.ProcessFiberRenewEInvoicingRequest, ReadModel.ProcessFiberRenewEInvoicingResult, NullWorkflowOperationValidator<DTO.ProcessFiberRenewEInvoicingRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberRenewEInvoicing(DTO.ProcessFiberRenewEInvoicingRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private INVOICE_ReadModelInterface invoiceReadModelInterface;
        private INVOICE_ModelInterface invoiceModelInterface;

        private string eInvoicingCorrelationId;
        private int eInvoicingCompanyId;

        public override void Run()
        {
            Result = new ReadModel.ProcessFiberRenewEInvoicingResult
            {
                IsCompleted = false,
                ProcessingDetails = null
            };

            try
            {
                deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
                invoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);
                invoiceModelInterface = new INVOICE_ModelInterface(UserContext);

                ProcessOrder();
                Result.IsCompleted = true;
            }
            catch (WorkflowOperationException ex)
            {
                SetProcessingFailure(ex.GetJson());

                if (Parameter.IsRetry) throw;
            }
            catch (Exception ex)
            {
                SetProcessingFailure(ex.ToString());

                if (Parameter.IsRetry) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_PROCESSINGFAILURE, ex);
            }
        }

        private void ProcessOrder()
        {
            bool canProcess = deliveryModelInterface.UpdateFiberServiceEInvoicingOrderQueueItemProcessing(Parameter.EInvoicingOrderQueueItemId, processingId: null);
            if (!canProcess) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_PROCESSINGNOTVALID);

            eInvoicingCorrelationId = ParentWorkflow.Message?.SessionID;
            eInvoicingCompanyId = CompanyID ?? 1;

            DTO.SetInvoicingDataRequestInternal invoicingRequest;
            try
            {
                invoicingRequest = CreateInvoicingRequest();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_REQUESTNOTCREATED, ex);
            }

            try
            {
                invoiceModelInterface.SetInvoicingData(invoicingRequest);
            }
            catch (WorkflowOperationException ex) when (ex.MessageCode.Code == MessageCodesInvoice.ERR_SETINVOICEINGDATA.Code)
            {
                if (!IsOrderAlreadySent(Parameter.OrderId))
                {
                    throw;
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_SENDINGFAILURE, ex);
            }

            deliveryModelInterface.DeleteFiberServiceEInvoicingOrderQueueItem(Parameter.EInvoicingOrderQueueItemId);
        }

        private DTO.SetInvoicingDataRequestInternal CreateInvoicingRequest()
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

            ReadModel.InvoiceData invoiceData = invoiceReadModelInterface.GetInvoicingData(login: service.Login, serviceId: service.ServiceID, serviceType: ReadModel.enums.InvoiceServiceType.Fiber, companyId: eInvoicingCompanyId, correlationID: eInvoicingCorrelationId);
            if (invoiceData == null) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_NOINVOICEDATA);

            return new DTO.SetInvoicingDataRequestInternal
            {
                CorrelationID = eInvoicingCorrelationId,
                AppName = ParentWorkflow.Message.AppName,
                ClientIP = ClientIP,
                Operator = UserContext.UserName,

                InvoiceData = new DTO.InvoiceData
                {
                    IDCompany = eInvoicingCompanyId,
                    LoginType = 1,
                    Login = service.Login,

                    CustomerType = (DTO.Enums.InvoiceCustomerType)invoiceData.CustomerType,
                    InvoicePec = invoiceData.InvoicePEC,
                    SdiCode = invoiceData.SDICode,

                    Firstname = invoiceData.Firstname,
                    Surname = invoiceData.Surname,
                    BusinessName = invoiceData.BusinessName,

                    FiscalCode = invoiceData.FiscalCode,
                    VatCode = invoiceData.VATCode,

                    Address = invoiceData.Address,
                    City = invoiceData.City,
                    PostalCode = invoiceData.PostalCode,
                    Province = invoiceData.Province,
                    State = invoiceData.State,

                    Email = invoiceData.Email,
                    Phone = invoiceData.Phone,
                    Cell = invoiceData.Cell,
                    Fax = invoiceData.Fax
                },

                Orders = new List<int> { Parameter.OrderId },

                Services = new List<DTO.InvoiceDataService>
                {
                    new DTO.InvoiceDataService
                    {
                        IdService = service.ServiceID,
                        ServiceType = DTO.Enums.InvoiceServiceType.Fiber,
                        ServiceDescription = service.FiberServiceTypeCode
                    }
                }
            };
        }

        private bool IsOrderAlreadySent(int orderId)
        {
            try
            {
                var invoiceData = invoiceReadModelInterface.GetConsolidateInvoicingData(orderId, eInvoicingCompanyId, eInvoicingCorrelationId);
                return invoiceData != null;
            }
            catch
            {
                return false;
            }
        }

        private void SetProcessingFailure(string details)
        {
            Result.ProcessingDetails = new List<string> { details };

            try
            {
                deliveryModelInterface.UpdateFiberServiceEInvoicingOrderQueueItemProcessing(Parameter.EInvoicingOrderQueueItemId, processingId: null, processingDetails: details);
            }
            catch (Exception ex)
            {
                Result.ProcessingDetails.Add(ex.ToString());
            }
        }

        public override void Reverse()
        {
        }
    }
}
