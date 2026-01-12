using System;
using System.Transactions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.DuplicateContract;

namespace Aruba.Workflow.Operator
{
    public class OPDuplicateCommercialContract : OperationBase<DTO.DuplicateContractRequest, int, DuplicateCommercialContractValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPDuplicateCommercialContract(DTO.DuplicateContractRequest parameter) : base(parameter) { }

        public override void Run()
        {
            DTO.DuplicateContractRequest contract = Parameter;
            string createdBy = UserContext.UserName;
            DateTime createdOn = DateTime.UtcNow;

            var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var ccAttachmentHelper = new AttachmentHelper(readModelInterface, modelInterface);

            try
            {
                using (var transaction = new TransactionScope())
                {
                    int newContractId = modelInterface.DuplicateCommercialContract(contract.ContractId, contract.NewContractCode, contract.NewContractDate.Date, createdBy, createdOn, contract.CopyAttachments);

                    if (contract.CopyAttachments)
                    {
                        ccAttachmentHelper.Copy(contract.ContractId, newContractId, contract.NewContractCode, createdOn);
                    }

                    transaction.Complete();

                    Result = newContractId;
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_DUPLICATECONTRACT_FAILED, e))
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