using Aruba.Interfaces.Model;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Cloud
{
    public class OPUpdatePleskTuxCareQueue : OperationBase<DTO.PutPleskTuxCareQueueRequest, object, NullWorkflowOperationValidator<DTO.PutPleskTuxCareQueueRequest>>
    {
        public OPUpdatePleskTuxCareQueue(DTO.PutPleskTuxCareQueueRequest parameter) : base(parameter)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse() { /* Nothing to do... */ }

        public override void Run()
        {            
            var mi = new TECHNO_CLOUD_ModelInterface(this.UserContext);

            var status = Parameter.Status.Equals("Done", System.StringComparison.OrdinalIgnoreCase) ? 
                PleskTuxCareQueueStatuses.Eseguita : PleskTuxCareQueueStatuses.Errore;

            mi.UpdatePleskTuxCareQueue(Parameter.QueueID, status, Parameter.Error);
        }
    }
}
