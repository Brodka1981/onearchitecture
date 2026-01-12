using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Infrastructure.WFPermission.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFPermission
{
    public class WFPutPermission : WorkflowBase<DTO.Permission.PutPermissionInternal, bool, NullWorkflowOperationValidator<DTO.Permission.PutPermissionInternal>>
    {
        #region Constructor

        public WFPutPermission(MessageBrokerRequest message) : base(message) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPutPermission(operationPar));
            steps.Add(new OPRefreshRolesAndOperationsCache());

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        #endregion
    }
}