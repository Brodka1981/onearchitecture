using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFInsertSchedaProduct : WorkflowBase<DTO.SchedaProduct, int, NullWorkflowOperationValidator<DTO.SchedaProduct>>
    {
        public WFInsertSchedaProduct(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPInsertSchedaProduct(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
