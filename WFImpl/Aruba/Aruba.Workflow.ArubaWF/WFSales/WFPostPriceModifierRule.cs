using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFSales
{
    public class WFPostPriceModifierRule : WorkflowBase<DTO.PriceModifierRule, bool, PostPriceModifierRuleValidator>
    {
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public WFPostPriceModifierRule(MessageBrokerRequest message) : base(message) 
        { 
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPostPriceModifierRuleElement(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
