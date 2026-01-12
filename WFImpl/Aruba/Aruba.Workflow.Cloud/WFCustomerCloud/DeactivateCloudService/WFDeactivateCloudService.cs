using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.GestionePagamenti_ServiceReference;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFDeactivateCloudService : WorkflowBase<DTO.DeactivateCloudServiceRequest, ReadModel.DeactivateCloudServiceDetails, NullWorkflowOperationValidator<DTO.DeactivateCloudServiceRequest>>
    {
        public WFDeactivateCloudService(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse => false;
        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDeactivateCloudService(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
