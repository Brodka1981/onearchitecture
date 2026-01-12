using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences;
using System;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPUpdateFlexibleContractStatus :
        OperationBase<DTO.UpdateFlexibleContractStatus, RM.UpdateFlexibleContractStatusResult, NullWorkflowOperationValidator<DTO.UpdateFlexibleContractStatus>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateFlexibleContractStatus(DTO.UpdateFlexibleContractStatus parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new RM.UpdateFlexibleContractStatusResult() { Success = true };
            try
            {
                using (var wsAdminMasterClient = new ServiceManager().GetWsAdminMasterClient())
                {
                    var modelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                    var action = (DTO.FlexibleContractActions)Enum.Parse(typeof(DTO.FlexibleContractActions), Parameter.Action);

                    switch (action)
                    {
                        case DTO.FlexibleContractActions.Activate:
                            var setBillingDayHourResult = wsAdminMasterClient.SetCommercialUserSettings(new ServiceReferences.WsAdminMaster.SetCommercialUserSettingsRequest
                            {
                                UserId = Parameter.UserID,
                                SettingsAction = ServiceReferences.WsAdminMaster.SettingsAction.SetBillingDayHour,
                                BillingDay = Parameter.BillingDay.Value,
                                BillingHour = Parameter.BillingHour.Value,
                                EffectiveFromNow = Parameter.EffectiveFromNow.GetValueOrDefault()
                            });
                            if (!setBillingDayHourResult.Success)
                                throw new Exception(setBillingDayHourResult.ResultMessage);

                            Result.FlexibleContractId = modelInterface.UpdateFlexibleContractStatus(Parameter.UserID, (int)FlexibleContractStatus.Activated, Parameter.Reason);
                            
                            var model = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                            var contract = model.GetFlexibleContractById(Result.FlexibleContractId.Value);
                            var initialPars = JsonSerializer.StringToObject<RM.FlexibleContractInitialParameters>(contract.InitialParameters);
                            var activationDate = new DateTime();
                            if (Parameter.BillingDate.HasValue)
                            {
                                activationDate = new DateTime(Parameter.BillingDate.Value.Year, Parameter.BillingDate.Value.Month, Parameter.BillingDate.Value.Day, Parameter.BillingDate.Value.Hour, 0, 0);
                            }
                            else
                            {
                                activationDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, Parameter.BillingDay.Value, Parameter.BillingHour.Value, 0, 0);
                            }
                            modelInterface.UpdateFlexibleContractDates(Result.FlexibleContractId.Value, activationDate, !initialPars.SysINTCallback.GetValueOrDefault());

                            Result.NewStatusId = (int)FlexibleContractStatus.Activated;

                            SysINTCallback(Result.FlexibleContractId, true);
                            break;

                        case DTO.FlexibleContractActions.BeginSetup:
                            var commUserResult = wsAdminMasterClient.GetCommercialUserSettings(new ServiceReferences.WsAdminMaster.GetCommercialUserSettingsRequest { UserId = Parameter.UserID });
                            if (!commUserResult.Success)
                                throw new Exception(commUserResult.ResultMessage);

                            if (!commUserResult.Value.SetupOn && commUserResult.Value.CanBeginSetup)
                            {
                                var beginSetupResult = wsAdminMasterClient.SetCommercialUserSettings(new ServiceReferences.WsAdminMaster.SetCommercialUserSettingsRequest
                                {
                                    UserId = Parameter.UserID,
                                    SettingsAction = ServiceReferences.WsAdminMaster.SettingsAction.BeginSetup
                                });
                                if (!beginSetupResult.Success)
                                    throw new Exception(beginSetupResult.ResultMessage);

                                Result.FlexibleContractId = modelInterface.UpdateFlexibleContractStatus(Parameter.UserID, (int)FlexibleContractStatus.Activating, Parameter.Reason);
                                Result.NewStatusId = (int)FlexibleContractStatus.Activating;
                            }

                            break;

                        case DTO.FlexibleContractActions.Delete:
                            Result.FlexibleContractId = modelInterface.UpdateFlexibleContractStatus(Parameter.UserID, (int)FlexibleContractStatus.Deleted, Parameter.Reason);
                            Result.NewStatusId = (int)FlexibleContractStatus.Deleted;

                            SysINTCallback(Result.FlexibleContractId, false);
                            break;
                    }
                }
            }
            catch
            {
                Result.Success = false;
                throw;
            }
        }

        private void SysINTCallback(int? flexibleContractId, bool success)
        {
            if (!flexibleContractId.HasValue) return;

            var model = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var custModel = new TECHNO_CUST_ReadModelInterface(UserContext);

            var contract = model.GetFlexibleContractById(flexibleContractId.Value);
            var initialPars = JsonSerializer.StringToObject<RM.FlexibleContractInitialParameters>(contract.InitialParameters);

            if (initialPars.SysINTCallback.GetValueOrDefault())
            {
                var cloudComp = model.GetCloudComputingByServiceID(contract.IDCloudComputing);
                var login = custModel.GetLoginByLoginId(cloudComp.IDLogin);

                using (var client = new ServiceManager().GetWsAdminService())
                {
                    var userResult = client.GetUserById(Parameter.UserID);
                    if (!userResult.Success)
                        throw new Exception(userResult.ResultMessage);


                    var error = new RM.SysIntError { code = "0" };
                    if (!success)
                    {
                        error.code = ((int)System.Net.HttpStatusCode.InternalServerError).ToString();
                        error.description = "Flexible contract deleted";
                    }

                    var callback = new RM.SysIntDTO
                    {
                        @ref = new RM.SysIntRef { id = Result.FlexibleContractId?.ToString() },
                        login = login.Login,
                        aru = userResult.Value.Username,
                        registryId = login.IDAnagrafica?.ToString(),
                        xCorrelationId = initialPars.xCorrelationId,
                        contractCode = contract.ContractCode,
                        contractVersion = initialPars.ContractVersion,
                        validFrom = contract.EffectiveDate,
                        //validTo = contract.ExpirationDate,
                        error = error
                    };

                    ExecuteWorkflowAsync("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFSysIntCallback", callback);
                }
            }
        }

        public override void Reverse()
        { }
    }
}
