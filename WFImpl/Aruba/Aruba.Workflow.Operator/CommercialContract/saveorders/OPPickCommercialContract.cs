using System;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPPickCommercialContract : OperationBase<DTO.CommercialContractToProcess, ReadModel.CommercialContractPickResult, NullWorkflowOperationValidator<DTO.CommercialContractToProcess>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPickCommercialContract(DTO.CommercialContractToProcess parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new CommercialContractPickResult() { IsPicked = false };

            try
            {
                var tecnoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                if (tecnoCommModelInterface.PickCommercialContract(Parameter.ContractCode))
                {
                    Result.IsPicked = true;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACT_JUST_PICKED);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SAVEORDER_FAILED, e))
                {
                    SystemException = e
                };
            }
        }


        public override void Reverse()
        {
            if (Result != null && Result.IsPicked)
            {
                var tecnoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                tecnoCommModelInterface.UnpickCommercialContract(Parameter.ContractCode);
            }
        }

    }
}
