using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class WFInsertContractServiceMetadata : WorkflowBase<DTO.CommercialContractServiceMetadataCollection, bool, NullWorkflowOperationValidator<DTO.CommercialContractServiceMetadataCollection>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFInsertContractServiceMetadata(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPInsertContractServiceMetadata(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
