using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    [Obsolete("OP01_DurationExtension_FlexibleContractDurationExtension operation is deprecated since QA-26798.")]
    public class OP01_DurationExtension_FlexibleContractDurationExtension : OperationBase<DTO.SetFlexibleContractRequest, SetFlexibleContractResult,
            NullWorkflowOperationValidator<DTO.SetFlexibleContractRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        protected int ErrorCode { get { return 500; } }


        public OP01_DurationExtension_FlexibleContractDurationExtension(DTO.SetFlexibleContractRequest parameter)
            : base(parameter)
        { }

        public override void Run()
        {
            string username = string.Empty;
            DateTime? validFrom = null;
            DateTime? validTo = null;

            try
            {
                Result = new SetFlexibleContractResult();

                var TechnoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext);
                var TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                var flexibleContractId = int.Parse(Parameter.@ref.id);
                var flexibleContract = TechnoCloudRMI.GetFlexibleContractById(flexibleContractId);

                // username
                using (var wsAdmin = new ServiceReferences.ServiceManager().GetWsAdminService())
                {
                    var getUserResult = wsAdmin.GetUsersByUserExternalId(Parameter.businessPartner?.@ref?.commercialContract?.login);
                    if (getUserResult.Success && getUserResult.Value?.Any() == true)
                    {
                        username = getUserResult.Value.First().Username;
                    }
                }

                validFrom = flexibleContract.EffectiveDate;
                validTo = flexibleContract.ExpirationDate;


                SysIntDTO sysIntDTO = new SysIntDTO()
                {
                    @ref = new SysIntRef { id = flexibleContractId.ToString() },
                    login = Parameter.businessPartner.@ref.commercialContract.login,
                    aru = username,
                    registryId = Parameter.businessPartner.@ref.commercialContract.id,
                    xCorrelationId = Parameter.xCorrelationId,
                    contractCode = Parameter.contractCode,
                    contractVersion = Parameter.contractVersion,
                    validFrom = validFrom,
                    validTo = validTo
                };

                if (flexibleContract != null)
                {
                    var newValidity = flexibleContract.EffectiveDate.Value.AddMonths(Parameter.monthsContractDuration.Value);

                    TechnoCloudMI.UpdateFlexibleContractDurationExtension(flexibleContractId,
                        Parameter.monthsContractDuration.Value,
                        newValidity);

                    validTo = newValidity;
                    sysIntDTO.validTo = newValidity;

                    sysIntDTO.error = new SysIntError()
                    {
                        code = "0",
                        description = null
                    };
                }

                Result.SysIntCallback = sysIntDTO;
                ExecuteWorkflowAsync("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFSysIntCallback", sysIntDTO);
            }
            catch (Exception ex)
            {
                if (!CanRetry || CurrentAttemp == MaxAttemps)
                {
                    Result.SysIntCallback = new SysIntDTO()
                    {
                        @ref = new SysIntRef { id = Parameter.@ref?.id },
                        login = Parameter.businessPartner.@ref.commercialContract.login,
                        aru = username,
                        registryId = Parameter.businessPartner.@ref.commercialContract.id,
                        xCorrelationId = Parameter.xCorrelationId,
                        contractCode = Parameter.contractCode,
                        contractVersion = Parameter.contractVersion,
                        validFrom = validFrom,
                        validTo = validTo,
                        error = new RM.SysIntError
                        {
                            code = ErrorCode.ToString(),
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
