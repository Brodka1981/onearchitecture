using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.AGCOM.Operations
{
    public class OPSendNotificationsProcessingError : OperationBase<DTO.FiberServiceComplianceSendNotificationsErrorRequest, ReadModel.FiberServiceComplianceSendNotificationsErrorResponse, NullWorkflowOperationValidator<DTO.FiberServiceComplianceSendNotificationsErrorRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPSendNotificationsProcessingError(DTO.FiberServiceComplianceSendNotificationsErrorRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceComplianceSendNotificationsErrorResponse();

            try
            {
                deliveryModelInterface.SetFiberServiceComplianceCommunicationStatus(Parameter.Id, DTO.Enums.ServiceNotificationsStatuses.ToBeProcessed);
                Result.Success = true;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AGCOM_OPSENDNOTIFICATIONSPROCESSINGERROR, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
