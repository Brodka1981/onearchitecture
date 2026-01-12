using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.AGCOM.Operations
{
    public class OPSendNotificationsSendingError : OperationBase<DTO.FiberServiceComplianceSendNotificationsErrorRequest, ReadModel.FiberServiceComplianceSendNotificationsErrorResponse, NullWorkflowOperationValidator<DTO.FiberServiceComplianceSendNotificationsErrorRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPSendNotificationsSendingError(DTO.FiberServiceComplianceSendNotificationsErrorRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceComplianceSendNotificationsErrorResponse();

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceComplianceCommunicationStatus(Parameter.Id, DTO.Enums.ServiceNotificationsStatuses.Processed);

                var fiberServiceComplianceCommunicationDetailsInError = deliveryReadModelInterface.GetFiberServiceComplianceCommunicationDetails(Parameter.Id, DTO.Enums.FiberServiceComplianceCommunicationDetailStatuses.Error);

                foreach (var currentDetails in fiberServiceComplianceCommunicationDetailsInError) 
                {
                    deliveryModelInterface.SetFiberServiceComplianceCommunicationDetailStatus(currentDetails.FiberServiceComplianceCommunicationDetailId, DTO.Enums.FiberServiceComplianceCommunicationDetailStatuses.NotSent);                
                }                
                
                deliveryModelInterface.CommitTransaction();
                Result.Success = true;
            }
            catch (Exception ex)            
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AGCOM_OPSENDNOTIFICATIONSSENDINGERROR, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
