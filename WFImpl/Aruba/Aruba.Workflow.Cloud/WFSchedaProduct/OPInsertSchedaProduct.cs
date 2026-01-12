using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class OPInsertSchedaProduct : OperationBase<DTO.SchedaProduct, int, NullWorkflowOperationValidator<DTO.SchedaProduct>>
    {
        public OPInsertSchedaProduct(DTO.SchedaProduct parameter) : base(parameter)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override void Run()
        {
            Result = 0;
            try
            {
                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                var result = cloudModelInterface.InsertSchedaProduct(Parameter);

                Result = result.HasValue ? result.Value : 0;

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_POST_SCHEDA_PRODUCT)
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
