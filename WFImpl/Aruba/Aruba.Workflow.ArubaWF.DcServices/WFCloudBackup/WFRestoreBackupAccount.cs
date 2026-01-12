using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class WFRestoreBackupAccount : WorkflowBase<DTO.RestoreBackupAccountParameter, bool, NullWorkflowOperationValidator<DTO.RestoreBackupAccountParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFRestoreBackupAccount(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPRestoreBackupAccount(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
