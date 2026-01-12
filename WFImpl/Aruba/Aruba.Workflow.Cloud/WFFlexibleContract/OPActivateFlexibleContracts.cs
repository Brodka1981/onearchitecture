using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using static Aruba.SafeOperationHelper;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPActivateFlexibleContracts :
        OperationBase<DTO.ActivateFlexibleContracts, RM.ActivateFlexibleContractsResult,
            NullWorkflowOperationValidator<DTO.ActivateFlexibleContracts>>
    {
        const string STATE_KEY = "ACTIVATE_FLEXIBLE_CONTRACT";
        const int DEFAULT_BATCH_SIZE = 10;
        const int THRESHOLD_CREDIT = 5;
        const string CURRENCY = "EUR";
        const string DEFAULT_LANGUAGE = "it";
        static readonly int? PROFILE_ID = null;

        TECHNO_CLOUD_ReadModelInterface TechnoCloudRMI;
        TECHNO_CLOUD_ModelInterface TechnoCloudMI;
        CUST_ReadModelInterface CustRMI;
        ServiceReferences.ServiceManager ServiceManager;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPActivateFlexibleContracts(DTO.ActivateFlexibleContracts parameter)
            : base(parameter)
        { }

        public override void Run()
        {
            Result = new RM.ActivateFlexibleContractsResult() { Success = true, ProcessedLogins = new List<string>() };
            
            var batchSize = Parameter.BatchSize ?? DEFAULT_BATCH_SIZE;
            var exceptions = new List<Exception>();

            ServiceManager = new ServiceReferences.ServiceManager();
            TechnoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext);
            TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            CustRMI = new CUST_ReadModelInterface(UserContext);

            using (var cloudState = CloudStateManager.BeginWork(STATE_KEY, ParentWorkflow?.Message?.MessageId, forceRun: false))
            {
                for (var page = 1; ; page++)
                {
                    var flexibleContracts = TechnoCloudRMI.GetActivatingFlexibleContracts(batchSize, page).Items;
                    if (!flexibleContracts.Any())
                        break;

                    foreach (var contract in flexibleContracts)
                    {
                        try
                        {
                            Result.ProcessedLogins.Add(contract.Login);

                            var initialParameters =
                                JsonSerializer.StringToObject<RM.FlexibleContractInitialParameters>(contract.InitialParameters);

                            if (initialParameters == null)
                                throw new Exception($"Invalid initial parameters: {contract.InitialParameters}");

                            if (!ExistsCloudUser(contract))
                            {
                                CreateNewCloudUserAndUpdateContract(contract);
                            }

                            if (initialParameters.Overdraft != null)
                            {
                                SetOverdraft(contract, initialParameters);
                            }

                            TechnoCloudMI.UpdateFlexibleContractActivationStatus(
                                contract.FlexibleContractID,
                                hasActivationError: false,
                                activationStatusID: (int)FlexibleContractActivationStatus.SetupCloudCompleted);
                        }
                        catch (Exception ex)
                        {
                            Safe(() =>
                            {
                                TechnoCloudMI.UpdateFlexibleContractActivationStatus(
                                    contract.FlexibleContractID,
                                    hasActivationError: true,
                                    lastMessage: ex.Message + " " + ex.StackTrace
                                );
                            });

                            exceptions.Add(ex);
                        }
                    }

                    //at the end of the batch..

                    cloudState.UpdateLastSyncDate(DateTime.UtcNow);
                }

                //at the end of all data..

                if (exceptions.Any())
                {
                    cloudState.SetError(new AggregateException(exceptions));
                }
            }
        }

        void SetOverdraft(RM.CloudFlexibleContract contract, RM.FlexibleContractInitialParameters initialParameters)
        {
            using (var wsAdmin = ServiceManager.GetWsAdminServiceByCompany(contract.ParentCompanyID ?? contract.CompanyID.Value))
            {
                var result = wsAdmin.UpdateOverdraftForUserId(contract.UserID.Value, initialParameters.Overdraft.Value);
                if (!result.Success)
                    throw new Exception($"Cannot set Overdraft value {initialParameters.Overdraft.ToString()} for user {contract.UserID.ToString()}:\r\nResultCode: {result.ResultCode}\r\nResultMessage: {result.ResultMessage}");
            }
        }

        bool ExistsCloudUser(RM.CloudFlexibleContract contract)
        {
            return contract.UserID != null && contract.UserID != 0;
        }

        void CreateNewCloudUserAndUpdateContract(RM.CloudFlexibleContract contract)
        {
            var createdUser =
                TechnoCloudMI.CreateCloudUser(
                    contract.Login,
                    THRESHOLD_CREDIT,
                    contract.Language?.ToLowerInvariant() ?? DEFAULT_LANGUAGE,
                    CURRENCY,
                    contract.CompanyID.Value,
                    PROFILE_ID);

            var customer = CustRMI.GetCustomer(contract.Login, null);
            var idAnagrafica = int.Parse(customer.CustomerCode);
            var anagraphicData = CustRMI.GetAnagraficaExtendedByIDAnagrafica(idAnagrafica);

            TechnoCloudMI.SaveUserContacts(createdUser.ID, CloudContactType.Email, anagraphicData.Anagrafica.Email, contract.CompanyID.Value);
            TechnoCloudMI.SaveUserContacts(createdUser.ID, CloudContactType.MobileNumber, anagraphicData.Anagrafica.Telefono, contract.CompanyID.Value);
            TechnoCloudMI.SetCloudServiceStatus(contract.IDCloudComputing, (int)CloudServiceState.Active, createdUser.ID, contract.CompanyID, createdUser.Username);
            contract.UserID = createdUser.ID;
        }

        public override void Reverse()
        { }
    }
}
