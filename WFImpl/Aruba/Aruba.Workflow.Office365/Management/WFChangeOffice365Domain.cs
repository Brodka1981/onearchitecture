using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Management.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Management
{
    public class WFChangeOffice365Domain : WorkflowBase<ChangeServiceDomain, bool, NullWorkflowOperationValidator<ChangeServiceDomain>>
	{
		public override bool CanRetry { get { return false; } }
		public override bool CanReverse { get { return false; } }

		public WFChangeOffice365Domain(MessageBrokerRequest message) : base(message)
		{
		}

		public override ObservableCollection<IOperationBase> GetSteps()
		{
			var steps = new ObservableCollection<IOperationBase>();

			steps.Add(new OPChangeOffice365Domain(Parameter));

			return steps;
		}

		public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
		{
		}

        public override void ExecuteNextWorkflowAsync()
        {
            var workflowClassAssembly = "Aruba.Workflow.Office365";
            var workflowClassName = "Aruba.Workflow.Office365.Schedulers.WFProcessOffice365Orders";
            var parameter = new ProcessOffice365OrdersRequest()
            {
                  NumberOfElements = 1,
                  NumberOfChildInstances = 1,
                  ServiceID = this.Parameter.ServiceId
            };

            base.Message.ReferenceId = this.Parameter.ServiceId;
            base.Message.ReferenceValue = "SERVICEID";
            base.ExecuteWorkflowAsync(workflowClassAssembly, workflowClassName, parameter);
        }
    }
}