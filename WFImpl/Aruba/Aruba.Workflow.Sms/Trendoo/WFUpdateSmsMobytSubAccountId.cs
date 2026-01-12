using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class WFUpdateSmsMobytSubAccountId: WorkflowBase<SmsMobytUpdateSubAccount, ReadModel.SmsMobytUpdateSubAccountResponse, NullWorkflowOperationValidator<SmsMobytUpdateSubAccount>>
    {
        #region Constructor

        public WFUpdateSmsMobytSubAccountId(MessageBrokerRequest message) : base(message) { }

        #endregion

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPUpdateSmsMobyt(operationPar));

            return steps;
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
