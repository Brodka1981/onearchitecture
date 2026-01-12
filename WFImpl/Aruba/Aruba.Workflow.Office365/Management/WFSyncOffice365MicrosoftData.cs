using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Management
{
    public class WFSyncOffice365MicrosoftData : WorkflowBase<SyncOffice365MicrosoftData, SyncOffice365MicrosoftDataResult, WFSyncOffice365MicrosoftDataValidator>
    {
        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public WFSyncOffice365MicrosoftData(MessageBrokerRequest message) : base(message)
        {
        }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPSyncOffice365MicrosoftData(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}