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
    public class OPUpdateServiceOwnerData : OperationBase<DTO.ServiceOwnerData, bool, NullWorkflowOperationValidator<DTO.ServiceOwnerData>>
    {
        public OPUpdateServiceOwnerData(DTO.ServiceOwnerData parameter) : base(parameter)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override void Run()
        {
            var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var updRes = technoCommModelInterface.UpdateServiceOwnerData(Parameter);
            if (updRes.ReturnValue <= 0)
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_OWNER_DATA_UPDATE_FAILED.AddPar(updRes.DescErrore));

            Result = true;
        }

        public override void Reverse()
        {/*Nothing to do*/}
    }
}
