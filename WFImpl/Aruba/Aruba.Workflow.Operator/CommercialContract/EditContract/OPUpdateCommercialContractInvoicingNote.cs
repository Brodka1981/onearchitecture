using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.EditContract;
using System;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPUpdateCommercialContractInvoicingNote : OperationBase<DTO.UpdateCommercialContractInvoicingNoteRequest, ReadModel.UpdateCommercialContractInvoicingNoteResult, UpdateCommercialContractInvoicingNoteValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCommercialContractInvoicingNote(DTO.UpdateCommercialContractInvoicingNoteRequest parameter) : base(parameter) { }

        public override void Run()
        {
            int contractId = Parameter.ContractId;
            string billingNote = Parameter.BillingNote;

            var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            try
            {
                using (var transaction = new TransactionScope())
                {
                    ReadModel.CommercialContract contract = readModelInterface.GetCommercialContract(contractId);

                    modelInterface.UpdateCommercialContractNoteFlags(contractId, contract.IsBillingBody, billingNote, contract.OfferCode, contract.ContractEmail, contract.SendMailToCustomer, contract.SalesOperatorAddressId, contract.NegotiationInProgress, contract.RenewalFromCustomerArea,contract.IdDocumento,contract.CodiceCIG,contract.IsBillingManually);

                    ReadModel.CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(contractId);

                    Result = new ReadModel.UpdateCommercialContractInvoicingNoteResult
                    {
                        ContractStamp = contractInfo.ContractStamp
                    };

                    transaction.Complete();
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTUPDATE_INVOICINGNOTEEXCEPTION, e))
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