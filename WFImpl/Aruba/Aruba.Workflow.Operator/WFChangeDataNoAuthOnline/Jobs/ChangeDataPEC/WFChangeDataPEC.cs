using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.CambioDatiPEC
{
    public class WFChangeDataPEC : WorkflowBase<bool, List<ResponseChangePEC_Dossier>, NullWorkflowOperationValidator<bool>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFChangeDataPEC(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPChangeDataPEC(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }



        public override void ExecuteNextWorkflowAsync()
        {

        }
    }
}
