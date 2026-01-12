using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFBlacklist.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist
{
    public class WFEnqueueBlacklistImportOperation : WorkflowBase<DTO.Blacklist.EnqueueBlacklistImportOperationInternal, bool, NullWorkflowOperationValidator<DTO.Blacklist.EnqueueBlacklistImportOperationInternal>>
    {
        #region Constructor

        public WFEnqueueBlacklistImportOperation(MessageBrokerRequest message) : base(message) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPEnqueueBlacklistImportOperation(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        #endregion
    }
}