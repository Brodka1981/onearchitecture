using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{

    public class WFInsertServerDedicatiRichiestePleskLicenses : WorkflowBase<DTO.ServerDedicatiRichiesteLicenzePlesk, ReadModel.PleskLicensesServerDedicatiRichiesteResult, NullWorkflowOperationValidator<DTO.ServerDedicatiRichiesteLicenzePlesk>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFInsertServerDedicatiRichiestePleskLicenses(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPInsertServerDedicatiRichiestePleskLicenses(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
