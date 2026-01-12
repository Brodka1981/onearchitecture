using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Swite.Provisioning
{
    public class OPMakeSwiteUnprovision : OperationBase<SwiteUnprovision, SwiteUnprovisionResult, NullWorkflowOperationValidator<SwiteUnprovision>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        public OPMakeSwiteUnprovision(SwiteUnprovision parameter) : base(parameter) { }
        public override void Validate() { }
        public override void Reverse() { }

        public override void Run()
        {
            var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            SwiteApiResponse response  = null;
            DateTime start = DateTime.UtcNow;
            try
            {
                SwiteServiceWrapper service = new SwiteServiceWrapper();
                response = service.DeleteDomain(this.Parameter.Login, this.Parameter.NomeDominioSwite);
                if (!response.Success)
                {
                    var error = string.Format("Domain:{0}, Login:{1}, SwiteException:{2}", this.Parameter.NomeDominioSwite,this.Parameter.Login, response.Exception != null ? response.Exception.ToString()  : "No error messages received from swite endpoint");
                    delivery_ModelInterface.SwiteEnqueueExpiredDomains(this.Parameter.GUID, start, null, 0, error);
                    throw new WorkflowOperationException(MessageCodesSwite.ERR_MAKE_DOMAIN_SWITE_UNPROVISION_FAILED, error);
                }
                
                delivery_ModelInterface.SwiteEnqueueExpiredDomains(this.Parameter.GUID,start,DateTime.UtcNow,1,null);
            }
            catch(Exception ex)
            {
                var error = string.Format("Domain:{0}, Login:{1}, OperationException:{2}", this.Parameter.NomeDominioSwite, this.Parameter.Login,ex.ToString());
                delivery_ModelInterface.SwiteEnqueueExpiredDomains(this.Parameter.GUID, start, null, 0, error);
                throw new WorkflowOperationException(MessageCodesSwite.ERR_MAKE_DOMAIN_SWITE_UNPROVISION_FAILED, error);
            }
        }
    }
}
