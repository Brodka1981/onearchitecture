using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using System.Transactions;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPMarkItemExternal : OperationBase<DTO.MarkItemExternalRequest, bool, NullWorkflowOperationValidator<DTO.MarkItemExternalRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPMarkItemExternal(DTO.MarkItemExternalRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var technorailModel = new TECHNO_COMM_ModelInterface(UserContext);

                using (var transaction = new TransactionScope())
                {
                    foreach (int itemId in Parameter.ItemIds)
                    {
                        technorailModel.UpdateCommercialContractResourceStatusByServiceItemId(itemId, CommercialContractServiceStatus.OutsideContract);
                    }

                    transaction.Complete();
                }

                Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_MARKEXTERNALITEM_EXCEPTION, e))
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