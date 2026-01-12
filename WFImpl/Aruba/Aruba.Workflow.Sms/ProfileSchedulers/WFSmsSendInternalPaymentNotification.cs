using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{

    public class WFSmsSendInternalPaymentNotification : WorkflowBase<DTO.WFSmsSendInternalPaymentNotification_Request, RM.WFSmsSendInternalPaymentNotification_Response, NullWorkflowOperationValidator<DTO.WFSmsSendInternalPaymentNotification_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFSmsSendInternalPaymentNotification(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSmsSendInternalPaymentNotification(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
