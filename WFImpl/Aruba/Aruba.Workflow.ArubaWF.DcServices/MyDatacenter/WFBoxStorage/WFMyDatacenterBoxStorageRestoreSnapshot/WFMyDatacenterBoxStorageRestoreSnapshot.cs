using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{

    public class WFMyDatacenterBoxStorageRestoreSnapshot : WorkflowBase<DTO.MyDatacenterBoxStorageRestoreSnapshotParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageRestoreSnapshotParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFMyDatacenterBoxStorageRestoreSnapshot(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPMyDatacenterBoxStorageRestoreSnapshot(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }

}
