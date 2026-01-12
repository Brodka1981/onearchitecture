using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using System.Collections.ObjectModel;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.WFSSO
{
    public class WFCreateEsecuritySsoCrypt : WorkflowBase<DTO.SsoRequest, Dictionary<string, string>, NullWorkflowOperationValidator<DTO.SsoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFCreateEsecuritySsoCrypt(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPCreateEsecuritySsoCrypt(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}