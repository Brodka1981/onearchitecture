using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Operator
{
    public class WFServiceExpiryNotificationMaster : WorkflowBase<DTO.ServiceExpiryNotificationRequest, List<DTO.ExpiryWindowWorkflowInfo>, NullWorkflowOperationValidator<DTO.ServiceExpiryNotificationRequest>>
    {
        #region Constructor

        public WFServiceExpiryNotificationMaster(MessageBrokerRequest message) : base(message) { }

        #endregion

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPGetServiceExpiryNotificationConfiguration(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            var stepResult = GetStepOperation<OPGetServiceExpiryNotificationConfiguration>().Result;

            //I start a new child workflow for every window to be managed
            foreach(var productWindow in stepResult)
            {
                base.ExecuteWorkflowAsync("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFServiceExpiryExecuteWindow", productWindow);
            }
        }

    }
}
