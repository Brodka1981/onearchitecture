using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class WFCommercialContractDeleteSubentriPosizioniSAP : WorkflowBase<DTO.CommercialContractDeleteSubentriPosizioniSAP, bool, NullWorkflowOperationValidator<DTO.CommercialContractDeleteSubentriPosizioniSAP>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFCommercialContractDeleteSubentriPosizioniSAP(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCommercialContractDeleteSubentriPosizioniSAP(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
