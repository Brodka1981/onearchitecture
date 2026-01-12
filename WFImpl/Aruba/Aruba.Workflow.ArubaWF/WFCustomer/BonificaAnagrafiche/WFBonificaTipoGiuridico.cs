using Aruba.Business.DTO;
using Aruba.Business.DTO.BonificaTipoGiuridico;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFBonificaTipoGiuridico : WorkflowBase<RequestBonificaTipoGiuridico, ResponseBonificaTipoGiuridico, NullWorkflowOperationValidator<RequestBonificaTipoGiuridico>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFBonificaTipoGiuridico(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = new RequestBonificaTipoGiuridico
            {
                MaxRecords = Parameter.MaxRecords,
                MaxExecutionTimeMinutes = Parameter.MaxExecutionTimeMinutes
            };

            steps.Add(new OPBonificaTipoGiuridico(operationPar));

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