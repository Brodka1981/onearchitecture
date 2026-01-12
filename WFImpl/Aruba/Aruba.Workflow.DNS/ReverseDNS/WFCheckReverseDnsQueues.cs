
#region Namespaces

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.ReadModel;
using System.Collections.ObjectModel;

#endregion

namespace Aruba.Workflow.DNS.ReverseDNS
{
    public class WFCheckReverseDnsQueues : WorkflowBase<DTO.ReverseDNS.CheckReverseQueuesInternal, bool, NullWorkflowOperationValidator<DTO.ReverseDNS.CheckReverseQueuesInternal>>
    {
        #region Constructor

        public WFCheckReverseDnsQueues(MessageBrokerRequest message) : base(message) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPCheckReverseDnsQueues(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        #endregion
    }
}
