using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Configuration;
using System.Linq;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using WsAdmin = Aruba.ServiceReferences.WsAdminService;

namespace Aruba.Workflow.Operator
{
    public class OPMigrateContract : OperationBase<DTO.MigrateCommercialContractRequest, ReadModel.CommercialContract, MigrateContractValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMigrateContract(DTO.MigrateCommercialContractRequest parameter) : base(parameter)
        {
        }

        private const string CloudComputingServiceTabName = "CloudComputing";
        private const string CloudComputingMigrationNoteTemplate = "Account migrato dalla login {0}";
        private static readonly DateTime CustomerDetailsEmptyBirthDate = new DateTime(1900, 1, 1);

        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private AttachmentHelper ccAttachmentHelper;
        private CommercialContractHelpers ccHelper;
        private ServiceManager serviceManager;

        public override void Run()
        {
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            ccAttachmentHelper = new AttachmentHelper(technoCommReadModelInterface, technoCommModelInterface);
            ccHelper = new CommercialContractHelpers();
            serviceManager = new ServiceManager();

            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

           

            try
            {
                ReadModel.CommercialContractBasicInfo contractInfo = technoCommReadModelInterface.GetCommercialContractBasicInfo(Parameter.ContractCode);
                ReadModel.CommercialContract contractData = technoCommReadModelInterface.GetCommercialContract(contractInfo.ContractId);

                ReadModel.LoginInfo oldCustomerLoginInfo = technoCustReadModelInterface.GetLoginByLoginId(contractData.LoginId);
                ReadModel.LoginInfo newCustomerLoginInfo = technoCustReadModelInterface.GetLoginByLoginId(contractData.MigratedLoginId.Value);

                CustomerData newCustomerData = GetCustomerData(newCustomerLoginInfo);

                using (var transaction = new TransactionScope())
                {
                    var newContractId= MigrateContract(contractData, Parameter.ExpirationDate,Parameter.MigrateWithAutoRenew);

                    if (contractData.MigratedCloudComputingId.HasValue)
                    {
                        int cloudComputingToMigrate = contractData.MigratedCloudComputingId.Value;
                        ReadModel.CommercialContractCloudComputing newCustomerCloudComputing = technoCommReadModelInterface.GetCommercialContractActiveCloudComputing(newCustomerLoginInfo.IDLogin);

                        bool isCloudAccountMigrated = newCustomerCloudComputing != null && newCustomerCloudComputing.IDCloudComputing == cloudComputingToMigrate;

                        if (!isCloudAccountMigrated)
                        {
                            MigrateCloudAccount(oldCustomerLoginInfo, newCustomerData);
                        }
                    }
                    Result = new ReadModel.CommercialContract { ContractId = newContractId, ContractVersionId = 1 };
                    transaction.Complete();
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_MIGRATIONEXCEPTION, ex))
                {
                    SystemException = ex
                };
            }
        }

        private int MigrateContract(ReadModel.CommercialContract contract, DateTime? expirationDate, bool isAutoRenew)
        {
            DateTime currentExpirationDate = contract.ContractExpirationDate.Value.Date;
            DateTime billingCycleEnd = contract.NextRenewServiceDate.Value.Date;
            DateTime migrationDate = contract.MigrationDate.Value.Date;
            DateTime newNextRenewServiceDate = migrationDate;
            bool contractisAutoRenew = contract.IsAutoRenew.GetValueOrDefault(false);

            int newDuration= isAutoRenew
                ? contract.RenewDurationMonth.Value
                : currentExpirationDate.Month - migrationDate.Month + 12 * (currentExpirationDate.Year - migrationDate.Year);
            int oldDuration = isAutoRenew
                ? contract.RenewDurationMonth.Value
                : currentExpirationDate.Month - billingCycleEnd.Month + 12 * (currentExpirationDate.Year - billingCycleEnd.Year);

            int contractDuration = contract.ContractDurationMonth.GetValueOrDefault(0);
            if(!isAutoRenew && contractisAutoRenew && newDuration< contract.BillingMonthlyFrequency.Value)
            {
                newDuration = contractDuration;
            }
            string newContractCode = contract.MigratedContractCode;
            int newCustomerLoginId = contract.MigratedLoginId.Value;
            DateTime oldContractDate = DateTime.Now.Date;
            DateTime oldEffectiveDate = billingCycleEnd;
            DateTime newContractDate = DateTime.Now.Date;
            DateTime newEffectiveDate = migrationDate;
            DateTime newExpirationDate = expirationDate == null ? ccHelper.GetContractExpirationDate(newEffectiveDate, newDuration, contract.BillingMonthlyFrequency.Value,contract.IsFlexible, null).Date : (DateTime) expirationDate;
            DateTime oldExpirationDate = ccHelper.GetContractExpirationDate(oldEffectiveDate, oldDuration, contract.BillingMonthlyFrequency.Value, contract.IsFlexible, null).Date;


            int newContractId = technoCommModelInterface.MigrateCommercialContract(contract.ContractId, newContractCode, newContractDate, newDuration, newEffectiveDate, newExpirationDate, newNextRenewServiceDate, newCustomerLoginId,
            UserContext.UserName, DateTime.UtcNow);

            //int newContractId = technoCommModelInterface.MigrateCommercialContract(contract.ContractId, newContractCode, oldContractDate, oldDuration, newEffectiveDate, oldExpirationDate, newCustomerLoginId,
             //   UserContext.UserName, DateTime.UtcNow);

            ccAttachmentHelper.Copy(contract.ContractId, newContractId, contract.MigratedContractCode);

            technoCommModelInterface.SetCommercialContractServicesOwner(newContractId, newCustomerLoginId);

            return newContractId;
        }

        private void MigrateCloudAccount(ReadModel.LoginInfo customerLoginInfo, CustomerData newCustomerData)
        {
            ReadModel.CommercialContractCloudComputing cloudComputingData = technoCommReadModelInterface.GetCommercialContractActiveCloudComputing(customerLoginInfo.IDLogin);

            ChangeCloudComputingOwner(cloudComputingData.IDCloudComputing, newCustomerData);
            technoCommModelInterface.InsertNote(cloudComputingData.IDCloudComputing, CloudComputingServiceTabName, string.Format(CloudComputingMigrationNoteTemplate, customerLoginInfo.Login), "aruba\\onearchitecture");

            ChangeCloudAccountOwner(cloudComputingData.UserID.Value, newCustomerData);
        }

        private void ChangeCloudComputingOwner(int cloudComputingId, CustomerData newCustomerData)
        {
            ReadModel.ServiceOwnerData oldOwnerData = technoCommReadModelInterface.GetOwnerData(cloudComputingId, CloudComputingServiceTabName);
            ReadModel.ServiceBillingData oldBillingData = technoCommReadModelInterface.GetBillingData(cloudComputingId, CloudComputingServiceTabName);

            DTO.TransationResult newOwnerDataResult = technoCommModelInterface.InsertServiceOwnerData(newCustomerData.ServiceOwnerData);
            if (!string.IsNullOrWhiteSpace(newOwnerDataResult.DescErrore))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDCOMPUTINGSERVICEDATA.AddPar("owner", newOwnerDataResult.DescErrore));
            }

            DTO.TransationResult newBillingDataResult = technoCommModelInterface.InsertServiceBillingData(newCustomerData.ServiceBillingData);
            if (!string.IsNullOrWhiteSpace(newBillingDataResult.DescErrore))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDCOMPUTINGSERVICEDATA.AddPar("billing", newBillingDataResult.DescErrore));
            }

            var oldCorrelationData = new DTO.CorrelationServiceData
            {
                ServiceTabName = CloudComputingServiceTabName,
                ServiceTabId = cloudComputingId,
                ServiceOwnerDataId = oldOwnerData.OwnerDataId,
                ServiceBillingDataId = oldBillingData.BillingDataId
            };

            var newCorrelationData = new DTO.CorrelationServiceData
            {
                ServiceTabName = CloudComputingServiceTabName,
                ServiceTabId = cloudComputingId,
                ServiceOwnerDataId = newOwnerDataResult.ReturnValue,
                ServiceBillingDataId = newBillingDataResult.ReturnValue
            };

            DTO.TransationResult newCorrelationDataResult = technoCommModelInterface.UpdateCorrelationServiceData(oldCorrelationData, newCorrelationData, ContextUserName, ClientIP);
            if (!string.IsNullOrWhiteSpace(newCorrelationDataResult.DescErrore))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDCOMPUTINGSERVICEDATA.AddPar("correlation", newCorrelationDataResult.DescErrore));
            }

            technoCommModelInterface.SetCommercialContractCloudComputingOwner(cloudComputingId, newCustomerData.LoginId);
        }

        private void ChangeCloudAccountOwner(int cloudUserId, CustomerData newCustomerData)
        {
            UpdateCloudUserLogin(cloudUserId, newCustomerData.Login);

            ClearCloudUserContacts(cloudUserId);

            if (!string.IsNullOrWhiteSpace(newCustomerData.ContactEmail))
            {
                InsertCloudUserContact(new WsAdmin.UserNewContact
                {
                    ContactType = WsAdmin.AdminContactType.Email,
                    UserID = cloudUserId,
                    Value = newCustomerData.ContactEmail
                });
            }

            if (!string.IsNullOrWhiteSpace(newCustomerData.ContactPhoneNumber))
            {
                InsertCloudUserContact(new WsAdmin.UserNewContact
                {
                    ContactType = WsAdmin.AdminContactType.MobileNumber,
                    UserID = cloudUserId,
                    Value = newCustomerData.ContactPhoneNumber
                });
            }
        }

        private CustomerData GetCustomerData(ReadModel.LoginInfo customerLoginInfo)
        {
            var custInterface = new CUST_ReadModelInterface(UserContext);

            string italianMobilePhonePrefix = ConfigurationManager.AppSettings["ItalianMobilePhonePrefix"];

            ReadModel.AnagraficaExtended customerData = custInterface.GetAnagraficaExtendedByIDAnagrafica(customerLoginInfo.IDAnagrafica.Value);
            ReadModel.Anagrafica customerInfo = customerData.Anagrafica;
            ReadModel.AnagraficaDatiAggiuntivi customerDetails = customerData.DatiAggiuntivi ?? new ReadModel.AnagraficaDatiAggiuntivi();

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
                    BusinessName = (customerInfo.IDTipoUtenteAnagrafica == (int)ReadModel.Enums.SubjectLegalType.Company_Business || customerInfo.IDTipoUtenteAnagrafica == (int)ReadModel.Enums.SubjectLegalType.IndividualBusiness || customerInfo.IDTipoUtenteAnagrafica == null) ? customerInfo.CognomeRs : null,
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

        private void UpdateCloudUserLogin(int cloudUserId, string login)
        {
            WsAdmin.WsAdminClient wsAdminService = serviceManager.GetWsAdminService();

            var userData = new WsAdmin.UserData()
            {
                Language = null,
                OtpActive = null,
                OverdraftLimit = null,
                PriceListId = null,
                ThresholdCredit = null,
                UserExternalId = login,
                UserId = cloudUserId,
                UserSettingsList = null
            };

            WsAdmin.WsResultOfUser result;
            try
            {
                result = wsAdminService.UpdateUser(userData);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDCLIENTEXCEPTION.AddPar("WsAdmin/UpdateUser", ExceptionHelper.GetMessage(ex)))
                {
                    SystemException = ex
                };
            }

            if (!result.Success)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDSERVICEEXCEPTION.AddPar("WsAdmin/UpdateUser", result.ResultCode, result.ResultMessage));
            }
        }

        private void ReplaceCloudUserContacts(int cloudUserId, string email, string phoneNumber)
        {
            ClearCloudUserContacts(cloudUserId);

            if (!string.IsNullOrWhiteSpace(email))
            {
                InsertCloudUserContact(new WsAdmin.UserNewContact
                {
                    ContactType = WsAdmin.AdminContactType.Email,
                    UserID = cloudUserId,
                    Value = email
                });
            }

            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                InsertCloudUserContact(new WsAdmin.UserNewContact
                {
                    ContactType = WsAdmin.AdminContactType.MobileNumber,
                    UserID = cloudUserId,
                    Value = phoneNumber
                });
            }
        }

        private void InsertCloudUserContact(WsAdmin.UserNewContact contact)
        {
            WsAdmin.WsAdminClient service = serviceManager.GetWsAdminService();

            WsAdmin.WsResultOfUserContact result;
            try
            {
                result = service.InsertUserContact(contact);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDCLIENTEXCEPTION.AddPar("WsAdmin/InsertUserContact", ExceptionHelper.GetMessage(ex)))
                {
                    SystemException = ex
                };
            }

            if (!result.Success)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDSERVICEEXCEPTION.AddPar("WsAdmin/InsertUserContact", result.ResultCode, result.ResultMessage));
            }
        }

        private void ClearCloudUserContacts(int cloudUserId)
        {
            WsAdmin.WsAdminClient service = serviceManager.GetWsAdminService();

            WsAdmin.WsResultOfArrayOfUserContact getContactsResult;
            try
            {
                getContactsResult = service.GetUserContacts(cloudUserId);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDCLIENTEXCEPTION.AddPar("WsAdmin/GetUserContacts", ExceptionHelper.GetMessage(ex)))
                {
                    SystemException = ex
                };
            }

            if (!getContactsResult.Success)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDSERVICEEXCEPTION.AddPar("WsAdmin/GetUserContacts", getContactsResult.ResultCode, getContactsResult.ResultMessage));
            }

            int[] userContacts = getContactsResult.Value.Select(userContact => userContact.UserContactID).ToArray();

            WsAdmin.WsResultOfboolean deleteContactsResult;
            try
            {
                deleteContactsResult = service.DeleteUserContacts(userContacts);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDCLIENTEXCEPTION.AddPar("WsAdmin/DeleteUserContacts", ExceptionHelper.GetMessage(ex)))
                {
                    SystemException = ex
                };
            }

            if (!deleteContactsResult.Success)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDSERVICEEXCEPTION.AddPar("WsAdmin/DeleteUserContacts", deleteContactsResult.ResultCode, deleteContactsResult.ResultMessage));
            }
        }

        public override void Reverse()
        {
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
    }
}