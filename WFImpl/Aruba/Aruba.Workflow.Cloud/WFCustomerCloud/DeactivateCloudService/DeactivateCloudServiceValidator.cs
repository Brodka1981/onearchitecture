using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class DeactivateCloudServiceValidator : WorkflowOperationValidatorBase<DTO.DeactivateCloudServiceRequest>
    {

        public override void Validate(DTO.DeactivateCloudServiceRequest parameters)
        {
            var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var cloudComputingService = readModelInterface.GetCloudComputingByServiceID(parameters.CloudComputingID);

            if(cloudComputingService == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);
            if (!readModelInterface.CloudComputingCanBeDeativated(parameters.CloudComputingID))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_DEACTIVATE_SERVICE_NOT_ACTIVE.AddPar(parameters.CloudComputingID));
        }
    }
}