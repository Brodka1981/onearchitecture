using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class WFElaboraServerDedicatiRichiestePleskLicenses : WorkflowBase<DTO.WFElaboraServerDedicatiRichiestePleskLicenses_Request, ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_Response, NullWorkflowOperationValidator<DTO.WFElaboraServerDedicatiRichiestePleskLicenses_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFElaboraServerDedicatiRichiestePleskLicenses(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPElaboraServerDedicatiRichiestePleskLicenses(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}