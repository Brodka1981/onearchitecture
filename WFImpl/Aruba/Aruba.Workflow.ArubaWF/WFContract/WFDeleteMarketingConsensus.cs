using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFContract
{
    public class WFDeleteMarketingConsensus : WorkflowBase<DTO.DeleteMarketingConsensusRequest, bool, NullWorkflowOperationValidator<DTO.DeleteMarketingConsensusRequest>>
    {

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFDeleteMarketingConsensus(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPDeleteMarketingConsensus(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
