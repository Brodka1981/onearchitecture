using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Infrastructure.WFOperator.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator
{
    public class WFPutOperatorRoles : WorkflowBase<DTO.Operator.PutOperatorRolesInternal, bool, NullWorkflowOperationValidator<DTO.Operator.PutOperatorRolesInternal>>
    {
        #region Constructor

        public WFPutOperatorRoles(MessageBrokerRequest message) : base(message) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPutOperatorRoles(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        #endregion
    }
}