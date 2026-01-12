using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPUpdateServiceBillingData : OperationBase<DTO.ServiceBillingData, bool, NullWorkflowOperationValidator<DTO.ServiceBillingData>>
    {
        public OPUpdateServiceBillingData(DTO.ServiceBillingData parameter) : base(parameter)
        { }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override void Run()
        {
            var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var updRes = technoCommModelInterface.UpdateServiceInvoiceData(Parameter);
            if (updRes.ReturnValue <= 0)
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_BILLING_DATA_UPDATE_FAILED.AddPar(updRes.DescErrore));

            Result = true;
        }

        public override void Reverse()
        {/*Do nothing*/}
    }
}
