using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFExpiringContractsAlertSummary : WorkflowBase<DTO.WFExpiringContractsAlertSummary_Request, RM.WFExpiringContractsAlertSummary_Response, NullWorkflowOperationValidator<DTO.WFExpiringContractsAlertSummary_Request>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public WFExpiringContractsAlertSummary(MessageBrokerRequest message) : base(message) { }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPExpiringContractsAlertSummary(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
