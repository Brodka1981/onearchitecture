using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    internal class OPToggleSmsTresholdAlert : OperationBase<DTO.ToggleSmsTresholdLimitAlert, bool, ToggleSmsTresholdAlertValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPToggleSmsTresholdAlert(DTO.ToggleSmsTresholdLimitAlert parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                Result = cloudModelInterface.ToggleSmsTresholdLimitAlert(Parameter);                 
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CUSTOMER_CLOUD_TOGGLE_SMS_TRESHOLD_ALERT_FAILED)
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