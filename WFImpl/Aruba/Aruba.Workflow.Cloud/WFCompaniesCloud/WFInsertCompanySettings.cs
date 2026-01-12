using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud.WFCompaniesCloud
{
    public class WFInsertCompanySettings : WorkflowBase<List<DTO.CloudCompanySetting>, bool, InsertCompanySettingsValidator>
    {
        public WFInsertCompanySettings(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPInsertCompanySettings(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
