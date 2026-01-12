using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class InsertContractCommunicationValidator : WorkflowOperationValidatorBase<DTO.CommercialContractCommunication>
    {
        public override void Validate(DTO.CommercialContractCommunication data)
        {

            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var modelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            if (!data.CommContractsId.HasValue || (data.CommContractsId.HasValue && data.CommContractsId < 1))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTSPECIFIED);
            }

            if (!data.CustomerId.HasValue || (data.CustomerId.HasValue && data.CustomerId < 1))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_CUSTOMERNOTSPECIFIED);
            }

            if (!data.LoginId.HasValue || (data.LoginId.HasValue && data.LoginId < 1))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_LOGINNOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(data.LanguageISOCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_LANGUAGENOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(data.ServiceTypeCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_SERVICETYPEMISSING);
            }

            if (string.IsNullOrWhiteSpace(data.NotificationTypeCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_NOTIFICATIONTYPEMISSING);
            }

            if (string.IsNullOrWhiteSpace(data.Recipient))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_RECIPIENTNOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(data.UniqueContextCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_UNIQUECONTEXTCODEMISSING);
            }
        }
    }
}