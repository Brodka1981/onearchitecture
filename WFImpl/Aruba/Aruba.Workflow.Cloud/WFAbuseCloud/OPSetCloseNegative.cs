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
    public class OPSetCloseNegative : OperationBase<DTO.AbuseCloud, int, NullWorkflowOperationValidator<DTO.AbuseCloud>>
    {
        public OPSetCloseNegative(DTO.AbuseCloud parameter) : base(parameter)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse()
        { }

        public override void Run()
        {
            var request = this.Parameter;
            var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
            var techno = new TECHNO_CLOUD_ModelInterface(this.UserContext);

            var a = readModel.GetAbuseCloud(new DTO.GetAbuseCloudRequest() { IDSegnalazione = request.IDSegnalazione }).Items[0];

            if (a.DataCancellazione.HasValue || !a.DataInvioMailAbuso.HasValue)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_WRONG_STATE.AddPar($"DataCancellazione : {a.DataCancellazione?.ToShortDateString()}, DataInvioMailAbuso : {a.DataInvioMailAbuso}"));

            // DELETING CLOUD SERVICE AND CLOUD USER 
            var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            if (a.UserID.HasValue)
            {
                var cc = readModel.GetClodComputingByIDLogin(a.IDLogin).FirstOrDefault();
                if (cc != null)
                {
                    var credentialCompanyID = cc.ParentCompanyId.HasValue ? cc.ParentCompanyId : cc.CompanyID;
                    if (cc.UserID.HasValue && credentialCompanyID.HasValue)
                    {
                        var wsAdminInterface = new WsAdminReadInterface();
                        Business.ReadModel.CloudUser user = null;
                        try
                        {
                            user = wsAdminInterface.GetCloudUserByID(cc.UserID.Value);
                        }
                        catch
                        {
                            //se l'utente non esiste
                        }
                        if (user != null && user.Status != CloudUserStatus.Deleted)
                        {
                            if (user.Status != CloudUserStatus.Suspended)
                            {
                                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_USER_WRONG_STATE.AddPar($"UserID : {user.ID.ToString()}, Username : {user.Username}"));
                            }
                            cloudModelInterface.DeleteCloudUser(cc.UserID.Value, credentialCompanyID.Value);
                        }
                    }
                    techno.DeactivateCloudService(cc.IDCloudComputing,
                        $"Deactivate Cloud Service operation from abuse report id : {a.IDSegnalazione} and askme ticketid {a.AskmeTicketID}",
                        a.Operatore);
                }
            }

            //spostato in WF asincrono
            //if (a.AskmeTicketID.HasValue)
            //{
            //    ASKME_ModelInterface askmeModelInterface = new ASKME_ModelInterface(UserContext);
            //    askmeModelInterface.Chiusura(a.AskmeTicketID.Value, false, false);
            //}

            a.IDStatoSegnalazione = 6; //Chiusa Negativo(cancellazione utente)
            cloudModelInterface.UpdateAbuseCloud(a);
        }
    }
}
