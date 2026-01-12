using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.AGCOM.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.AGCOM
{
    public class WFExportComplianceCommunications : WorkflowBase<DTO.FiberServiceComplianceExportCommunicationsParameters, ReadModel.FiberServiceComplianceExportCommunicationsResponse, NullWorkflowOperationValidator<DTO.FiberServiceComplianceExportCommunicationsParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFExportComplianceCommunications(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPExportComplianceCommunications(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
