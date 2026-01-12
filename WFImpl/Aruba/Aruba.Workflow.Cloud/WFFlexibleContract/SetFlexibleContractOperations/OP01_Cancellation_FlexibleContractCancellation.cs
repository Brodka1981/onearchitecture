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
    public class OP01_Cancellation_FlexibleContractCancellation : OperationBase<DTO.SetFlexibleContractRequest, RM.SetFlexibleContractResult,
            NullWorkflowOperationValidator<DTO.SetFlexibleContractRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OP01_Cancellation_FlexibleContractCancellation(DTO.SetFlexibleContractRequest parameter)
            : base(parameter)
        {
        }

        public override void Run()
        {

            try
            {

                var TechnoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext);
                var TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                var flexibleContractId = int.Parse(Parameter.@ref.id);
                var flexibleContract = TechnoCloudRMI.GetFlexibleContractById(flexibleContractId);

                if (flexibleContract != null)
                {
                    var cc = TechnoCloudRMI.GetCloudComputingByServiceID(flexibleContract.IDCloudComputing);
                    using (var transation = new TransactionScope())
                    {
                        if (cc != null)
                        {
                            TechnoCloudMI.UpdateFlexibleContractStatus(
                                cc.UserID.GetValueOrDefault(),
                                (int)FlexibleContractStatus.Deleted,
                                reason: null,
                                operatorName: ConfigurationManager.AppSettings["FlexibleContracts.SysInt.AppName"]);
                        }
                        TechnoCloudMI.UpdateFlexibleContractDates(flexibleContractId, Parameter.startsOn, Parameter.expiresOn, Parameter.monthsContractDuration);
                        transation.Complete();
                    }
                }

                if (Result == null)
                    Result = new RM.SetFlexibleContractResult();

                Result.SysIntCallback = new RM.SysIntDTO
                {
                    @ref = new RM.SysIntRef { id = flexibleContractId.ToString() },
                    login = Parameter.businessPartner.@ref.commercialContract.login,
                    aru = Parameter.businessPartner.@ref.commercialContract.aru,
                    registryId = Parameter.businessPartner.@ref.commercialContract.id,
                    xCorrelationId = Parameter.xCorrelationId,
                    contractCode = Parameter.contractCode,
                    contractVersion = Parameter.contractVersion,
                    validFrom = Parameter.startsOn,
                    validTo = Parameter.expiresOn,
                    error = new RM.SysIntError
                    {
                        code = "0",
                        description = null
                    }
                };
                ExecuteWorkflowAsync("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFSysIntCallback", Result.SysIntCallback);
            }
            catch (Exception ex)
            {
                if (!CanRetry || CurrentAttemp == MaxAttemps)
                {

                    if (Result == null)
                        Result = new RM.SetFlexibleContractResult();
                    Result.SysIntCallback = new RM.SysIntDTO
                    {
                        @ref = new RM.SysIntRef { id = Parameter.@ref?.id },
                        login = Parameter.businessPartner.@ref.commercialContract.login,
                        aru = Parameter.businessPartner.@ref.commercialContract.aru,
                        registryId = Parameter.businessPartner.@ref.commercialContract.id,
                        xCorrelationId = Parameter.xCorrelationId,
                        contractCode = Parameter.contractCode,
                        contractVersion = Parameter.contractVersion,
                        validFrom = Parameter.startsOn,
                        validTo = Parameter.expiresOn,
                        error = new RM.SysIntError
                        {
                            code = ((int)System.Net.HttpStatusCode.InternalServerError).ToString(),
                            description = ex.Message
                        }
                    };

                    ExecuteWorkflowAsync("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFSysIntCallback", Result.SysIntCallback);
                }
                throw;
            }
        }

        public override void Reverse()
        { }
    }
}
