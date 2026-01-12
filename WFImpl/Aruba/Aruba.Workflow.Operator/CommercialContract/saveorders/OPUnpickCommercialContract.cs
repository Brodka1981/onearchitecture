using System;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPUnpickCommercialContract : OperationBase<DTO.CommercialContractToProcess, ReadModel.CommercialContractOrdersResult, NullWorkflowOperationValidator<DTO.CommercialContractToProcess>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUnpickCommercialContract(DTO.CommercialContractToProcess parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var tecnoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                tecnoCommModelInterface.UnpickCommercialContract(Parameter.ContractCode);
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

        }

    }
}
