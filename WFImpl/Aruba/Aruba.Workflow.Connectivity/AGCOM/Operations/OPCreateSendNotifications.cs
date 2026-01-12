using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.AGCOM.Operations
{
    public class OPCreateSendNotifications : OperationBase<DTO.FiberServiceComplianceSendNotificationsRequest, ReadModel.FiberServiceComplianceSendNotificationsResponse, NullWorkflowOperationValidator<DTO.FiberServiceComplianceSendNotificationsRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPCreateSendNotifications(DTO.FiberServiceComplianceSendNotificationsRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceComplianceSendNotificationsResponse();

            try
            {
                Result.Id = deliveryModelInterface.CreateFiberServiceComplianceCommunication(Parameter.Year, Parameter.CommunicationType);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AGCOM_SENDNOTIFICATION, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
