using Aruba.Business.ReadModel.CONNECTIVITY.Egon;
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
    public class OPCloudDcsServerPostReboot : OperationBase<DTO.CloudDcsServerPostRebootParameter, bool, NullWorkflowOperationValidator<DTO.CloudDcsServerPostRebootParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCloudDcsServerPostReboot(DTO.CloudDcsServerPostRebootParameter parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            DoParameterValidation();

            var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            var cReadModel = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);


            var serverDetails = tReadModel.GetDedicatedServerDetails(Parameter.ServiceId);
            List<int> articlesId = tReadModel.GetDedicatedServerArticles(Parameter.ServiceId);

            if (cReadModel.IsManagedServer(articlesId))
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_REBOOT_MANAGED);
            }

            if (cReadModel.IsWebMatrixServer(articlesId))
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_REBOOT_WEBMATRIX);
            }

            if (serverDetails != null)
            {
                if (serverDetails.DateOffLine != null)
                {
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_REBOOT_OFFLINE);
                }

                if (tReadModel.IsServerRestarting(Parameter.ServiceId, 1))
                {
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_REBOOT_REBOOT_IN_PROGRESS);
                }

                if (serverDetails != null && serverDetails.DateOffLine?.Date < DateTime.Now.Date)
                {
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_REBOOT_SERVICE_EXPIRED);
                }
            }

            if (!Parameter.CheckOnly)
            {
                tReadModel.AddRestartRequest(Parameter.ServiceId, 1, Parameter.ClientIP, Parameter.UserName);
            }

        }

        public override void Reverse()
        {

        }

        private void DoParameterValidation()
        {
            if (string.IsNullOrEmpty(Parameter.ClientIP))
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_REBOOT_CLIENTIP_MISSING);
            }
        }
    }
}
