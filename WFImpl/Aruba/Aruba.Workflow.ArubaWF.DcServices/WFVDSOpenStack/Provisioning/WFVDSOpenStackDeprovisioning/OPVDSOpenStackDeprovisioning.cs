using System;
using System.Collections.Generic;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences.WsAdminService;
using System.Transactions;
using Aruba.Business.ReadModel.Enums;
using Aruba.Technorail.DAL;

using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack
{
    /// <summary>
    /// Put VDS-OpenStack server offline and enqueues for deletion
    /// </summary>
    public class OPVDSOpenStackDeprovisioning : OperationBase<DTO.VDSOpenStackDeprovisioningParameter, ReadModel.VDSOpenStackDeprovisioningResult, NullWorkflowOperationValidator<DTO.VDSOpenStackDeprovisioningParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public override void Reverse() { }

        public OPVDSOpenStackDeprovisioning(DTO.VDSOpenStackDeprovisioningParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try {
                Result = new ReadModel.VDSOpenStackDeprovisioningResult() { Details = new List<ReadModel.VDSOpenStackDeprovisioningResultDetail>() };

                var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var modelInterface = new TECHNO_SERV_ModelInterface(UserContext);

                WsAdminClient wsAdminService = null;

                //retrieve paid servers that have to be processed for deprovisioning
                var vdsToBeDeprovisioned = readModelInterface.GetVDSOpenStackServersToBeDeprovisioned();


                foreach (var vds in vdsToBeDeprovisioned) {

                    try {

                        var processActionMsg = "";

                        //check if server is offline && notification was sent
                        if (vds.ServerStaccato.HasValue && vds.ServerStaccato.Value && vds.DataOffline >= vds.DataScadenza.Value.Date) {
                          // --> deletion enqueuing path

                            //check if it's been offline-days + deletion-days offsets from expiration date
                            var deletionDaysOffset = new TimeSpan(Parameter.DaysFromExpirationToServerOFFLINE + Parameter.DaysFromOfflineToServerDELETION, 0,0,0);
                            var daysToDeletion = deletionDaysOffset.Days - (DateTime.Now.Date - vds.DataScadenza.Value.Date).Days;
                            
                            if (daysToDeletion <= 0) {
                                
                                //enqueue request into provisioning queue as deletion req
                                modelInterface.EnqueueNewVDSOpenStackProvisioning(vds.IDServerDedicato, null, null, null, DTO.Enums.VDSOpenStackPendingsProvisioningType.Delete);

                                processActionMsg = $"Server has been enqueued for provisioning-deletion process.";
                            }
                            else {
                                processActionMsg = $"Server {vds.IDServerDedicato} is offline. There are {daysToDeletion} days left until the server deletion process.";
                            }
                        }
                        else { 
                          // --> shut-off path

                            //check if it's been offline-days offset from expiration date
                            var offlineDaysOffset = new TimeSpan(Parameter.DaysFromExpirationToServerOFFLINE, 0,0,0);
                            if(DateTime.Now.Date - vds.DataScadenza.Value.Date >= offlineDaysOffset) {

                                //instantiate/validate WsAdmin service with VDSOpenStack credentials
                                wsAdminService = modelInterface.GetCloudVDSOpenStackWsAdminInstance(wsAdminService);

                                //instantiate/validate WsEndUser service to get customer authentication token
                                var wsEndUser = readModelInterface.GetCloudVDSOpenStackWsEndUserInstance(vds.CloudUserid.Value, vds.CloudUsername, wsAdminService, ClientIP);

                                //check if the server is running
                                var vdsOpenStackServerFromCloud = readModelInterface.GetCloudVDSOpenStackServerDetails(vds.CloudServerId.Value, vds.CloudUserid.Value, vds.CloudUsername, wsEndUser, wsAdminService, ClientIP);
                                if (vdsOpenStackServerFromCloud.ServerStatus == CloudServerStatus.Running) {

                                    modelInterface.PowerOffCloudVDSOpenStackServer(vds.CloudServerId.Value, vds.CloudUserid.Value, vds.CloudUsername, wsEndUser, wsAdminService, ClientIP);
                                    processActionMsg = $"Server has been succesfully requested for shutoff on cloud";
                                }
                                else {

                                    using (var transaction = new TransactionScope()) {

                                        //set offline status on technorail
                                        modelInterface.SetVDSOpenStackOfflineStatus(vds.IDServerDedicato);

                                        processActionMsg = "Server is offline";

                                        try {
                                            //send the user notification of deactivation and subsequent cancellation of the server
                                            SendDeactivationEmail(vds);
                                            processActionMsg = $"{processActionMsg} and notification has been sent to the user.";
                                        }
                                        catch (Exception ex)
                                        {
                                            processActionMsg = $"{processActionMsg} {ex.Message}";
                                        }

                                        transaction.Complete();
                                    }
                                }
                            }
                        }

                        Result.Details.Add(new ReadModel.VDSOpenStackDeprovisioningResultDetail() {
                            ServerId = vds.IDServerDedicato,
                            Success = true,
                            ProcessAction = processActionMsg
                        });
                    }
                    catch (Exception ex) {
                        Result.Details.Add(new ReadModel.VDSOpenStackDeprovisioningResultDetail() {
                            ServerId = vds.IDServerDedicato,
                            Success = false,
                            Error = ex.Message
                        });
                    }
                }
            }
            catch (WorkflowOperationException wex) {
                throw wex;
            }
            catch (Exception e) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_WF_DEPROVISIONING, e);
            }
        }

        private void SendDeactivationEmail(USP_DedicatedServers_GetVDSOpenStackServersToBeDeprovisioned_Result vds)
        {
            //var deactivationEmailTemplateId = int.Parse(ConfigurationManager.AppSettings["VDSOpenStack.mail.deactivation.templateid"]);
            //var deactivationEmailSender = ConfigurationManager.AppSettings["VDSOpenStack.mail.deactivation.address.from"];
            //var deactivationEmailReplyTo = ConfigurationManager.AppSettings["VDSOpenStack.mail.deactivation.address.replyto"];
            string nomeCognomeOragioneSociale;
            List<NTF.Recipient> recipients = new List<NTF.Recipient>();


            try
            {
                recipients.Add(new NTF.Recipient(vds.Email, NTF.AddressTypes.Mail));

                var datascadenza = vds.DataScadenza.Value.AddDays(36);
                if (vds.Nome != "") { nomeCognomeOragioneSociale = vds.Nome + " " + vds.CognomeRs; }
                else { nomeCognomeOragioneSociale = vds.CognomeRs; }

                var parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("P:LOGIN", vds.Login), //footer parameter

	                new NTF.Parameter("IDORDINE", vds.IdMultiOrdine.TrimEnd()),
                    new NTF.Parameter("NOMESERVER", vds.DedicatedServerName),
                    new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale),
                    new NTF.Parameter("DATASCADENZA36GG", datascadenza.ToString("dd/MM/yyyy")),

                };

                //invio effettivo della mail:
                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.DCSERVICE,
                    notificationType: NTF.NotificationTypes.AvvisoDisattivatoSD,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: vds.CommLanguage
                );
            }
            catch (Exception ex) {
                throw new InvalidOperationException($"Deactivation server notification hasn't been sent. Reason: {ex.Message}", ex);
            }
        }

        #region utils/service
        private string nv(object data) => data?.ToString() ?? "NULL";
        private string nv(DateTime? data) => data?.ToString("yyy-MM-dd HH:mm:ss") ?? "NULL";

        #endregion utils/service
    }
}
