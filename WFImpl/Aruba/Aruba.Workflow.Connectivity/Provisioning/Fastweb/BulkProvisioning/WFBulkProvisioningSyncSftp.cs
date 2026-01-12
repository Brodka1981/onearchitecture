using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning
{
    public class WFBulkProvisioningSyncSftp : WorkflowBase<DTO.FWBulkProvisioningSyncSftpParameters, ReadModel.FWBulkProvisioningSyncSftpResults, NullWorkflowOperationValidator<DTO.FWBulkProvisioningSyncSftpParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFBulkProvisioningSyncSftp(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            DTO.FWBulkProvisioningSyncSftpParameters operationParameter = Parameter;

            steps.Add(new OPBulkProvisioningSyncSftp(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}