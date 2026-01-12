using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Configuration;
using System.Linq;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    public class OP01_TakeOver_FlexibleContractTakeOver : OperationBase<DTO.SetFlexibleContractRequest, RM.SetFlexibleContractResult,
            NullWorkflowOperationValidator<DTO.SetFlexibleContractRequest>>
    {

        private readonly string SYSINT_CALLBACK_WF_CLASS_ASSEMBLY = "Aruba.Workflow.Cloud";
        private readonly string SYSINT_CALLBACK_WF_CLASS_NAME = "Aruba.Workflow.Cloud.WFSysIntCallback";

        readonly string ApplicationName = ConfigurationManager.AppSettings["FlexibleContracts.SysInt.AppName"];
        
        private static readonly DateTime CustomerDetailsEmptyBirthDate = new DateTime(1900, 1, 1);

        private static string CloudComputingServiceTabName = ConfigurationManager.AppSettings["Cloud.TableNameLink"];

        private const string Operation = "CloudSysINT/take-over";
        
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }


        bool SendSuccessCallback;
        int? newFlexibleContractID;
        ServiceReferences.ServiceManager ServiceManager;
        TECHNO_CLOUD_ModelInterface TechnoCloudMI;
        TECHNO_CLOUD_ReadModelInterface TechnoCloudRMI;
        TECHNO_COMM_ReadModelInterface TechnoCommReadModelInterface;
        TECHNO_CUST_ReadModelInterface TechnoCustRMI;

        public OP01_TakeOver_FlexibleContractTakeOver(DTO.SetFlexibleContractRequest parameter)
            : base(parameter)
        { }

        public override void Run()
        {
            try
            {
                SendSuccessCallback = true;
                Result = new RM.SetFlexibleContractResult();
                TechnoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext);
                TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                TechnoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                TechnoCustRMI = new TECHNO_CUST_ReadModelInterface(UserContext);


                /* viene verificato che la login che subentra (businessPartner.ref.commercialContract.login)
                 * non sia associata a nessun CloudComputing attivo
                 */
                int? loginId = TechnoCustRMI.GetIDLoginByLogin(Parameter.businessPartner.@ref.commercialContract.login);
                RM.LoginInfo loginRecord = TechnoCustRMI.GetLoginByLoginId(loginId.Value);

                var cc = TechnoCloudRMI.GetCloudComputingByIdLogin(loginId.Value).Where(x => x.DeactivationDate == null).FirstOrDefault();
                //se CloudComputing esiste ed è attivo mando callback di errore
                if (cc != null)
                {
                    throw new Exception("CloudComputing presente e attivo per la login passata");
                }

                var aruCC = TechnoCloudRMI.GetLastClodComputingByUserName(Parameter.businessPartner.@ref.commercialContract.aru);

                //viene recuperato dalla CloudComputing_FlexibleContracts il contratto associato all'aru passato in input
                var contract = TechnoCloudRMI.GetFlexibleContractByUserName(Parameter.businessPartner.@ref.commercialContract.aru);


                CustomerData newCustomerData = GetCustomerData(loginRecord);
                RM.ServiceOwnerData oldOwnerData = TechnoCommReadModelInterface.GetOwnerData(aruCC.IDCloudComputing, CloudComputingServiceTabName);
                RM.ServiceBillingData oldBillingData = TechnoCommReadModelInterface.GetBillingData(aruCC.IDCloudComputing, CloudComputingServiceTabName);

                using (var transaction = new TransactionScope())
                {

                    //se non esiste oppure esiste ed è stato cancellato
                    if (contract == null || (contract.StatusID == (int)CloudComputingStatusFlexible.Deleted && contract.DeletedOnUtc != null))
                    {
                        //viene creato un nuovo contratto in stato Activating
                        SendSuccessCallback = false; //NON viene mandata la callback che sarà inviata a seguito dell'attivazione
                        newFlexibleContractID = TechnoCloudMI.CreateFlexibleContract(
                                aruCC.IDCloudComputing,
                                Parameter.pricing.rates.ParsePeriod(),
                                ApplicationName,
                                ApplicationName,
                                JsonSerializer.ObjectToString(new RM.FlexibleContractInitialParameters
                                {
                                    PaymentTypeID = int.Parse(Parameter.pricing.paymentTerms),
                                    Overdraft = Parameter.pricing.commitment * 10,
                                    SysINTCallback = true,
                                    xCorrelationId = Parameter.xCorrelationId,
                                    ContractVersion = Parameter.contractVersion
                                }),
                                Parameter.contractCode,
                                null,
                                Parameter.monthsContractDuration,
                                Parameter.hideContractInCustomerArea);

                        TechnoCloudMI.UpdateFlexibleContractCommitment(newFlexibleContractID.Value,
                            Parameter.pricing?.commitment,
                            ApplicationName,
                            Parameter.contractCode,
                            null,
                            Parameter.pricing?.rates?.ParsePeriod(),
                            Parameter.pricing?.commitment > 0,
                            Parameter.hideContractInCustomerArea);

                        TechnoCloudMI.UpdateCloudComputing(aruCC.IDCloudComputing, int.Parse(Parameter.pricing.paymentTerms));
                        TechnoCloudMI.SetCloudServiceStatus(aruCC.IDCloudComputing, (int)RM.Enums.CloudServiceState.Active, null, null, null);
                    }
                    //se esiste ed è in stato Activated
                    else if (contract.StatusID == (int)CloudComputingStatusFlexible.Activated && contract.DeletedOnUtc == null)
                    {
                        newFlexibleContractID = TechnoCloudMI.TakeOverFlexibleContract(contract.FlexibleContractID, ApplicationName, Parameter.contractCode,
                        Parameter.startsOn.Value, Parameter.expiresOn.Value, Parameter.monthsContractDuration.Value);
                    }
                    //se esiste ed è in uno stato diverso da Deleted e Activated mando callback di errore
                    else
                    {
                        throw new Exception("Contratto oggetto di subentro in uno stato diverso da Activated o Deleted");
                    }


                    DTO.TransationResult newOwnerDataResult = TechnoCloudMI.InsertServiceOwnerData(newCustomerData.ServiceOwnerData);
                    if (!string.IsNullOrWhiteSpace(newOwnerDataResult.DescErrore))
                    {
                        throw new Exception(newOwnerDataResult.DescErrore);
                    }

                    DTO.TransationResult newBillingDataResult = TechnoCloudMI.InsertServiceBillingData(newCustomerData.ServiceBillingData);
                    if (!string.IsNullOrWhiteSpace(newOwnerDataResult.DescErrore))
                    {
                        throw new Exception(newBillingDataResult.DescErrore);
                    }

                    var oldCorrelationData = new DTO.CorrelationServiceData
                    {
                        ServiceTabName = CloudComputingServiceTabName,
                        ServiceTabId = aruCC.IDCloudComputing,
                        ServiceOwnerDataId = oldOwnerData.OwnerDataId,
                        ServiceBillingDataId = oldBillingData.BillingDataId
                    };

                    var newCorrelationData = new DTO.CorrelationServiceData
                    {
                        ServiceTabName = CloudComputingServiceTabName,
                        ServiceTabId = aruCC.IDCloudComputing,
                        ServiceOwnerDataId = newOwnerDataResult.ReturnValue,
                        ServiceBillingDataId = newBillingDataResult.ReturnValue
                    };

                    DTO.TransationResult newCorrelationDataResult = TechnoCloudMI.UpdateCorrelationServiceData(oldCorrelationData, newCorrelationData, ContextUserName, ClientIP);
                    if (!string.IsNullOrWhiteSpace(newCorrelationDataResult.DescErrore))
                    {
                        throw new Exception(newCorrelationDataResult.DescErrore);
                    }

                    TechnoCloudMI.UpdateCloudComputingLogin(Parameter.businessPartner.@ref.commercialContract.login, Parameter.businessPartner.@ref.commercialContract.aru);


                    ServiceManager = new ServiceReferences.ServiceManager();
                    using (var wsAdmin = ServiceManager.GetWsAdminService())
                    {
                        var getUserResult = wsAdmin.GetUserByUserName(Parameter.businessPartner.@ref.commercialContract.aru);
                        if (!getUserResult.Success)
                        {
                            throw new Exception(getUserResult.ResultMessage);
                        }

                        //aggiornamento dell'Account, ovvero associare all'AccountID relativo all'ARU (Users.CreditAccountID) il nuovo AccountExternalID
                        var updateUserResult = wsAdmin.UpdateUser(new ServiceReferences.WsAdminService.UserData
                        {
                            UserExternalId = getUserResult.Value.UserExternalId,
                            UserId = getUserResult.Value.UserId,
                            PriceListId = GetPricelistId(wsAdmin, getUserResult.Value.CompanyId)
                        });
                        if (!updateUserResult.Success)
                        {
                            throw new Exception(updateUserResult.ResultMessage);
                        }
                    }

                    transaction.Complete();
                }

                try
                {
                    TechnoCloudMI.InsertNote(aruCC.IDCloudComputing, CloudComputingServiceTabName, $"Account migrato dalla login {loginRecord.Login}", Operation);
                }
                catch
                {
                    //se fallisce la InsertNote non importa
                }
            }
            catch (Exception ex)
            {
                if (!CanRetry || CurrentAttemp == MaxAttemps)
                {
                    SendCallback(
                        new RM.SysIntError
                        {
                            code = ((int)System.Net.HttpStatusCode.InternalServerError).ToString(),
                            description = ex.Message
                        });
                }
                throw;
            }

            if (SendSuccessCallback)
            {
                SendCallback(
                new RM.SysIntError
                {
                    code = "0",
                    description = null
                });
            }

        }

        private int? GetPricelistId(ServiceReferences.WsAdminService.WsAdminClient wsAdmin, int companyId)
        {
            
            var technoCloudRM = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            if (Parameter.priceListType != null)
            {
                var priceListType = technoCloudRM.GetPricelistTypeBySAPCode(Parameter.priceListType);
                if (priceListType != null)
                {
                    var companyPriceList = wsAdmin.GetCompanyRelatedPricelist(ServiceReferences.WsAdminService.AdminCompanyPriceListRelationType.UserDefaultPriceList,
                        ServiceReferences.WsAdminService.AdminPriceListStatus.Active,
                        null,
                        companyId);

                    return companyPriceList?.Value?.FirstOrDefault(cpl => cpl.PriceListName == priceListType.PricelistName)?.PriceListId;
                }
            }
            
            return null;
        }

        private void SendCallback(RM.SysIntError error)
        {
            Result.SysIntCallback = new RM.SysIntDTO
            {
                @ref = new RM.SysIntRef { id = newFlexibleContractID?.ToString() },
                login = Parameter.businessPartner.@ref.commercialContract.login,
                aru = Parameter.businessPartner.@ref.commercialContract.aru,
                registryId = Parameter.businessPartner.@ref.commercialContract.id,
                xCorrelationId = Parameter.xCorrelationId,
                contractCode = Parameter.contractCode,
                contractVersion = Parameter.contractVersion,
                validFrom = Parameter.startsOn,
                validTo = Parameter.expiresOn,
                error = error
            };

            ExecuteWorkflowAsync(SYSINT_CALLBACK_WF_CLASS_ASSEMBLY, SYSINT_CALLBACK_WF_CLASS_NAME, Result.SysIntCallback);
        }

        private CustomerData GetCustomerData(RM.LoginInfo customerLoginInfo)
        {
            var custInterface = new CUST_ReadModelInterface(UserContext);

            string italianMobilePhonePrefix = ConfigurationManager.AppSettings["ItalianMobilePhonePrefix"];

            RM.AnagraficaExtended customerData = custInterface.GetAnagraficaExtendedByIDAnagrafica(customerLoginInfo.IDAnagrafica.Value);
            RM.Anagrafica customerInfo = customerData.Anagrafica;
            RM.AnagraficaDatiAggiuntivi customerDetails = customerData.DatiAggiuntivi ?? new RM.AnagraficaDatiAggiuntivi();

            string contactPhoneNumber = null;
            if (!string.IsNullOrWhiteSpace(customerInfo.Cell))
            {
                contactPhoneNumber = customerInfo.Cell;
            }
            else if (!string.IsNullOrWhiteSpace(customerInfo.Telefono) && customerInfo.Telefono.StartsWith(italianMobilePhonePrefix))
            {
                contactPhoneNumber = customerInfo.Telefono;
            }

            return new CustomerData
            {
                LoginId = customerLoginInfo.IDLogin,
                Login = customerLoginInfo.Login,
                ContactEmail = customerInfo.Email,
                ContactPhoneNumber = contactPhoneNumber,
                ServiceOwnerData = new DTO.ServiceOwnerData
                {
                    Address = customerInfo.Indirizzo,
                    City = customerInfo.Comune,
                    Country = customerInfo.Stato,
                    CustomerId = customerInfo.IDAnagrafica,
                    DocumentNumber = customerInfo.NumeroDocumento,
                    Email = customerInfo.Email,
                    FaxNumber = customerInfo.Fax,
                    FiscalCode = customerInfo.CodiceFiscale,
                    Name = customerInfo.Nome,
                    Surname = customerInfo.CognomeRs,
                    PhoneNumber = customerInfo.Telefono,
                    Province = customerInfo.Provincia,
                    VatNumber = customerInfo.PartitaIva,
                    ZipCode = customerInfo.Cap,
                    BirthCity = customerDetails.ComuneNascita,
                    BirthCountry = customerDetails.StatoNascita,
                    BirthDate = NormalizeCustomerBirthDate(customerDetails.DataNascita.Date),
                    BirthProvince = customerDetails.ProvinciaNascita,
                    BusinessName = (customerInfo.IDTipoUtenteAnagrafica == (int)Business.ReadModel.Enums.SubjectLegalType.Company_Business || customerInfo.IDTipoUtenteAnagrafica == (int)Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness || customerInfo.IDTipoUtenteAnagrafica == null) ? customerInfo.CognomeRs : null,
                    CompanyRif = null,
                    Gender = customerDetails.Sesso.ToString(),
                    MobilePhoneNumber = customerInfo.Cell,
                    Nationality = customerInfo.Stato,
                    VatNumberRif = null,
                    UserTypeIdIn = customerInfo.IDTipoUtenteAnagrafica ?? 0,
                    DateValidatedDoc = null,
                    FlagValidatedDoc = false
                },
                ServiceBillingData = new DTO.ServiceBillingData
                {
                    Address = customerInfo.Indirizzo,
                    City = customerInfo.Comune,
                    Country = customerInfo.Stato,
                    CustomerId = customerInfo.IDAnagrafica,
                    DocumentNumber = customerInfo.NumeroDocumento,
                    Email = customerInfo.Email,
                    FaxNumber = customerInfo.Fax,
                    FiscalCode = customerInfo.CodiceFiscale,
                    Name = customerInfo.Nome,
                    Surname = customerInfo.CognomeRs,
                    PhoneNumber = customerInfo.Telefono,
                    Province = customerInfo.Provincia,
                    VatNumber = customerInfo.PartitaIva,
                    ZipCode = customerInfo.Cap,
                    UserTypeIdIn = customerInfo.IDTipoUtenteAnagrafica ?? 0
                }
            };
        }

        private static DateTime? NormalizeCustomerBirthDate(DateTime birthDate)
        {
            return birthDate >= System.Data.SqlTypes.SqlDateTime.MinValue.Value // some customers don't have customer details, so birth date is initialized with default value
                    && birthDate != CustomerDetailsEmptyBirthDate // not specified birth dates are stored as 1900-01-01 in Anagrafica table...
                ? birthDate
                : (DateTime?)null;
        }

        class CustomerData
        {
            public int LoginId { get; set; }
            public string Login { get; set; }
            public string ContactEmail { get; set; }
            public string ContactPhoneNumber { get; set; }
            public DTO.ServiceOwnerData ServiceOwnerData { get; set; }
            public DTO.ServiceBillingData ServiceBillingData { get; set; }
        }

        public override void Reverse()
        { }

    }
}
