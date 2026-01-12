using System;
using System.Linq;
using System.Transactions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.EditContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPUpdateCommercialContractAttachmentAndNote : OperationBase<DTO.CommercialContractAttachmentAndNote, ReadModel.CommercialContractAttachmentAndNoteInfo, UpdateCommercialContractAttachmentAndNoteValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPUpdateCommercialContractAttachmentAndNote(DTO.CommercialContractAttachmentAndNote parameter) : base(parameter) { }

        public override void Run()
        {
            DTO.CommercialContractAttachmentAndNote contract = Parameter;
            string modifiedBy = UserContext.UserName;
            DateTime modifiedOn = DateTime.UtcNow;

            var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var ccAttachmentHelper = new AttachmentHelper(readModelInterface, modelInterface);
            var ccCompositionHelper = new CompositionHelper(modelInterface);

            try
            {
                using (var transaction = new TransactionScope())
                {
                    modelInterface.UpdateCommercialContractNoteFlags(contract.ContractId, contract.IsBillingBody, contract.BillingNote, contract.OfferCode, contract.ContractEmail, contract.SendMailToCustomer, contract.SalesOperatorAddressId, contract.NegotiationInProgress, contract.RenewalFromCustomerArea,contract.IdDocumento,contract.CodiceCIG,contract.IsBillingManually);

                    //ccCompositionHelper.SaveNotes(contract.ContractId, contract.Notes, modifiedBy, modifiedOn);

                    modelInterface.ClearCommercialContractAttachments(contract.ContractId);

                    ReadModel.CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(contract.ContractId);

                    if (contract.Attachments != null)
                    {
                        foreach (DTO.CommercialContractAttachmentInfo attachment in contract.Attachments)
                        {
                            ccAttachmentHelper.Save(contractInfo.ContractId, contractInfo.ContractCode, attachment);
                        }
                    }

                    Result = new ReadModel.CommercialContractAttachmentAndNoteInfo
                    {
                        Attachments = readModelInterface.GetCommercialContractAttachments(contract.ContractId),
                        Notes = readModelInterface.GetCommercialContractNotes(contract.ContractId),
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