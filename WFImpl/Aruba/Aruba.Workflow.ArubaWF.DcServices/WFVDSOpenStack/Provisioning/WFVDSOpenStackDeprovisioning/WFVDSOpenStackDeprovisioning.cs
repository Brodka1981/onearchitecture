using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack
{
    /// <summary>
    /// Put VDS-OpenStack server offline and enqueues for deletion
    /// </summary>
    public class WFVDSOpenStackDeprovisioning : WorkflowBase<DTO.VDSOpenStackDeprovisioningParameter, ReadModel.VDSOpenStackDeprovisioningResult, NullWorkflowOperationValidator<DTO.VDSOpenStackDeprovisioningParameter>>
    {

        public override bool CanReverse
        {
            get { return true; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFVDSOpenStackDeprovisioning(MessageBrokerRequest message) : base(message) { }

        public override System.Collections.ObjectModel.ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPVDSOpenStackDeprovisioning(operationPar));                 
            return steps;
        }
        
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
