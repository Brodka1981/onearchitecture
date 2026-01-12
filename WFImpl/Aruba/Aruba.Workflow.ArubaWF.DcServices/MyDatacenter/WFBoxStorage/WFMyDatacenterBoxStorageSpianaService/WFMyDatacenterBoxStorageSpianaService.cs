using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFMyDatacenterBoxStorageSpianaService : WorkflowBase<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFMyDatacenterBoxStorageSpianaService(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPMyDatacenterBoxStorageSpianaService(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
