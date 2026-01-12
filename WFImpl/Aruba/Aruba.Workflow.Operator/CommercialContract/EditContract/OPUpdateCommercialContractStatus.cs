using System;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.EditContract;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class OPUpdateCommercialContractStatus : OperationBase<DTO.ChangeContractStatusRequest, bool, UpdateCommercialContractStatusValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPUpdateCommercialContractStatus(DTO.ChangeContractStatusRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                modelInterface.UpdateCommercialContractStatus(Parameter.ContractId, Parameter.StatusId, Parameter.VersionId, Parameter.IsAutoRenew,Parameter.ChangeStatusDate);

                Result = true;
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