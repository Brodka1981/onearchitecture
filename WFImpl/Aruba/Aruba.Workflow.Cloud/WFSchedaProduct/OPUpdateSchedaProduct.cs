using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class OPUpdateSchedaProduct : OperationBase<DTO.SchedaProduct, bool, NullWorkflowOperationValidator<DTO.SchedaProduct>>
    {
        public OPUpdateSchedaProduct(DTO.SchedaProduct parameter) : base(parameter)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public override void Run()
        {
            Result = false;
            try
            {
                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);

                cloudModelInterface.UpdateSchedaProduct(Parameter);

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_PUT_SCHEDA_PRODUCT)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse() { }
    }
}
