using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class OPCloudDcsSetServiceCustomName : OperationBase<DTO.CloudDcsSetServiceCustomNameParameter, bool, NullWorkflowOperationValidator<DTO.CloudDcsSetServiceCustomNameParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCloudDcsSetServiceCustomName(DTO.CloudDcsSetServiceCustomNameParameter parameter) : base(parameter)
        {
            Result = false;
        }

        public override void Run()
        {
            if (Parameter.CustomName.Length >= 4 && Parameter.CustomName.Length <= 50) //qui sostiuire con eventuale regex?
            {
                var tServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                tServModelInterface.SetMyDatacenterModuleCustomName(Parameter.ServiceType, Parameter.ServiceId, Parameter.CustomName);

                Result = true;
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SETCUSTOMNAME_INVALID_LENGTH);
            }
        }

        public override void Reverse()
        {

        }

    }
}
