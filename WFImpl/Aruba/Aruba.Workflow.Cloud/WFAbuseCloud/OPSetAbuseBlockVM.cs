using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPSetAbuseBlockVM : OperationBase<DTO.SetAbuseBlockVMRequest, DTO.SetAbuseBlockVMRequestResult, NullWorkflowOperationValidator<DTO.SetAbuseBlockVMRequest>>
    {
        private StringBuilder _report;

        public OPSetAbuseBlockVM(DTO.SetAbuseBlockVMRequest parameter) : base(parameter)
        {
            this._report = new StringBuilder();
        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            AbuseIPAddressModel ip = null;
            AbuseCloudModel segnalazione = null;
            try
            {
                Result = new DTO.SetAbuseBlockVMRequestResult(false, string.Empty);
                var request = this.Parameter;
                _report.AppendFormat("Blocking AbuseVM. AbuseID: {0}{1}{1}", request.IDSegnalazione, Environment.NewLine);
                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                var model = new TECHNO_CLOUD_ModelInterface(this.UserContext);

                var segnalazioni = readModel.GetAbuseCloud(new DTO.GetAbuseCloudRequest() { IDSegnalazione = request.IDSegnalazione });
                if (segnalazioni.TotalItems == 0)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SET_BLOCKVM_ID_SEGNALAZIONE_NOT_VALID);

                segnalazione = segnalazioni.Items.First();
                if (segnalazione.Ips != null)
                {
                    ip = segnalazione.Ips.FirstOrDefault();
                }
                Result.Result = false;
                if (ip != null)
                {
                    _report.AppendFormat("Blocking AbuseVM. AbuseID: {0}, VMIp: {1}{2}{2}", request.IDSegnalazione, ip.IPAddress, Environment.NewLine);

                    model.LockVirtualMachine(segnalazione.Operatore,
                        string.Format("VM Locked by Abusi id: {0}", segnalazione.IDSegnalazione),
                        ip.IPAddress,
                        ip.DataCenter,
                        ip.VMUniqueName,
                        segnalazione.UserID, true);
                    _report.AppendFormat("Blocked AbuseVM. AbuseID: {0}, VMIp: {1}{2}{2}", request.IDSegnalazione, ip.IPAddress, Environment.NewLine);
                    //Send notification using AskMe
                    Result.Result = !segnalazione.AskmeTicketID.HasValue;
                    if (segnalazione.AskmeTicketID.HasValue)
                    {
                        _report.AppendFormat("Blocked AbuseVM. AbuseID: {0}, VMIp: {1}, AskMeId: {2}{3}{3}", 
                            request.IDSegnalazione, 
                            ip.IPAddress, 
                            segnalazione.AskmeTicketID.Value, 
                            Environment.NewLine);
                    }
                    Result.Report = _report.ToString();

                    //Update segnalazione
                    if (request.UpdateAbuseStatus)
                    {
                        segnalazione.IDStatoSegnalazione = (int)CloudAbuseStatus.LockVM;
                        model.UpdateAbuseCloud(segnalazione);
                    }
                }
            }
            catch (WorkflowOperationException e)
            {
                Result.Result = false;
                Result.Report = _report.ToString();
                string ipIPAddress = ip == null ? "-" : ip.IPAddress;
                string segnalazioneIDSegnalazione = segnalazione == null ? "-" : segnalazione.IDSegnalazione.ToString();
                throw new WorkflowOperationException(
                    MessageCodesNotification.ERR_CLOUD_ABUSE_SET_BLOCKVM_ERROR.AddPar(ipIPAddress, segnalazioneIDSegnalazione, e.ToString()), e);
            }
            catch (Exception e)
            {
                Result.Result = false;
                Result.Report = _report.ToString();
                string ipIPAddress = ip == null ? "-" : ip.IPAddress;
                string segnalazioneIDSegnalazione = segnalazione == null ? "-" : segnalazione.IDSegnalazione.ToString();
                throw new WorkflowOperationException(
                    MessageCodesNotification.ERR_CLOUD_ABUSE_SET_BLOCKVM_ERROR.AddPar(ipIPAddress, segnalazioneIDSegnalazione, e.ToString()), e);
            }
        }
    }
}
