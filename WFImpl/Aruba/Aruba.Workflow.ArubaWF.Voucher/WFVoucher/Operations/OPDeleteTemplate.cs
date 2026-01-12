using Aruba.Business.DTO.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class OPDeleteTemplate : OperationBase<TemplateDeletion, bool, NullWorkflowOperationValidator<TemplateDeletion>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPDeleteTemplate(TemplateDeletion parameter)
            : base(parameter)
        {
        }

        public override void Run()
        {            
            try
            {
                var VOUCHER_ModelInterface = new VOUCHER_ModelInterface(this.UserContext);

                VOUCHER_ModelInterface.DeleteTemplate(this.Parameter);

                this.Result = true;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesVoucher.ERR_DELETE_TEMPLATE)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}