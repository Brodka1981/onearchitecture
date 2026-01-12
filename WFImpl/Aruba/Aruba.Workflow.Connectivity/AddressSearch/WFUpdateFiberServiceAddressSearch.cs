using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberServiceAddressSearch : WorkflowBase<DTO.UpdateFiberServiceAddressSearchRequest, bool, NullWorkflowOperationValidator<DTO.UpdateFiberServiceAddressSearchRequest>>
    {

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFUpdateFiberServiceAddressSearch(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPUpdateFiberServiceAddressSearch(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
