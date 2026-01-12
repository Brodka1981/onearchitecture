using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using System.Transactions;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPInsertOrderItemsCommercialContract : OperationBase<DTO.CommercialContractOrderItems, bool, NullWorkflowOperationValidator<DTO.CommercialContractOrderItems>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPInsertOrderItemsCommercialContract(DTO.CommercialContractOrderItems parameter) : base(parameter) { }

        public override void Run()
        {
            Result = true;

            try
            {
                var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                using (var transation = new TransactionScope())
                {
                    //Insert items interted
                    foreach (var item in Parameter.OrderItems)
                    {
                        technoCommModelInterface.InsertCommercialContractOrderItem(item.CommContractsServicesItemsID, item.IdItem);
                    }

                    transation.Complete();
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
            if (Parameter != null && Parameter.OrderItems != null && Parameter.OrderItems.Any())
            {
                using (var transation = new TransactionScope())
                {
                    var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);

                    //Insert items interted
                    foreach (var item in Parameter.OrderItems)
                    {
                        technoCommModelInterface.DeleteCommercialContractOrderItem(item.CommContractsServicesItemsID, item.IdItem);
                    }

                    transation.Complete();
                }
            }
        }

    }
}
