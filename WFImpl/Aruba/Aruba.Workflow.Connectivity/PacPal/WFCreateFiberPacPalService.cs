using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PacPal.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFCreateFiberPacPalService : WorkflowBase<DTO.CreateFiberPacPalServiceRequest, ReadModel.CreateFiberPacPalServiceResult, WFCreateFiberPacPalServiceValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCreateFiberPacPalService(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.CreateFiberPacPalServiceRequest operationParameter = Parameter;

            steps.Add(new OPCreateFiberPacPalService(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
