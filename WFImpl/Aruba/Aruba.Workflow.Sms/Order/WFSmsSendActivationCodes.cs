using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{

    public class WFSmsSendActivationCodes : WorkflowBase<DTO.WFSmsSendActivationCodes_Request, RM.WFSmsSendActivationCodes_Response, NullWorkflowOperationValidator<DTO.WFSmsSendActivationCodes_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFSmsSendActivationCodes(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSmsSendActivationCodes(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
