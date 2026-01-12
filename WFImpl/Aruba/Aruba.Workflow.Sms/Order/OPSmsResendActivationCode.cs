using System;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Sms
{
    public class OPSmsResendActivationCode : OperationBase<SmsResendActivationCodeRequest, bool, NullWorkflowOperationValidator<SmsResendActivationCodeRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSmsResendActivationCode(SmsResendActivationCodeRequest parameter) : base(parameter) { }
        
        public override void Run()
        {
            try
            {
                var modelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                modelInterface.ResendActivationCode(Parameter.ProfileName);

                Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_RESENDACTIVATIONCODE_FAILED, e);
            }
        }

        public override void Reverse()
        {

        }
    }
}