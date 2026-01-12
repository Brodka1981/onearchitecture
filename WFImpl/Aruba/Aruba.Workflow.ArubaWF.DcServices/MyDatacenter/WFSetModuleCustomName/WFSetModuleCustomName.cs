using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFSetModuleCustomName : WorkflowBase<DTO.SetModuleCustomNameParameter, ReadModel.SetModuleCustomNameResult, NullWorkflowOperationValidator<DTO.SetModuleCustomNameParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSetModuleCustomName(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();            
            var operationPar = Parameter;
            steps.Add(new OPSetModuleCustomName(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

    }
}
