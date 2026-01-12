using Aruba.Business.DTO.CONNECTIVITY;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity.Modify.ModifyContactData;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberServiceContactData : WorkflowBase<UpdateFiberServiceContactDataRequest, bool, NullWorkflowOperationValidator<UpdateFiberServiceContactDataRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPUpdateContactData(Parameter));
            if (Parameter.NotifyToCustomer)
            {
                steps.Add(new OPNotifyFiberContactDataChangeToCustomer(new FiberContactDataChangeCustomerNotification() {ServiceId= Parameter.ServiceID }));
            }
            return steps;
        }
        public WFUpdateFiberServiceContactData(MessageBrokerRequest message) : base(message) { }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
