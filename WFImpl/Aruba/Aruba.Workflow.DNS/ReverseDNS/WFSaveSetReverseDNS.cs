#region Namespaces

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.ReadModel;

#endregion

namespace Aruba.Workflow.DNS
{
    public class WFSaveSetReverseDNS : WorkflowBase<DTO.ReverseDNS.SetReverseDNSInternal, bool, NullWorkflowOperationValidator<DTO.ReverseDNS.SetReverseDNSInternal>>
    {
        #region Constructor

        public WFSaveSetReverseDNS(MessageBrokerRequest message) : base(message) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSaveSetReverseDNS(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        #endregion
    }
}