using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class WFExecProcessPleskLicense : WorkflowBase<DTO.WFExecProcessPleskLicense_Request, ReadModel.WFExecProcessPleskLicense_Response, NullWorkflowOperationValidator<DTO.WFExecProcessPleskLicense_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFExecProcessPleskLicense(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPExecProcessPleskLicense(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}