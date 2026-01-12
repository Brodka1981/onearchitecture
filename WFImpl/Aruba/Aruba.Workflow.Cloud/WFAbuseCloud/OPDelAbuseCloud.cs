using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.Cloud
{
    public class OPDelAbuseCloud : OperationBase<DTO.AbuseCloud, bool, NullWorkflowOperationValidator<DTO.AbuseCloud>>
    {
        public OPDelAbuseCloud(DTO.AbuseCloud parameter) : base(parameter)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse()
        {            
        }

        public override void Run()
        {
            Result = false;
            try
            {                
                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                cloudModelInterface.DelAbuseCloud(Parameter.IDSegnalazione.Value);
                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC)
                {
                    SystemException = e
                };
            }
        }
    }
}
