using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFAuth
{
    public class WFPostPasswordResetRequest : WorkflowBase<PasswordResetDetails, bool, PasswordResetRequestValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFPostPasswordResetRequest(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPasswordResetRequest(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
