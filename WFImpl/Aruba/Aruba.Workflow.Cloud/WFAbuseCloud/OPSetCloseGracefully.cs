using Aruba.Interfaces.Cloud;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class OPSetCloseGracefully : OperationBase<DTO.AbuseCloud, int, NullWorkflowOperationValidator<DTO.AbuseCloud>>
    {
        public OPSetCloseGracefully(DTO.AbuseCloud parameter) : base(parameter)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var request = this.Parameter;
            var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);

            var a = readModel.GetAbuseCloud(new DTO.GetAbuseCloudRequest() { IDSegnalazione = request.IDSegnalazione }).Items[0];



            Business.ReadModel.CloudUser user = null;
            var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            if (a.UserID.HasValue)
            {
                var wsAdminInterface = new WsAdminReadInterface();
                try
                {
                    user = wsAdminInterface.GetCloudUserByID(a.UserID.Value);
                }
                catch
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GET_CLOUD_USER);
                }

                if (user != null)
                    switch (user.Status)
                    {
                        case Business.ReadModel.Enums.CloudUserStatus.Suspended:
                            cloudModelInterface.SetUserStatus(a.UserID.Value,
                                ServiceReferences.WsAdminService.AdminStatus.Active);
                            break;
                    }
            }

            if (a.DataCancellazione.HasValue || !a.DataInvioMailAbuso.HasValue || user.Status == CloudUserStatus.Deleted)
            {
                throw new WorkflowOperationException(MessageCodesCloud
                    .VLD_CLOUD_ABUSE_WRONG_STATE
                    .AddPar($"DataCancellazione : {a.DataCancellazione?.ToShortDateString()}, DataInvioMailAbuso : {a.DataInvioMailAbuso}, DataInvioMailAbuso : {user?.Status.ToString()}"));
            }

            //riattivazione VM
            Business.ReadModel.AbuseIPAddressModel ip = null;
            if (a.Ips != null)
            {
                ip = a.Ips.FirstOrDefault();
            }
            if (ip != null)
            {
                cloudModelInterface.UnlockVirtualMachine(a.Operatore,
                    string.Format("VM unlocked due to positive closure of abuse report id: {0}", a.IDSegnalazione),
                    ip.IPAddress,
                    ip.DataCenter,
                    ip.VMUniqueName,
                    a.UserID);
            }

            //Spostato in WF asincrono
            //if (a.AskmeTicketID.HasValue)
            //{
            //    ASKME_ModelInterface askmeModelInterface = new ASKME_ModelInterface(UserContext);
            //    askmeModelInterface.Chiusura(a.AskmeTicketID.Value, false, false);
            //}

            a.IDStatoSegnalazione = 5; //Chiusa Positivo (riattiva l'utente)
            cloudModelInterface.UpdateAbuseCloud(a);
        }
    }
}