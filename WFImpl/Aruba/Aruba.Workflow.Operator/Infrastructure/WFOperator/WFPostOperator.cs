using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Infrastructure.WFOperator.Operations;
using Aruba.Workflow.Operator.Infrastructure.WFOperator.Validators;
using System.Collections.ObjectModel;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator
{
    public class WFPostOperator : WorkflowBase<DTO.Operator.PostOperatorInternal, DTO.Operator.PostOperatorResult, PostOperatorOperationValidator>
    {
        #region Constructor

        public WFPostOperator(MessageBrokerRequest message) : base(message) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPPostOperatorCerbero(new DTO.Operator.PostOperatorCerberoParameter(Parameter)));
            steps.Add(new OPPostOperatorRegistry(new DTO.Operator.PostOperatorRegistryParameter()));
            steps.Add(new OPPostOperatorCommSys(new DTO.Operator.PostOperatorCommSysParameter()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    var currOperation2 = (OPPostOperatorRegistry)operation;
                    var prevOperation2 = (OPPostOperatorCerbero)previousOperation;

                    currOperation2.Parameter.UserId = prevOperation2.Result.UserId;
                    currOperation2.Parameter.Username = prevOperation2.Result.Username;
                    currOperation2.Parameter.SubjectId = prevOperation2.Result.SubjectId;
                    currOperation2.Parameter.RoleIds = prevOperation2.Result.RoleIds;
                    currOperation2.Parameter.CreatedBy = prevOperation2.Result.CreatedBy;
                    currOperation2.Parameter.CreatedOnUtc = prevOperation2.Result.CreatedOnUtc;
                    currOperation2.Parameter.IsNew = prevOperation2.Result.IsNew;

                    break;
                case 3:
                    var currOperation3 = (OPPostOperatorCommSys)operation;
                    var prevOperation3 = (OPPostOperatorRegistry)previousOperation;

                    currOperation3.Parameter.UserId = prevOperation3.Result.UserId;
                    currOperation3.Parameter.Username = prevOperation3.Result.Username;
                    currOperation3.Parameter.SubjectId = prevOperation3.Result.SubjectId;
                    currOperation3.Parameter.CreatedBy = prevOperation3.Result.CreatedBy;
                    currOperation3.Parameter.CreatedOnUtc = prevOperation3.Result.CreatedOnUtc;
                    currOperation3.Parameter.IsNew = prevOperation3.Result.IsNew;

                    break;
                default:
                    break;
            }
        }

        public override DTO.Operator.PostOperatorResult GetResult()
        {
            var createOnCerbero = (OPPostOperatorCerbero)Steps.First();
            return new DTO.Operator.PostOperatorResult { IgnoredPassword = createOnCerbero.Result.AlreadyExistsOnCerbero };
        }

        #endregion
    }
}