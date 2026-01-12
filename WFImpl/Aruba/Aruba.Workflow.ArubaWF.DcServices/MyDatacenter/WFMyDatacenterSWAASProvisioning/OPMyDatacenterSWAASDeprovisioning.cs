using Aruba.Business.ReadModel.SDN;
using Aruba.Interfaces.Helpers.Mail;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterSWAASDeprovisioning : OperationBase<DTO.MyDatacenterSWAASDeprovisioningParameter, ReadModel.MyDatacenterSWAASDeprovisioningResult, NullWorkflowOperationValidator<DTO.MyDatacenterSWAASDeprovisioningParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse() { }

        public OPMyDatacenterSWAASDeprovisioning(DTO.MyDatacenterSWAASDeprovisioningParameter parameter) : base(parameter) { }
        public override void Run()
        {
            try {

                Result = new ReadModel.MyDatacenterSWAASDeprovisioningResult() { 
                    Details = new List<ReadModel.MyDatacenterSWAASDeprovisioningResultDetail>() 
                };

                var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var modelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                var mailInterface = new MailInterface();

                //retrieve paid servers that have to be processed for deprovisioning
                var swaasToBeDeprovisioned = readModelInterface.GetSWAASToBeDeprovisioned(Parameter.DaysFromExpirationToSwitchOFFLINE + Parameter.DaysFromOfflineToSwitchDELETION);

                foreach (var swaas in swaasToBeDeprovisioned) {

                    try {

                        var processActionMsg = "";

                        //check if server is offline && notification was sent
                        if (swaas.Staccato && swaas.DataOffline >= swaas.DataScadenza.Value.Date) {
                            // --> deletion enqueuing path

                            //check if it's been offline-days + deletion-days offsets from expiration date
                            var deletionDaysOffset = new TimeSpan(Parameter.DaysFromExpirationToSwitchOFFLINE + Parameter.DaysFromOfflineToSwitchDELETION, 0, 0, 0);
                            var daysToDeletion = deletionDaysOffset.Days - (DateTime.Now.Date - swaas.DataScadenza.Value.Date).Days;

                            if (daysToDeletion <= 0) {

                                //enqueue request into provisioning queue as deletion req
                                //--> and deactivate switch so the user cannot renew anymore
                                modelInterface.EnqueueMyDatacenterSWAASProvisioningRequest(swaas.IdSwitch, null, DTO.Enums.SwitchSWAASProvisioningType.Delete);

                                processActionMsg = $"Swaas has been enqueued for provisioning-deletion process.";
                            }
                            else {
                                processActionMsg = $"Swaas {swaas.IdSwitch} is offline. There are {daysToDeletion} days left until the deletion process.";
                            }
                        }
                        else {
                            // --> shut-off path

                            //check if it's been offline-days offset from expiration date
                            var offlineDaysOffset = new TimeSpan(Parameter.DaysFromExpirationToSwitchOFFLINE, 0, 0, 0);
                            if (DateTime.Now.Date - swaas.DataScadenza.Value.Date >= offlineDaysOffset) {

                                using (var transaction = new TransactionScope()) {

                                    var opLogs = SuspendVirtualNetworksOnSDN(swaas, readModelInterface, modelInterface);

                                    //set offline status on technorail
                                    modelInterface.SetServerDedicatiSwitchOffline(swaas.IdSwitch);

                                    processActionMsg = $"Swaas is offline.\r\n{opLogs}";//and notification has been sent to the user.";

                                    transaction.Complete();
                                }
                            }
                        }

                        Result.Details.Add(new ReadModel.MyDatacenterSWAASDeprovisioningResultDetail() {
                            ServiceId = swaas.IdSwitch,
                            Success = true,
                            ProcessAction = processActionMsg
                        });
                    }
                    catch (Exception ex) {
                        Result.Details.Add(new ReadModel.MyDatacenterSWAASDeprovisioningResultDetail() {
                            ServiceId = swaas.IdSwitch,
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

        private StringBuilder SuspendVirtualNetworksOnSDN(ReadModel.MyDatacenterSWAASToBeDeprovisioned swaas, TECHNO_SERV_ReadModelInterface readModelInterface, TECHNO_SERV_ModelInterface modelInterface)
        {
            //retrieve virtual networks from sdn
            var userNetworks = readModelInterface.GetSWAASVirtualNetworks(swaas.Username).Where(sw => sw.Status == SDNVirtualNetworkStatus.Active).ToList();

            var operationLogs = new StringBuilder("Following user VIRTUAL-NETWORKS have been requested for suspending:");
            foreach (var network in userNetworks) {
                if (network.Status == SDNVirtualNetworkStatus.Active) {
                    //execute reactivation on SDN systems
                    var resp = modelInterface.SuspendSwaasVirtualNetwork(network.NetworkId, swaas.Username);
                    if (string.IsNullOrEmpty(resp.OperationId?.OperationId) || (resp.Error != null && resp.Error.Status != 0)) {
                        throw new Exception($"VIRTUAL-NETWORKS suspending api failed. Virtual Network: {network.FriendlyName} - id: {network.NetworkId} - Api Error Status: {resp.Error?.Status} - Api Error Descr: {resp.Error?.Title} - {resp.Error?.Detail} - {resp.Error?.ErrorInfo} - TraceId: {resp.Error?.TraceId} - OperationId: {resp.OperationId?.OperationId}.");
                    }
                    operationLogs.AppendLine($"\r\nNetwork: {network.FriendlyName} - id: {network.NetworkId} - OperationId: {resp.OperationId?.OperationId}");
                }
            }

            return operationLogs;
        }
    }
}
