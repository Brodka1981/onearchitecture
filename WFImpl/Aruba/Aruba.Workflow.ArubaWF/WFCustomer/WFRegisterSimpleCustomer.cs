using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFRegisterSimpleCustomer : WorkflowBase<DTO.SimpleCustomer, ReadModel.SimpleCustomerResponse, SimpleCustomerValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFRegisterSimpleCustomer(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCreateSimpleCustomer(Parameter));

            return steps;
            
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
