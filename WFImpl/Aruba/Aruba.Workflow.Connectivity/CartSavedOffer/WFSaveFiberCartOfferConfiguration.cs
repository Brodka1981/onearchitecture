using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.CartSavedOffer.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSaveFiberCartOfferConfiguration : WorkflowBase<DTO.FiberCartOfferConfigurationSaveRequest, ReadModel.FiberCartOfferConfigurationSaveResponse, WFSaveFiberCartOfferConfigurationValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFSaveFiberCartOfferConfiguration(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberCartOfferConfigurationSaveRequest operationParameter = Parameter;

            steps.Add(new OPSaveFiberCartOfferConfiguration(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
