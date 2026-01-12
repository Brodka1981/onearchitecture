using System.Collections.Generic;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud.WFCompaniesCloud
{
    public class WFUpdateCompanySettings : WorkflowBase<List<DTO.CloudCompanySetting>, bool, UpdateCompanySettingsValidator>
    {
        public WFUpdateCompanySettings(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPUpdateCompanySettings(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation){}
    }
}
