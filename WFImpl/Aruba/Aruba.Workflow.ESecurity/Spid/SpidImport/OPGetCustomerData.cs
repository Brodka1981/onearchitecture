using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPGetCustomerData: OperationBase<DTO.PostImportSpidServiceRequest, DTO.PostImportSpidServiceResponse, NullWorkflowOperationValidator<DTO.PostImportSpidServiceRequest>>
    {
        const string SPIDGDPRSERVICECODE = "SPIDFIS";

        public OPGetCustomerData(DTO.PostImportSpidServiceRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            DTO.PostImportSpidServiceResponse result = new DTO.PostImportSpidServiceResponse();

            DTO.GetCustomerDataResult customer = null;
            if (Parameter != null)
            {
                if (Parameter.CustomerData != null)
                { customer = GetCustomerData(Parameter.CustomerData); }
            }

            result.CustomerData = customer.CustomerResult;
            result.CustomerID = customer.CustomerResult.CustomerCode.ToInt();

            result.NewCustomerCreated = customer.NewCustonerCreated;

            Result = result;
        }

        public DTO.GetCustomerDataResult GetCustomerData(DTO.SpidImportDemographicData custData)
        {
            CustomerResult customer = null;
            DTO.GetCustomerDataResult retData = new DTO.GetCustomerDataResult
            {
                NewCustonerCreated = false
            };



            //Check mandatory data
            if (custData != null)
            {
                if (custData.CustomerType == 0)
                { throw new Exception(MessageCodesESecurity.ERR_SPID_IMPORT_MISSINGANAGRAPHICTYPE.Message); }

                List<int> FiscalCodeRequired = new List<int>() { 1, 2 };
                if (FiscalCodeRequired.Contains(custData.CustomerType) && String.IsNullOrWhiteSpace(custData.FiscalCode))
                {
                    MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("FiscalCode is mising or invalid.");
                    throw new WorkflowOperationException(code);
                }

                List<int> VatNumberRequired = new List<int>() { 3, 4 };
                if (VatNumberRequired.Contains(custData.CustomerType) && String.IsNullOrWhiteSpace(custData.VATNumber))
                {
                    MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("VatNumber is missing or invalid");
                    throw new WorkflowOperationException(code);
                }

                List<int> namesRequired = new List<int> { 1, 2, 4 };
                if (namesRequired.Contains(custData.CustomerType))
                {
                    if ((String.IsNullOrWhiteSpace(custData.FirstName)) || (String.IsNullOrWhiteSpace(custData.LastName)))
                    {
                        MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("Name or surname missing or invalid");
                        throw new WorkflowOperationException(code);
                    }
                }

                if (!String.IsNullOrWhiteSpace(custData.VATNumber) && (custData.CustomerType == 1))
                {
                    MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("VatNumber specified for physical person");
                    throw new WorkflowOperationException(code);
                }

                if (!String.IsNullOrWhiteSpace(custData.VATNumber) && (String.IsNullOrWhiteSpace(custData.CoutryCode)))
                {
                    MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("County code is missing or invalid");
                    throw new WorkflowOperationException(code);
                }

                //Check if user exist
                Anagrafica anag = null;
                string CFTrimmed = custData.FiscalCode.RemoveWhitespacesSmart();
                string vatTrimmed = custData.VATNumber.RemoveWhitespacesSmart();
                TECHNO_CUST_ReadModelInterface technoCustRMInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                if (namesRequired.Contains(custData.CustomerType))
                {
                    int TipoRicerca = custData.CustomerType == 1 ? 1 :2; //1: cerca solo per CodiceFiscale e PIVA vuota, 2: cerca per codice fiscale e PIVA, altro: cerca per PIVA 

                    //Using fiscalCode
                    if (technoCustRMInterface.ExistsFiscalCode(CFTrimmed))
                    {
                        //Search anag data using fiscal code
                        //anag = technoCustRMInterface.GetAnagraficaByCodiceFiscale(custData.FiscalCode);
                        anag = technoCustRMInterface.GetAnagraficaByCodiceFiscaleExt(vatTrimmed, CFTrimmed, TipoRicerca);
                    }
                }
                else
                {   //Using VatNumber                    
                    if (technoCustRMInterface.ExistsVatNumber(vatTrimmed, custData.CoutryCode.ToUpper()))
                    {
                        anag = technoCustRMInterface.GetAnagraficaByPIVA(vatTrimmed);
                    }

                    //VatNumber and fiscal code must be the same
                    if (anag != null)
                    {
                        if (!String.IsNullOrWhiteSpace(anag.CodiceFiscale) && !String.IsNullOrWhiteSpace(CFTrimmed)
                            && (anag.CodiceFiscale.Trim() != CFTrimmed))
                        {
                            MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("FiscalCode passed is different from current data.");
                            throw new WorkflowOperationException(code);
                        }
                    }
                }

                if (anag != null)
                {
                    customer = technoCustRMInterface.GetCustomerByID(anag.IDAnagrafica);
                    if (customer != null)
                    {
                        retData.CustomerResult = customer;
                        //Ricerca della login più adatta.
                        //1. se esiste già identità L1(upselling) prendere sua login
                        //2. se NO L1 ed esiste 1 login prendo quella
                        //3. se login>1 creare nuova login 

                        DELIVERY_ReadModelInterface deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                        var spidService = deliveryReadModel.GetSpidIdentityServicesForCustomer(anag.IDAnagrafica).FirstOrDefault();

                        if (spidService != null)
                        {
                            GetSpidServiceDetailResult spidServiceDetail = deliveryReadModel.GetSpidServiceDetail(spidService.ServiceID);
                            if (spidServiceDetail != null)
                            {
                                customer.UserName = spidServiceDetail.Login;
                                return retData;
                            }
                            else
                            {
                                MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_LOGIN_ERROR.AddPar("");
                                throw new WorkflowOperationException(code);
                            }
                        }

                        List<String> logins = technoCustRMInterface.GetLoginsByIdAnagrafica(anag.IDAnagrafica);

                        //Customer exists but more than one, don't know which one to take, then Insert new one.
                        if (logins.Count() > 1)
                        {
                            DTO.CreateLogin CreateLoginParameter = new DTO.CreateLogin()
                            {
                                CompanyCode = "ARUBA",
                                IDAnagrafica = anag.IDAnagrafica,
                                ClientIP = this.ClientIP,
                                CustomerCode = anag.IDAnagrafica.ToString(),
                                GeneratePassword = true,
                                UseImportTemplateForNotification = Parameter.UseCustomTemplateForNotifications,

                                // DEV-5793
                                //SkipNotification = !Parameter.SendMailNewCustomerCredentials
                                SkipNotification = true
                            };

                            try
                            {
                                var wfExecution = ExecuteWorkflow<DTO.CreateLogin>("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFCreateLogin", CreateLoginParameter, false);

                                if (wfExecution.Success)
                                {
                                    retData.NewCustonerCreated = true;
                                    String userLogin = wfExecution.GetResultValue<String>();
                                    customer.UserName = userLogin;
                                    return retData;
                                }
                                else
                                {
                                    MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_LOGIN_ERROR.AddPar(wfExecution.ResultMessage);
                                    throw new WorkflowOperationException(code);
                                }
                            }
                            catch (WorkflowOperationException wex)
                            {
                                throw new WorkflowOperationException(wex.MessageCode, wex);
                            }
                        }
                    }
                }

                if (customer == null)
                {   //Customer does not exist. Insert new one.
                    try
                    {
                        var internalCustomerEntity = new DTO.CustomerInternal()
                        {
                            CompanyCode = UserContext.CompanyCode,
                            BrandCode = UserContext.ParentCompanyBrandCode,
                        };
                        internalCustomerEntity.ContactData = GetCustomerContractData(custData);

                        internalCustomerEntity.GdprParameters = new Business.DTO.GdprParameters();

                        internalCustomerEntity.GdprParameters.GdprContractsRequestParameters = new Business.DTO.GdprContractsRequestParameters()
                        {
                            LanguageIsoCode = "it-IT",
                            SubjectLegalType = (DTO.Enums.SubjectLegalType)custData.CustomerType,
                            ServiceCode = SPIDGDPRSERVICECODE

                        };

                        internalCustomerEntity.GdprParameters.GdprContractSignatures = new List<Business.DTO.GdprContractSignature>();
                        foreach (var p in Parameter.Contracts)
                        {
                            internalCustomerEntity.GdprParameters.GdprContractSignatures.Add(new Business.DTO.GdprContractSignature()
                            {
                                ContractId = p.ContractId,
                                ContractTypeCode = p.ContractTypeCode,
                                ChannelType = p.ChannelType,
                                IsSigned = p.Consensus
                            });
                        }

                        internalCustomerEntity.BrandCode = "ARUBA";

                        // DEV-5793
                        //internalCustomerEntity.SkipNotification = !Parameter.SendMailNewCustomerCredentials;

                        // set SkipNotification=true to skip notification in WFRegisterCustomer
                        // and manage notification locally, if WFRegisterCustomer is executed successfully.
                        internalCustomerEntity.SkipNotification = true;
                        internalCustomerEntity.UseImportTemplateForNotification = Parameter.UseCustomTemplateForNotifications;

                        var wfExecution = ExecuteWorkflow<DTO.CustomerInternal>("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFRegisterCustomer", internalCustomerEntity, false);

                        if (wfExecution.Success)
                        {
                            retData.NewCustonerCreated = true;
                            //Get the customer result 
                            CustomerInfo custInfo = wfExecution.GetResultValue<CustomerInfo>();
                            if (custInfo != null)
                            {
                                customer = new CustomerResult()
                                {
                                    BrandCode = custInfo.BrandCode,
                                    BrandName = custInfo.BrandName,
                                    CompanyCode = custInfo.CompanyCode,
                                    CustomerCode = custInfo.CustomerCode,
                                    CustomerFirstName = custInfo.ContactData?.FirstName,
                                    CustomerLastName = custInfo.ContactData?.LastName,
                                    CustomerBusinessName = custInfo.ContactData?.BusinessName,
                                    Email = custInfo.ContactData?.Email,
                                    FaxNumber = custInfo.ContactData?.FaxNumber,
                                    FiscalCode = custInfo.ContactData.FiscalCode,
                                    MobilePhoneNumber = custInfo.ContactData?.MobilePhoneNumber,
                                    PhoneNumber = custInfo.ContactData?.PhoneNumber,
                                    UserName = custInfo.Usernames?.First(),
                                    VatNumber1 = custInfo.ContactData?.VatNumber1,
                                    StateCode = custInfo.ContactData?.CountryCode,
                                    ProvinceCode = custInfo.ContactData?.ProvinceCode,
                                    Commune = custInfo.ContactData?.City,
                                    Address = custInfo.ContactData?.StreetAddress,
                                    ZipCode = custInfo.ContactData?.ZipCode,
                                    SubjectLegalTypeID = (Business.ReadModel.Enums.SubjectLegalType)custData.CustomerType
                                };
                                retData.CustomerResult = customer;
                            }
                            else
                            {
                                MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_ANAG_ERROR.AddPar("Unable to create customer data record");
                                throw new WorkflowOperationException(code);
                            }
                        }
                        else
                        {

                            MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_ANAG_ERROR.AddPar(wfExecution.ResultMessage);
                            throw new WorkflowOperationException(code);
                        }
                    }
                    catch (WorkflowOperationException wex)
                    {
                        throw new WorkflowOperationException(wex.MessageCode, wex);
                    }
                }
            }

            return retData;
        }

        private DTO.CustomerContactData GetCustomerContractData(DTO.SpidImportDemographicData from)
        {
            DTO.CustomerContactData to = null;

            if (from != null)
            {
                to = new Business.DTO.CustomerContactData();
                to.SubjectLegalTypeID = from.CustomerType;     //(int)SubjectLegalType.Company_Business
                to.Email = from.Email;
                to.FirstName = from.FirstName;
                to.LastName = from.LastName;
                to.BusinessName = from.BusinessName;
                to.StreetAddress = from.Address;
                to.ZipCode = from.ZIPCode;
                to.City = from.City;
                to.CountryCode = from.CoutryCode;
                to.FiscalCode = from.FiscalCode;
                to.VatNumber1 = from.VATNumber;
                to.Province = from.PR;
                to.ProvinceCode = from.PR;
                to.PhoneNumber = GetPhoneNumber(from.TelNumber);
                to.MobilePhoneNumber = GetPhoneNumber(from.CellPhoneNumber);
                to.FaxNumber = new DTO.PhoneNumber();
                to.BirthDate = new DateTime(1900, 1, 1);
            }

            return to;
        }

        private DTO.PhoneNumber GetPhoneNumber(string number)
        {
            DTO.PhoneNumber result = new Business.DTO.PhoneNumber();
            if (!string.IsNullOrWhiteSpace(number))
            { 
                if (number.StartsWith("+") && (number.Length > 3))
                {
                    result.Prefix = number.Substring(0, 3);
                    result.Number = number.Substring(4);
                }
                else
                {
                    result.Number = number;
                }
            }

            return result;
        }


        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        { }
    }
}
