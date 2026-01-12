using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.WFDummy
{
    public class NewDummyValidator : WorkflowOperationValidatorBase<Dummy>
    {
        public override void Validate(Dummy body)
        {
            if (string.IsNullOrEmpty(body.Name))
                throw new WorkflowOperationException(MessageCodesDummy.VLD_DUMMY_NAME_REQUIRED);
        }
    }
}
