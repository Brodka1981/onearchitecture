using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class SendEmailContractCommunicationValidator : WorkflowOperationValidatorBase<DTO.CommercialContractCommunicationSendEmailRequest>
    {
        public override void Validate(DTO.CommercialContractCommunicationSendEmailRequest data)
        {
            if (data == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }
        }
    }
 
}