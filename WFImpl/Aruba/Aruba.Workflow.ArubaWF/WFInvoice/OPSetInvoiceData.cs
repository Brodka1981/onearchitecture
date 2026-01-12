using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.CBA_ServiceReference;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFInvoice
{
    public class OPSetInvoiceData : OperationBase<DTO.SetInvoicingDataRequest, SetInvoicingDataResponse, NullWorkflowOperationValidator<DTO.SetInvoicingDataRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSetInvoiceData(DTO.SetInvoicingDataRequest parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new SetInvoicingDataResponse()
            {
                SuccessOperation = false
            };

            try
            {
                if (Parameter.BypassOperation.GetValueOrDefault())
                {
                    Result.SuccessOperation = true;
                    return;
                }

                var invoiceModelInterface = new INVOICE_ModelInterface(UserContext);
                var invoiceReadModel = new INVOICE_ReadModelInterface(UserContext);
               
                //Set CorrelationId (to track the flow)
                string correlationID = ParentWorkflow.Message.SessionID;

                //Get Current InvoiceData
                InvoiceDataService service = Parameter.Services.FirstOrDefault();
                Aruba.Business.ReadModel.enums.InvoiceServiceType invoiceServiceType = (Aruba.Business.ReadModel.enums.InvoiceServiceType)service.ServiceType;

                DTO.SetInvoicingDataRequestInternal request = new DTO.SetInvoicingDataRequestInternal();
                request.AppName = Parameter.AppName;
                request.ClientIP = Parameter.ClientIP;
                request.Operator = Parameter.Operator;
                request.Orders = Parameter.Orders;
                request.Services = Parameter.Services;
                request.CorrelationID = correlationID;

                if (Parameter.InvoiceData != null)
                {
                    request.InvoiceData = Parameter.InvoiceData;

                    //Set InvoicePec and SdiCode
                    if (Parameter.CustomerInvoiceIdentity != null && !string.IsNullOrWhiteSpace(Parameter.CustomerInvoiceIdentity.SdiCode) && string.IsNullOrWhiteSpace(request.InvoiceData.SdiCode))
                    {
                        request.InvoiceData.SdiCode = Parameter.CustomerInvoiceIdentity.SdiCode;
                    }

                    if (Parameter.CustomerInvoiceIdentity != null && !string.IsNullOrWhiteSpace(Parameter.CustomerInvoiceIdentity.InvoicePec) && string.IsNullOrWhiteSpace(request.InvoiceData.InvoicePec))
                    {
                        request.InvoiceData.InvoicePec = Parameter.CustomerInvoiceIdentity.InvoicePec;
                    }

                    request.InvoiceData.LoginType = 1; //Aruba Login                    
                    request.InvoiceData.Login = Parameter.Login;
                    request.InvoiceData.IDCompany = Parameter.IDCompany;
                }
                else
                {
                    Aruba.Business.ReadModel.InvoiceData invoiceDataRead;
                    if (Parameter.ThirdPartyInvoiceData != null)
                    {
                        invoiceDataRead = new Business.ReadModel.InvoiceData();
                        invoiceDataRead.Address = Parameter.ThirdPartyInvoiceData.Address;
                        invoiceDataRead.BusinessName = Parameter.ThirdPartyInvoiceData.BusinessName;
                        invoiceDataRead.City = Parameter.ThirdPartyInvoiceData.City;
                        invoiceDataRead.Email = Parameter.ThirdPartyInvoiceData.Email;
                        invoiceDataRead.FiscalCode = Parameter.ThirdPartyInvoiceData.FiscalCode;
                        invoiceDataRead.Phone = Parameter.ThirdPartyInvoiceData.Phone;
                        invoiceDataRead.Cell = Parameter.ThirdPartyInvoiceData.Phone;
                        invoiceDataRead.PostalCode = Parameter.ThirdPartyInvoiceData.PostalCode;
                        invoiceDataRead.Province = Parameter.ThirdPartyInvoiceData.Province;
                        invoiceDataRead.State = Parameter.ThirdPartyInvoiceData.State;
                        invoiceDataRead.VATCode = Parameter.ThirdPartyInvoiceData.VatCode;
                        invoiceDataRead.SDICode = Parameter.ThirdPartyInvoiceData.SdiCode;
                        invoiceDataRead.InvoicePEC = Parameter.ThirdPartyInvoiceData.InvoicePec;
                        invoiceDataRead.Fax = Parameter.ThirdPartyInvoiceData.Fax;
                        invoiceDataRead.Firstname = Parameter.ThirdPartyInvoiceData.Firstname;
                        invoiceDataRead.Surname = Parameter.ThirdPartyInvoiceData.Surname;
                        invoiceDataRead.IDCompany = Parameter.IDCompany;
                        invoiceDataRead.LoginType = 1; // Aruba
                        invoiceDataRead.Login = Parameter.Login;
                        switch (Parameter.ThirdPartyInvoiceData.FiscalType)
                        {
                            case InvoiceCustomerType.Individual:
                                invoiceDataRead.CustomerType = Business.ReadModel.Enums.InvoiceCustomerType.Individual;
                                break;
                            case InvoiceCustomerType.Freelance:
                                invoiceDataRead.CustomerType = Business.ReadModel.Enums.InvoiceCustomerType.Freelance;
                                break;
                            case InvoiceCustomerType.Company_Business:
                                invoiceDataRead.CustomerType = Business.ReadModel.Enums.InvoiceCustomerType.Company_Business;
                                break;
                            case InvoiceCustomerType.IndividualBusiness:
                                invoiceDataRead.CustomerType = Business.ReadModel.Enums.InvoiceCustomerType.IndividualBusiness;
                                break;
                            case InvoiceCustomerType.PublicAdministration:
                                invoiceDataRead.CustomerType = Business.ReadModel.Enums.InvoiceCustomerType.PublicAdministration;
                                break;
                            default:
                                throw new WorkflowOperationException(MessageCodesESecurity.ERR_INVOICE_CUSTOMER_TYPE_NOT_FOUND.AddPar(Parameter.ThirdPartyInvoiceData.FiscalType));
                        }
                    }
                    else if (Parameter.IsAutoRenew)
                    {
                        invoiceDataRead = invoiceReadModel.GetInvoicingDataByServiceId(Parameter.Login, Parameter.IDCompany, invoiceServiceType, service.IdService, correlationID);
                    }
                    else
                    {
                        invoiceDataRead = invoiceReadModel.GetMainInvoicingData(Parameter.Login, Parameter.IDCompany, invoiceServiceType, correlationID, false);
                    }

                    //Populate request
                    if (invoiceDataRead != null)
                    {
                        InvoiceCustomerType customerType;
                        string sdiCode = null;
                        string invoicePec = null;

                        if (Parameter.ThirdPartyInvoiceData != null)
                        {
                            customerType = Parameter.ThirdPartyInvoiceData.FiscalType;
                            sdiCode = Parameter.ThirdPartyInvoiceData.SdiCode;
                            invoicePec = Parameter.ThirdPartyInvoiceData.InvoicePec;
                        }
                        else
                        {
                            //Set customerType
                            if (Parameter.CustomerInvoiceIdentity != null && Parameter.CustomerInvoiceIdentity.CustomerType.HasValue)
                            {
                                customerType = Parameter.CustomerInvoiceIdentity.CustomerType.Value;
                            }
                            else
                            {
                                customerType = (InvoiceCustomerType)invoiceDataRead.CustomerType;
                            }

                            //Set InvoicePec and SdiCode
                            if (Parameter.CustomerInvoiceIdentity == null && invoiceDataRead != null)
                            {
                                sdiCode = invoiceDataRead.SDICode;
                                invoicePec = invoiceDataRead.InvoicePEC;
                            }
                            else
                            {
                                sdiCode = Parameter.CustomerInvoiceIdentity.SdiCode;
                                invoicePec = Parameter.CustomerInvoiceIdentity.InvoicePec;
                            }
                        }

                        request.InvoiceData = new DTO.InvoiceData();
                        request.InvoiceData.InvoicePec = invoicePec;
                        request.InvoiceData.CustomerType = customerType;
                        request.InvoiceData.SdiCode = sdiCode;

                        request.InvoiceData.Address = invoiceDataRead.Address;
                        request.InvoiceData.BusinessName = invoiceDataRead.BusinessName;
                        request.InvoiceData.City = invoiceDataRead.City;
                        request.InvoiceData.Email = invoiceDataRead.Email;
                        request.InvoiceData.Firstname = invoiceDataRead.Firstname;
                        request.InvoiceData.FiscalCode = invoiceDataRead.FiscalCode;
                        request.InvoiceData.Phone = invoiceDataRead.Phone;
                        request.InvoiceData.Cell = invoiceDataRead.Cell;
                        request.InvoiceData.Fax = invoiceDataRead.Fax;
                        request.InvoiceData.PostalCode = invoiceDataRead.PostalCode;
                        request.InvoiceData.Province = invoiceDataRead.Province;
                        request.InvoiceData.State = invoiceDataRead.State;
                        request.InvoiceData.Surname = invoiceDataRead.Surname;
                        request.InvoiceData.VatCode = invoiceDataRead.VATCode;

                        request.InvoiceData.LoginType = 1; //Aruba Login
                        request.InvoiceData.Login = Parameter.Login;
                        request.InvoiceData.IDCompany = Parameter.IDCompany;
                    }
                }

                //Call Set
                Result.SuccessOperation = invoiceModelInterface.SetInvoicingData(request);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesInvoice.ERR_SETINVOICEINGDATA_GENERIC)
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