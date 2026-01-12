using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry
{
    public class WFDeleteAvailableLanguage : WorkflowBase<DTO.DeleteAvailableLanguageInternal, RM.WFDeleteAvailableLanguageResult, NullWorkflowOperationValidator<DTO.DeleteAvailableLanguageInternal>>
    {
        public WFDeleteAvailableLanguage(MessageBrokerRequest message) : base(message)
        {
        }
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDeleteAvailableLanguage(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
