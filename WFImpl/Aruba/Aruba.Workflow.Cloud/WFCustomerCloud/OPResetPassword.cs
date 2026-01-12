using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    internal class OPResetPassword : OperationBase<DTO.ResetPassword, bool, ResetPasswordValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPResetPassword(DTO.ResetPassword parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var readModel = new TECHNO_CLOUD_ModelInterface(UserContext);
                Result = readModel.ResetPassword(Parameter);
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CUSTOMER_CLOUD_RESET_USER_PASSWORD_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}