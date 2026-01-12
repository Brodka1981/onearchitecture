using Aruba.Interfaces.Model;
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
    public class OPCloudDcsDeletePleskLicenseFromServerScheda : OperationBase<DTO.CloudDcsDeletePleskLicenseFromServerSchedaParameters, long, NullWorkflowOperationValidator<DTO.CloudDcsDeletePleskLicenseFromServerSchedaParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        public override void Reverse()
        {
            //throw new NotImplementedException();
        }

        public OPCloudDcsDeletePleskLicenseFromServerScheda(DTO.CloudDcsDeletePleskLicenseFromServerSchedaParameters parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            if (Parameter.IdCreateProcessPleskLicense > 0)
            {
                var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);

                DTO.TransationResult result = technoPleskModelInterface.RemoveFromServerScheda(Parameter.ServiceID.Value);

                if (result.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesLicensePlesk.ERR_LICENSEPLESK_TERMINATE_REMOVEITEM_FAILED);
                }
            }
        }
    }
}
