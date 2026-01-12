using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFUpdatePleskTuxCareQueue : WorkflowBase<DTO.PutPleskTuxCareQueueRequest, object, NullWorkflowOperationValidator<DTO.PutPleskTuxCareQueueRequest>>
    {
        public WFUpdatePleskTuxCareQueue(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPUpdatePleskTuxCareQueue(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { /* Nothing to do... */ }
    }
}
