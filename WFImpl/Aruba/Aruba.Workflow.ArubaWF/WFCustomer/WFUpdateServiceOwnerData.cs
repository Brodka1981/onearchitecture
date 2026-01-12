using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFUpdateServiceOwnerData : WorkflowBase<DTO.ServiceOwnerData, bool, NullWorkflowOperationValidator<DTO.ServiceOwnerData>>
    {
        public WFUpdateServiceOwnerData(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPUpdateServiceOwnerData(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { /*Nothing to do*/ }
    }
}
