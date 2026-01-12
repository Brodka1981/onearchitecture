using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.ServiceTypes.Operations;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.ServiceTypes
{
    public class WFPostServiceType : WorkflowBase<DTO.PostServiceType, RM.WFPostServiceTypeResult, NullWorkflowOperationValidator<DTO.PostServiceType>>
    {
        public WFPostServiceType(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPPostServiceType(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
