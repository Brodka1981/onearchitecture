using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ESecurity.Spid.Import
{
    public class OPCustomer : OperationBase<OPImportSpidCustomerRequest, OPImportSpidCustomerResponse, NullWorkflowOperationValidator<OPImportSpidCustomerRequest>>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        private readonly ISpidBusinessLayer _spidBl;
        private readonly string _brandCode;
        private readonly string languageIsoCode = "it-IT";


        public OPCustomer(ISpidBusinessLayer spidBl, OPImportSpidCustomerRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPCustomer", "ISpidBusinessLayer"));
            _spidBl = spidBl;

            _brandCode = "ARUBA";
        }

        public override void Run()
        {
            Result = new OPImportSpidCustomerResponse()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                NewCustomerCreated = false,
                MailCredentialsSended = false,
                NewLoginCreated = false,
                CustomerData = null,
            };

            if (Parameter.Contracts == null)
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "Parameter.Contracts").Message);
                return;
            }

            if (Parameter.CustomerData == null)
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "Parameter.CustomerData").Message);
                return;
            }

            try
            {
                CheckCustomerData();

                //Check if user exist
                var anagraphic = _spidBl.GetAnagraphic(
                   Parameter.CustomerData.FiscalCode.RemoveWhitespacesSmart(),
                   Parameter.CustomerData.VATNumber.RemoveWhitespacesSmart());

                // if no, create new with new login
                if (anagraphic == null)
                    CreateNewCustomer();
                else
                {
                    // get logins
                    Result.CustomerData = _spidBl.GetCustomerByID(anagraphic.IDAnagrafica);

                    // if already exists SPID service
                    var spidService = _spidBl.GetSpidServiceFromCustomerId(Result.CustomerData.CustomerCode.ToInt());

                    //2 no services found, get logins
                    if (spidService == null || !spidService.Any())
                    {
                        var logins = _spidBl.GetLoginsByAnagraphicID(Result.CustomerData.CustomerCode.ToInt());

                        //3 if exists more then 1, create new
                        if (logins != null && logins.Any() && logins.Count > 1)
                            CreateNewLogin();
                    }
                    //1. get login (mode upgrade)
                    else
                    {                        
                        var getActiveIdentity = spidService
                                        .OrderByDescending(l => l.ServiceID) // order by serviceid for get last identoty
                                        .FirstOrDefault(j => !j.ParentServiceId.HasValue // get identity active, suspended or deleted
                                                        && j.IdServiceState.HasValue
                                                        && (_spidBl.ToServiceState(j.IdServiceState.Value).Equals(ServiceStatus.Active)
                                                         || _spidBl.ToServiceState(j.IdServiceState.Value).Equals(ServiceStatus.Suspended)
                                                         || _spidBl.ToServiceState(j.IdServiceState.Value).Equals(ServiceStatus.Deleted) // anche cancellate perchè serve solo per recuperare lo username
                                                         )
                                                        );
                        if (getActiveIdentity != null)
                            Result.CustomerData.UserName = spidService.First().Login;
                        else
                            throw new WorkflowOperationException(
                                MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_LOGIN_ERROR.AddPar(
                                    string.Format("No identity active for CustomerID: {0}", Result.CustomerData.CustomerCode))
                                );
                    }
                }

                if (Result.NewCustomerCreated && Parameter.SendMailNewCustomerCredentials)
                {
                    NotificationsCaller.SendNotification(
                           serviceType: ServiceTypes.ACCOUNT,
                           notificationType: NotificationTypes.CustomerRegistrationSpidImport,
                           recipients: new List<Recipient>()
                           {
                                    new Recipient(Result.CustomerData.Email,AddressTypes.Mail)
                           },
                           parameters: new List<Parameter>()
                           {
                                    new Parameter("LOGIN",Result.CustomerData.UserName),
                                    new Parameter("ANNOCOPYRIGHT",DateTime.Now.Year.ToString()),
                           },
                           languageIsoCode: string.Empty, //Parameter.LanguageIsoCode,
                           additionalInfo: new AdditionalInfo()
                           {
                               CompanyID = UserContext.CompanyID,
                               CustomerID = Result.CustomerData.CustomerCode.ToInt()
                           }
                       );

                    Result.MailCredentialsSended = true;
                }

            }
            catch (WorkflowOperationException wex)
            {
                AddInformation(SeverityType.ERROR, null, wex.GetDescription());
            }
            catch (Exception ex)
            {
                AddInformation(SeverityType.FATAL, ex, string.Empty);
            }

        }

        /// <summary>
        /// Check Customer Data from Parameters
        /// </summary>
        private void CheckCustomerData()
        {
            var type = _spidBl.ConvertToSubjectLegalType(Parameter.CustomerData.CustomerType);

            bool fiscalCodeRequired = type.Equals(Business.ReadModel.Enums.SubjectLegalType.Individual)
                                   || type.Equals(Business.ReadModel.Enums.SubjectLegalType.Freelance);

            bool vatNumberRequired = type.Equals(Business.ReadModel.Enums.SubjectLegalType.Company_Business)
                                   || type.Equals(Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness);

            bool namesRequired = type.Equals(Business.ReadModel.Enums.SubjectLegalType.Individual)
                                  || type.Equals(Business.ReadModel.Enums.SubjectLegalType.Freelance)
                                  || type.Equals(Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness);

            bool unknowProfile = type.Equals(Business.ReadModel.Enums.SubjectLegalType.Unknown)
                                  || type.Equals(Business.ReadModel.Enums.SubjectLegalType.Other);

            if (unknowProfile)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_ORDER_INVALID_ANAGRAPHIC.AddPar(Parameter.CustomerData.CustomerType));

            if (fiscalCodeRequired && string.IsNullOrWhiteSpace(Parameter.CustomerData.FiscalCode))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar("FiscalCode is missing or invalid."));

            if (vatNumberRequired && string.IsNullOrWhiteSpace(Parameter.CustomerData.VATNumber))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar("VatNumber is missing or invalid"));

            if (namesRequired && (string.IsNullOrWhiteSpace(Parameter.CustomerData.FirstName) || string.IsNullOrWhiteSpace(Parameter.CustomerData.LastName)))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar("Name or surname missing or invalid"));

            if (!string.IsNullOrWhiteSpace(Parameter.CustomerData.VATNumber) && type.Equals(Business.ReadModel.Enums.SubjectLegalType.Individual))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar("VatNumber specified for physical person"));

            if (!string.IsNullOrWhiteSpace(Parameter.CustomerData.VATNumber) && string.IsNullOrWhiteSpace(Parameter.CustomerData.CoutryCode))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar("County code is missing or invalid"));
        }

        /// <summary>
        /// Call WFCreateLogin for create new login
        /// </summary>
        private void CreateNewLogin()
        {
            var wfExecution = ExecuteWorkflow<CreateLogin>(
               "Aruba.Workflow.ArubaWF",
               "Aruba.Workflow.ArubaWF.WFCustomer.WFCreateLogin",
               new CreateLogin()
               {
                   CompanyCode = _brandCode,
                   ClientIP = this.ClientIP,
                   GeneratePassword = true,
                   SkipNotification = true,
                   IDAnagrafica = Result.CustomerData.CustomerCode.ToInt(),
                   CustomerCode = Result.CustomerData.CustomerCode,
                   UseImportTemplateForNotification = Parameter.UseCustomTemplateForNotifications,
               },
               false);

            if (wfExecution == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_LOGIN_ERROR.AddPar("WFCreateLogin return null"));

            if (!wfExecution.Success)
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_LOGIN_ERROR.AddPar(
                        string.Concat("Error on CreateLogin: ", 
                        wfExecution.Error != null ? wfExecution.Error.Message : wfExecution.ResultMessage
                        )));

            Result.NewCustomerCreated = true;
            Result.NewLoginCreated = true;
            Result.CustomerData.UserName = wfExecution.GetResultValue<String>();

        }

        /// <summary>
        /// Call WFRegisterCustomer for insert new anagraphic
        /// </summary>
        private void CreateNewCustomer()
        {
            var internalCustomerEntity = new CustomerInternal()
            {
                SkipNotification = true,
                CompanyCode = UserContext.CompanyCode,
                BrandCode = _brandCode,
                UseImportTemplateForNotification = Parameter.UseCustomTemplateForNotifications,
                ContactData = new CustomerContactData()
                {
                    SubjectLegalTypeID = Parameter.CustomerData.CustomerType,
                    Email = Parameter.CustomerData.Email,
                    FirstName = Parameter.CustomerData.FirstName,
                    LastName = Parameter.CustomerData.LastName,
                    BusinessName = Parameter.CustomerData.BusinessName,
                    StreetAddress = Parameter.CustomerData.Address,
                    ZipCode = Parameter.CustomerData.ZIPCode,
                    City = Parameter.CustomerData.City,
                    CountryCode = Parameter.CustomerData.CoutryCode,
                    FiscalCode = Parameter.CustomerData.FiscalCode,
                    VatNumber1 = Parameter.CustomerData.VATNumber,
                    Province = Parameter.CustomerData.PR,
                    ProvinceCode = Parameter.CustomerData.PR,
                    PhoneNumber = _spidBl.GetPhoneNumber(Parameter.CustomerData.TelNumber),
                    MobilePhoneNumber = _spidBl.GetPhoneNumber(Parameter.CustomerData.CellPhoneNumber),
                    FaxNumber = _spidBl.GetPhoneNumber(string.Empty),
                    BirthDate = Parameter.CustomerData.BirthDay.HasValue ? Parameter.CustomerData.BirthDay.Value : new DateTime(1900,1,1),
                },
                GdprParameters = new GdprParameters()
                {
                    GdprContractsRequestParameters = new GdprContractsRequestParameters()
                    {
                        LanguageIsoCode = languageIsoCode,
                        SubjectLegalType = MappingGetSubjectLegalType(),
                        ServiceCode = _spidBl.GetGdprServiceCodeFromIdentityType(_spidBl.ConvertToSubjectLegalType(Parameter.CustomerData.CustomerType))
                    },
                    GdprContractSignatures = new List<Business.DTO.GdprContractSignature>()
                },
            };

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

            var wfExecution = ExecuteWorkflow<CustomerInternal>(
                "Aruba.Workflow.ArubaWF",
                "Aruba.Workflow.ArubaWF.WFCustomer.WFRegisterCustomer",
                internalCustomerEntity, false);

            if (wfExecution == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_ANAG_ERROR.AddPar("WFRegisterCustomer return null"));

            if (!wfExecution.Success)
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_ANAG_ERROR.AddPar(                        
                        string.Concat(
                            "Unable to create customer data record: ",
                            wfExecution.Error != null ?  wfExecution.Error.Message : wfExecution.ResultMessage
                        )));

            //Get the customer result 
            var custInfo = wfExecution.GetResultValue<CustomerInfo>();
            if (custInfo == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_ANAG_ERROR.AddPar(wfExecution.ResultMessage));

            Result.CustomerData = new CustomerResult()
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
                SubjectLegalTypeID = _spidBl.ConvertToSubjectLegalType(Parameter.CustomerData.CustomerType)
            };

            Result.NewCustomerCreated = true;
            Result.NewLoginCreated = true;
        }

        /// <summary>
        /// Convert SubjectLegalType From ReadModel To DTO
        /// </summary>
        /// <returns></returns>
        private SubjectLegalType MappingGetSubjectLegalType()
        {
            switch (_spidBl.ConvertToSubjectLegalType(Parameter.CustomerData.CustomerType))
            {
                case Business.ReadModel.Enums.SubjectLegalType.Individual: return SubjectLegalType.Individual;
                case Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness: return SubjectLegalType.IndividualBusiness;
                case Business.ReadModel.Enums.SubjectLegalType.Freelance: return SubjectLegalType.Freelance;
                case Business.ReadModel.Enums.SubjectLegalType.Company_Business: return SubjectLegalType.Company_Business;
                default: throw new WorkflowOperationException(MessageCodesESecurity.ERR_ORDER_INVALID_ANAGRAPHIC.AddPar(Parameter.CustomerData.CustomerType));
            }
        }

        private void AddInformation(SeverityType typeSeverity, Exception ex, string extraMessage)
        {
            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            var appender = new StringBuilder(Result.Message);

            if (!string.IsNullOrWhiteSpace(extraMessage))
                appender.Append(extraMessage);

            if (ex != null)
            {
                if (ex.Message != null && !string.IsNullOrWhiteSpace(ex.Message))
                {
                    appender.Append(" Message: ");
                    appender.Append(ex.Message);
                }
                if (ex.StackTrace != null && !string.IsNullOrWhiteSpace(ex.StackTrace))
                {
                    appender.Append(" StackTrace: ");
                    appender.Append(ex.StackTrace);
                }
            }

            Result.Message = appender.ToString();

        }

    }
}
