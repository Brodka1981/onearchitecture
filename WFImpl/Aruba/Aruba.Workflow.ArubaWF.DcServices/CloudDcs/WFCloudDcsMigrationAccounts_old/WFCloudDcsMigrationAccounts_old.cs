using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class WFCloudDcsMigrationAccounts_old : WorkflowBase<DTO.CloudDcsMigrationParameter, CloudDcsMigrationResult, NullWorkflowOperationValidator<DTO.CloudDcsMigrationParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFCloudDcsMigrationAccounts_old(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {

            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            steps.Add(new OpCloudDcsMigrationAccount_old(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
