using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFCleanFiberCartSavedOfferConfigurations : WorkflowBase<DTO.CleanFiberCartSavedOfferConfigurationsParameter, ReadModel.CleanFiberCartSavedOfferConfigurationsResult, NullWorkflowOperationValidator<DTO.CleanFiberCartSavedOfferConfigurationsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCleanFiberCartSavedOfferConfigurations(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.CleanFiberCartSavedOfferConfigurationsParameter operationParameter = Parameter;

            steps.Add(new OPCleanFiberCartSavedOfferConfigurations(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
