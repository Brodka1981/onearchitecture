using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{

    public class WFServerDedicatiCreatePleskLicenses : WorkflowBase<DTO.ServerDedicatiCreateLicenzePlesk, ReadModel.PleskLicensesServerDedicatiRichiesteResult, NullWorkflowOperationValidator<DTO.ServerDedicatiCreateLicenzePlesk>>
    {
        //return WFServerDedicatiCreatePleskLicenses ExecuteWorkflow<DTO.ServerDedicatiCreateLicenzePlesk, ReadModel.PleskLicensesServerDedicatiRichiesteResult>(request, new PostServerDedicatiCreateLicensePleskValidator(this));

        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFServerDedicatiCreatePleskLicenses(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPServerDedicatiCreatePleskLicenses(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
