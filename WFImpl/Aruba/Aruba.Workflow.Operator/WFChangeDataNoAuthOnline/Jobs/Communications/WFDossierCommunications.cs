using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.Communications
{
    public class WFDossierCommunications : WorkflowBase<bool, Dictionary<Guid?, string>, NullWorkflowOperationValidator<bool>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFDossierCommunications(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPDossierCommunications(operationPar));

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
