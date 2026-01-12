using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class WfGenerateAndSendCoupon : WorkflowBase<List<PostCloudCouponRequestItemWfParam>, List<PostCloudCouponRequestItemWfParam>, NullWorkflowOperationValidator<List<PostCloudCouponRequestItemWfParam>>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WfGenerateAndSendCoupon(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OpGenerateAndSendCoupon(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

        public override void ExecuteNextWorkflowAsync()
        {
        }
    }
}
