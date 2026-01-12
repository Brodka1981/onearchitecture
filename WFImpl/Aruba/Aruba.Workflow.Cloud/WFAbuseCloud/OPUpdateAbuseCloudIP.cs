using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.Cloud
{
    internal class OPUpdateAbuseCloudIP : OperationBase<DTO.AbuseIPAddress, bool, NullWorkflowOperationValidator<DTO.AbuseIPAddress>>
    {
        public OPUpdateAbuseCloudIP(DTO.AbuseIPAddress parameter) : base(parameter)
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
                cloudModelInterface.UpdateAbuseCloudIP(Parameter);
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
