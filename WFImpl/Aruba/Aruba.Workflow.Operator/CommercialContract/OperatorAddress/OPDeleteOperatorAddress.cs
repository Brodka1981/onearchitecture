using System;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.OperatorAddress;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPDeleteOperatorAddress : OperationBase<DTO.DeleteOperatorAddressRequest, ReadModel.CommercialContractNullWorkflowResult, DeleteOperatorAddressValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPDeleteOperatorAddress(DTO.DeleteOperatorAddressRequest parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new ReadModel.CommercialContractNullWorkflowResult();

            try
            {
                var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);

                modelInterface.DeleteCommercialContractOperatorAddress(Parameter.OperatorAddressId);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_OPERATORADDRESSMGMT_EXCEPTION, e))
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