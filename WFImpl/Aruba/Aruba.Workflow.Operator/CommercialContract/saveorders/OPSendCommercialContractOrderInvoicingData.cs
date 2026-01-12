using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPSendCommercialContractOrderInvoicingData : OperationBase<DTO.SendCommercialContractOrderInvoicingDataRequest, ReadModel.SendCommercialContractOrderInvoicingDataResponse, NullWorkflowOperationValidator<DTO.SendCommercialContractOrderInvoicingDataRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSendCommercialContractOrderInvoicingData(DTO.SendCommercialContractOrderInvoicingDataRequest parameter) : base(parameter) { }

        private const int ArubaLoginType = 1;
        private const int ArubaCompanyId = 1;

        public override void Run()
        {
            Result = new ReadModel.SendCommercialContractOrderInvoicingDataResponse();

            try
            {
                DTO.SetInvoicingDataRequestInternal request = CreateSetInvoicingDataRequest(Parameter, ParentWorkflow.Message);

                if (request.Services.Any())
                {
                    request.InvoiceData = GetCustomerInvoiceData(request);
                    SendInvoiceData(request);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SENDINVOICINGDATA_EXCEPTION, ex))
                {
                    SystemException = ex
                };
            }
        }

        private DTO.SetInvoicingDataRequestInternal CreateSetInvoicingDataRequest(DTO.SendCommercialContractOrderInvoicingDataRequest request, MessageBrokerRequest message)
        {
            return new DTO.SetInvoicingDataRequestInternal
            {
                Services = GetServicesInvoiceData(request),
                Orders = request.OrderServices.SelectMany(service => service.OrdersInserted).Distinct().ToList(),

                InvoiceData = new DTO.InvoiceData
                {
                    IDCompany = message.CompanyID ?? ArubaCompanyId,
                    Login = request.Login,
                    LoginType = ArubaLoginType
                },

                AppName = message.AppName,
                ClientIP = message.ClientIP,
                CorrelationID = message.SessionID,
                Operator = message.UserContext.UserName
            };
        }

        private List<DTO.InvoiceDataService> GetServicesInvoiceData(DTO.SendCommercialContractOrderInvoicingDataRequest request)
        {
            var invoiceData = new List<DTO.InvoiceDataService>();

            IEnumerable<DTO.CommercialContractAssignedService> serverServices = request.OrderServices.Where(service => service.ServiceType == DTO.Enums.CommContractsServiceType.DedicatedServer || service.ServiceType == DTO.Enums.CommContractsServiceType.Colocation);
            IEnumerable<DTO.CommercialContractAssignedService> cloudServices = request.OrderServices.Where(service => service.ServiceType == DTO.Enums.CommContractsServiceType.CloudComputing || service.ServiceType == DTO.Enums.CommContractsServiceType.ManagedServices);

            invoiceData.AddRange(serverServices.Select(service => new DTO.InvoiceDataService
            {
                CommercialContractCode = request.ContractCode,
                ServiceType = DTO.Enums.InvoiceServiceType.ServerDedicati,
                IdService = service.ServiceId,
                ServiceDescription = service.ServiceDescription
            }));

            if (cloudServices.Any())
            {
                invoiceData.Add(new DTO.InvoiceDataService
                {
                    CommercialContractCode = request.ContractCode,
                    ServiceType = DTO.Enums.InvoiceServiceType.CloudComputing,
                    IdService = cloudServices.First().ServiceId,
                    ServiceDescription = "Cloud"
                });
            }

            return invoiceData;
        }

        private DTO.InvoiceData GetCustomerInvoiceData(DTO.SetInvoicingDataRequestInternal request)
        {
            var invoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);

            ReadModel.enums.InvoiceServiceType invoiceServiceType = ReadModel.enums.InvoiceServiceType.ServerDedicati;
            if (request.Services.Any())
            {
                invoiceServiceType = (ReadModel.enums.InvoiceServiceType)request.Services.First().ServiceType;
            }

            ReadModel.InvoiceData invoiceData = null;
            try
            {
                invoiceData = invoiceReadModelInterface.GetMainInvoicingData(request.InvoiceData.Login, request.InvoiceData.IDCompany, invoiceServiceType, request.CorrelationID, false);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SENDINVOICINGDATA_INVOICEDATAFETCH.AddPar(e.Message));
            }

            if (invoiceData == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SENDINVOICINGDATA_INVOICEDATAFETCH.AddPar("GetMainInvoicingData returned empty result"));
            }

            return new DTO.InvoiceData
            {
                Login = request.InvoiceData.Login,
                LoginType = request.InvoiceData.LoginType,
                IDCompany = request.InvoiceData.IDCompany,

                CustomerType = (DTO.Enums.InvoiceCustomerType)invoiceData.CustomerType,
                Address = invoiceData.Address,
                BusinessName = invoiceData.BusinessName,
                Cell = invoiceData.Cell,
                City = invoiceData.City,
                Email = invoiceData.Email,
                Fax = invoiceData.Fax,
                Firstname = invoiceData.Firstname,
                FiscalCode = invoiceData.FiscalCode,
                HouseNumber = invoiceData.HouseNumber,
                InvoicePec = invoiceData.InvoicePEC,
                Phone = invoiceData.Phone,
                PostalCode = invoiceData.PostalCode,
                Province = invoiceData.Province,
                SdiCode = invoiceData.SDICode,
                State = invoiceData.State,
                Surname = invoiceData.Surname,
                VatCode = invoiceData.VATCode
            };
        }

        private void SendInvoiceData(DTO.SetInvoicingDataRequestInternal request)
        {
            var invoiceModelInterface = new INVOICE_ModelInterface(UserContext);

            try
            {
                invoiceModelInterface.SetInvoicingData(request);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SENDINVOICINGDATA_INVOICEDATASET.AddPar(e.Message));
            }
        }

        public override void Reverse()
        {
        }
    }
}