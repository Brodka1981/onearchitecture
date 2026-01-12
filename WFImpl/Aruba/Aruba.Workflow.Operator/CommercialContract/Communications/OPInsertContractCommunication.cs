using System;
using System.Linq;
using System.Transactions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{  
    public class OPInsertContractCommunication : OperationBase<DTO.CommercialContractCommunication, ReadModel.CommercialContractCommunicationResult, InsertContractCommunicationValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPInsertContractCommunication(DTO.CommercialContractCommunication parameter) : base(parameter) { }

        public override void Run()
        {
            DTO.CommercialContractCommunication communication = Parameter;
            string createdBy = UserContext.UserName;
            DateTime createdOn = DateTime.UtcNow;

            var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);           

            try
            {
                
                var communicationId = modelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);
                Result = new ReadModel.CommercialContractCommunicationResult
                {
                    CommunicationId = communicationId
                };          
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_INSERTCOMMCONTRACTSCOMMUNICATIONS_FAILED, e))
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