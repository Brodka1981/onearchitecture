using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFCloudSafeDebit : WorkflowBase<DTO.CloudSafeDebitRequest, ReadModel.CloudSafeDebitResult, NullWorkflowOperationValidator<DTO.CloudSafeDebitRequest>>
    {
        public WFCloudSafeDebit(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse { get { return false; ; } }
        public override bool CanRetry { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCloudSafeDebit(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

    }
}
