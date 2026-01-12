using System;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class OPSetContractAutoRenew : OperationBase<DTO.CommercialContractAutomaticRenewal, bool, SetContractAutoRenewValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetContractAutoRenew(DTO.CommercialContractAutomaticRenewal parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                modelInterface.SetCommercialContractAutoRenew(Parameter.ContractId, Parameter.IsAutomaticRenewalEnabled, UserContext.UserName);

                Result = Parameter.IsAutomaticRenewalEnabled;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_UPDATECONTRACT_FAILED, e))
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