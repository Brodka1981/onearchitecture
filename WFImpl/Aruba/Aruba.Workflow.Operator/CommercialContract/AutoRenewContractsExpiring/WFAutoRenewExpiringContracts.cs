using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFAutoRenewExpiringContracts : WorkflowBase<DTO.WFAutoRenewExpiringContracts_Request, RM.WFAutoRenewExpiringContracts_Response, NullWorkflowOperationValidator<DTO.WFAutoRenewExpiringContracts_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFAutoRenewExpiringContracts(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPAutoRenewExpiringContracts(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}