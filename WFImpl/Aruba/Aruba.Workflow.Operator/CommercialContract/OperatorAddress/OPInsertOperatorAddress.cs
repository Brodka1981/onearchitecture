using System;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.OperatorAddress;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPInsertOperatorAddress : OperationBase<DTO.CommercialContractOperatorAddressInfo, ReadModel.CommercialContractNullWorkflowResult, InsertOperatorAddressValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPInsertOperatorAddress(DTO.CommercialContractOperatorAddressInfo parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new ReadModel.CommercialContractNullWorkflowResult();

            try
            {
                var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);

                string normalizedEmail = CommercialContractHelpers.NormalizeEmail(Parameter.Email);

                modelInterface.InsertCommercialContractOperatorAddress(normalizedEmail, Parameter.IsAccounting, Parameter.IsCustomerCare, Parameter.IsOperator, Parameter.IsSeller);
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