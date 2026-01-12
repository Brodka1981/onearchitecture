using Aruba.Business.ReadModel.Enums;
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


namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPRemovePleskFromServerScheda : OperationBase<DTO.RequestRemovePleskFromServerScheda, ReadModel.ResponseRemovePleskFromServerScheda, NullWorkflowOperationValidator<DTO.RequestRemovePleskFromServerScheda>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPRemovePleskFromServerScheda(DTO.RequestRemovePleskFromServerScheda parameter) : base(parameter) { }

        public override void Reverse()
        {
            //throw new NotImplementedException();
        }

        public override void Run()
        {
            //Process only if Plesk license removal is added to the queue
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
