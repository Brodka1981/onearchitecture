using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack
{
    /// <summary>
    /// Creates, upgrades and deletes VDS-OpenStack servers
    /// </summary>
    public class WFVDSOpenStackProvisioning : WorkflowBase<DTO.VDSOpenStackProvisioningParameter, ReadModel.VDSOpenStackProvisioningResult, NullWorkflowOperationValidator<DTO.VDSOpenStackProvisioningParameter>>
    {

        public override bool CanReverse
        {
            get { return true; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFVDSOpenStackProvisioning(MessageBrokerRequest message) : base(message) { }

        public override System.Collections.ObjectModel.ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPVDSOpenStackProvisioning(operationPar));                 
            return steps;
        }
        
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
