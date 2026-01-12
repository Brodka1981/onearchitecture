using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.SetFlexibleContractOperations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPSysIntCallback : OperationBase<RM.SysIntDTO, RM.SysIntCallbackResult, NullWorkflowOperationValidator<RM.SysIntDTO>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSysIntCallback(RM.SysIntDTO parameter) : base(parameter) { }


        public override void Run()
        {
            var response = SysIntCallbackHelper.DoCallback(Parameter);

            Result = new RM.SysIntCallbackResult { CallbackResponse = response };

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK:
                case System.Net.HttpStatusCode.BadRequest:
                    return;

                default:
                    throw new Exception(response.ToString());
            }
        }

        public override void Reverse()
        { }
    }
}
