using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.SDN;
using Aruba.Interfaces.Helpers.Mail;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.WsMailService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterSWAASProvisioning : OperationBase<DTO.MyDatacenterSWAASProvisioningParameter, ReadModel.MyDatacenterSWAASProvisioningResult, NullWorkflowOperationValidator<DTO.MyDatacenterSWAASProvisioningParameter>>
    {
        private const string MAX_AVAILABLE_SW = "MAX_AVAILABLE_SW";
        private const string internalmailActivationTemplate = "E' stato attivato il servizio SWAAS relativo all'ordine @IDORDINE@.";

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse() { }

        public OPMyDatacenterSWAASProvisioning(DTO.MyDatacenterSWAASProvisioningParameter parameter) : base(parameter) { }

        public override void Run()
        {

            try {

                Result = new ReadModel.MyDatacenterSWAASProvisioningResult() { Details = new List<ReadModel.MyDatacenterSWAASProvisioningResultDetail>() };

                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                //fetch swaas in the queue 
                var pendingSWAASProvisionings = technoServReadModelInterface.GetPendingMyDatacenterSWAASProvisionings(Parameter.NumMaxRecordsToProvisioning, Parameter.NumMaxRetryProvisioning);


                //cycle on swaas
                foreach (var pendingSw in pendingSWAASProvisionings) {

                    StringBuilder wfStep = null;
                    string processMessageResult = null;

                    try {

                        int pfNewMaxAvailability = 0;
                        DTO.ArubaOrderItem pendingSwItem = null;
                        ReadModel.DedicatedServerSwitchDetailsInfo swaasDet = null;

                        //validates
                        var result = ValidateCurrentPendingRequest(pendingSw, ref pendingSwItem, ref swaasDet, out pfNewMaxAvailability, technoCommReadModelInterface, commReadModelInterface, technoServReadModelInterface, technoServModelInterface);

                        switch (result) {

                            case ValidationResults.ValidRequest:

                                //executes provisioning request
                                processMessageResult = ProcessRequest(pendingSw, pendingSwItem, swaasDet, pfNewMaxAvailability, technoServReadModelInterface, technoServModelInterface, out wfStep);

                                if (processMessageResult == $"{PendingMyDatacenterSWAASProvisioningType.Activation} executed") {
                                    //notify activation to support 
                                    SendInternalActivationEmail(pendingSwItem);
                                }
                                break;

                            case ValidationResults.OrderItemAlreadyEvaded:

                                processMessageResult = $"{pendingSw.ProvisioningType} already executed for order item {pendingSw.IDItems}";
                                technoServModelInterface.EvadeMyDatacenterSWAASProvisioningPendingRequest(pendingSw.PendingMyDatacenterSWAASProvisioningId, pendingSw.IDItems, processMessageResult);
                                break;

                            case ValidationResults.TryToDeleteRenewedSwaas:
                                using (var trans =  new TransactionScope()) {
                                    processMessageResult = $"Cannot delete swaas: switch has not expired yet (exp-date: {swaasDet?.ExpiringDate:dd-MM-yyyy}) or it has been renewed.";
                                    technoServModelInterface.ActivateServerDedicatiSwitch(swaasDet.Id);
                                    technoServModelInterface.EvadeMyDatacenterSWAASProvisioningPendingRequest(pendingSw.PendingMyDatacenterSWAASProvisioningId, pendingSw.IDItems, processMessageResult);
                                    trans.Complete();
                                }
                                break;

                            default:
                                throw new Exception("Pending request is invalid");
                        }

                        Result.Details.Add(new ReadModel.MyDatacenterSWAASProvisioningResultDetail() {
                            ServiceId = pendingSw.ServiceId,
                            ProcessAction = processMessageResult,
                            Success = true
                        });
                    }
                    catch (Exception ex) {
                        //Log error in table
                        technoServModelInterface.SetMyDatacenterSWAASProvisioningPendingRequest(pendingSw.PendingMyDatacenterSWAASProvisioningId, DateTime.Now, wfStep?.ToString(), GetAllExcMessage(ex));

                        Result.Details.Add(new ReadModel.MyDatacenterSWAASProvisioningResultDetail() {
                            ServiceId = pendingSw.ServiceId,
                            Success = false,
                            Error = $"{GetAllExcMessage(ex)}\n\nError with stacktrace:\n{ex}"
                        });
                    }
                }
            }
            catch (WorkflowOperationException wex) {
                throw wex;
            }
            catch (Exception e) {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_PROVISIONING, e);
            }
        }

        #region Request Processing
        enum ValidationResults
        {
            ValidRequest,
            OrderItemAlreadyEvaded,
            TryToDeleteRenewedSwaas,
            TryToReactivateExpiredSwaas
        }

        enum ReqProcessingStepStatus
        {
            StopExecution,
            ContinueExecution,
            FulfillRequest
        }


        private ValidationResults ValidateCurrentPendingRequest(ReadModel.PendingMyDatacenterSWAASProvisioning pendingSw, ref DTO.ArubaOrderItem pendingSwItem, ref ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, out int pfNewMaxAvailability, TECHNO_COMM_ReadModelInterface technoCommReadModelInterface, COMM_ReadModelInterface commReadModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface)
        {

            pfNewMaxAvailability = 0;

            switch (pendingSw.ProvisioningType) {

                case PendingMyDatacenterSWAASProvisioningType.Activation:
                case PendingMyDatacenterSWAASProvisioningType.Upgrade:

                    //retrieve order-item from db
                    if (!pendingSw.OrderId.HasValue) {
                        throw new Exception("OrderID cannot be null!");
                    }
                    pendingSwItem = technoCommReadModelInterface.GetOrderItemsByOrderID(pendingSw.OrderId.Value)?.FirstOrDefault(item => item.ItemsID == pendingSw.IDItems);
                    if (pendingSwItem == null) {
                        throw new Exception($"Order {pendingSw.OrderId} or Item {pendingSw.IDItems} not found!");
                    }

                    //if order item is already evaded exit processing the request
                    if (pendingSwItem.EvadedFlag.HasValue && pendingSwItem.EvadedFlag.Value) {
                        return ValidationResults.OrderItemAlreadyEvaded;
                    }

                    //retrieve order item swaas size from commsys
                    var commItemProduct = commReadModelInterface.GetProductByTechnorailArticleId(pendingSwItem.ArticleID.Value);
                    pfNewMaxAvailability = int.Parse(commReadModelInterface.GetProductFeatures(commItemProduct?.ProductCode)?.FirstOrDefault(pf => pf.ProductFeatureCode == MAX_AVAILABLE_SW)?.Value ?? "0");
                    if (pfNewMaxAvailability == 0) {
                        throw new Exception($"Invalid new Swaas size value: the product feature {MAX_AVAILABLE_SW} hasn't been set for product {commItemProduct?.ProductCode}.");
                    }

                    //validate upgrade requests (swaas size for the current order)
                    if (pendingSw.ProvisioningType == PendingMyDatacenterSWAASProvisioningType.Upgrade) {

                        //retrieve switch detail
                        swaasDet = RetrieveSwaasDetails(pendingSw, technoServReadModelInterface);

                        //retrieve current active swaas size 
                        var commSwaasActiveProduct = commReadModelInterface.GetProductByTechnorailArticleId(swaasDet.ArticleID);
                        var pfOldMaxAvailability = int.Parse(commReadModelInterface.GetProductFeatures(commSwaasActiveProduct?.ProductCode)?.FirstOrDefault(pf => pf.ProductFeatureCode == MAX_AVAILABLE_SW)?.Value ?? "0");
                        if (pfNewMaxAvailability <= pfOldMaxAvailability) {
                            throw new Exception("Invalid new Swaas size value: old value is greater or equal.");
                        }
                    }

                    break;

                case PendingMyDatacenterSWAASProvisioningType.Delete:
                case PendingMyDatacenterSWAASProvisioningType.ReactivationOnSDN:

                    //retrieve switch detail
                    swaasDet = RetrieveSwaasDetails(pendingSw, technoServReadModelInterface, true);

                    if (pendingSw.ProvisioningType == PendingMyDatacenterSWAASProvisioningType.Delete) {
                        //check exp-date and exit processing the request if current swaas isn't expired yet (eg renew paid after enqueing for cancellation)
                        if (swaasDet.ExpiringDate.Value.Date > DateTime.Now.Date
                            && !swaasDet.Spianato //<--avoids to not process requests forced by intranet
                            ) {
                            return ValidationResults.TryToDeleteRenewedSwaas;
                        }
                    }
                    else
                    if (pendingSw.ProvisioningType == PendingMyDatacenterSWAASProvisioningType.ReactivationOnSDN) {
                        //check exp-date and exit processing the request if current swaas is expired
                        if (swaasDet.ExpiringDate.Value.Date <= DateTime.Now.Date) {
                            throw new Exception($"Cannot reactivate swaas: switch is expired (exp-date: {swaasDet?.ExpiringDate:dd-MM-yyyy}).");
                        }
                    }
                    break;

                default:
                    throw new Exception($"Unexpected provisioning type: {pendingSw.ProvisioningType}");
            }

            return ValidationResults.ValidRequest;
        }

        private string ProcessRequest(ReadModel.PendingMyDatacenterSWAASProvisioning pendingSw, DTO.ArubaOrderItem pendingSwItem, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, int pfNewMaxAvailability, TECHNO_SERV_ReadModelInterface technoServReadModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface, out StringBuilder wfStep)
        {
            wfStep = null;
            bool canFulfill = false; //each provisioning flow need to specify when fulfill/evade its request

            //start transaction
            using (var trans = new TransactionScope()) {

                //evaluate provisioning type
                switch (pendingSw.ProvisioningType) {

                    case PendingMyDatacenterSWAASProvisioningType.Activation:           //ACTIVATE SWITCH ON TECHNORAIL

                        //activate switch + set expiring date
                        technoServModelInterface.ActivateServerDedicatiSwitch(pendingSw.ServiceId, pendingSwItem.Duration, true);

                        //set maxAvailability
                        technoServModelInterface.SetSWAAS(pendingSw.ServiceId, pfNewMaxAvailability);

                        canFulfill = true;
                        break;

                    case PendingMyDatacenterSWAASProvisioningType.Upgrade:              //UPGRADE SWITCH ON TECHNORAIL

                        //evaluate adjustment months
                        var hlp = new MyDatacenterOrderHelper(null, null, null, null);
                        var adjstMonths = hlp.GetMissingMonthsToExpirationDate(swaasDet.ExpiringDate.Value);

                        //update articleid + update expiring date
                        technoServModelInterface.UpdateServerDedicatiSwitch(pendingSw.ServiceId, pendingSwItem.ArticleID, pendingSwItem.Duration - adjstMonths, pendingSw.IDItems);

                        //update maxAvailability
                        technoServModelInterface.SetSWAAS(pendingSw.ServiceId, pfNewMaxAvailability);

                        canFulfill = true;
                        break;

                    case PendingMyDatacenterSWAASProvisioningType.Delete:               //DEACTIVATE AND DELETE SWITCH ON SDN & TECHNORAIL

                        //retrieve virtual networks from sdn
                        var vnets = InitVirtualNetworksRepository(swaasDet, technoServReadModelInterface);

                        //step 1: user virtual networks resources cancellation
                        var execStatus =
                        ExecuteDelete_FirstStep(ref wfStep, vnets, swaasDet, technoServReadModelInterface, technoServModelInterface);
                        if (execStatus == ReqProcessingStepStatus.StopExecution) {
                            break;
                        }

                        //step 2: user virtual networks cancellation
                        execStatus =
                        ExecuteDelete_SecondStep(ref wfStep, vnets, swaasDet, technoServReadModelInterface, technoServModelInterface);
                        if (execStatus == ReqProcessingStepStatus.StopExecution) {
                            break;
                        }

                        //step 3: switch cancellation on technorail and deprovisioning request fulfillment
                        execStatus =
                        ExecuteDelete_ThirdStep(ref wfStep, swaasDet, technoServModelInterface);
                        if (execStatus == ReqProcessingStepStatus.FulfillRequest) {
                            canFulfill = true;
                        }
                        break;

                    case PendingMyDatacenterSWAASProvisioningType.ReactivationOnSDN:    //REACTIVE ON SDN

                        //retrieve virtual networks from sdn
                        var userSuspendedNetworks = technoServReadModelInterface.GetSWAASVirtualNetworks(swaasDet.SwaasUsername)
                            .Where(sw => sw.Status == SDNVirtualNetworkStatus.Suspended 
                            || sw.Status == SDNVirtualNetworkStatus.Desuspending
                            || sw.Status == SDNVirtualNetworkStatus.Suspending).ToList();

                        //step 1: user virtual networks reactivation
                        var execReactStatus =
                        ExecuteReactivation_FirstStep(ref wfStep, userSuspendedNetworks, swaasDet, technoServModelInterface);
                        if (execReactStatus == ReqProcessingStepStatus.StopExecution) {
                            break;
                        }

                        //step 2: reset switch offline status and request fulfillment
                        execReactStatus =
                        ExecuteReactivation_SecondStep(ref wfStep, swaasDet, technoServModelInterface);
                        if (execReactStatus == ReqProcessingStepStatus.FulfillRequest) {
                            canFulfill = true;
                        }
                        break;
                }

                //close current provisioning session
                if (canFulfill) {
                    //set processed pending queue swaas and eventually evade order-item if exists one
                    technoServModelInterface.EvadeMyDatacenterSWAASProvisioningPendingRequest(pendingSw.PendingMyDatacenterSWAASProvisioningId, pendingSw.IDItems, wfStep?.ToString());
                }
                else {
                    //allow to execute other steps for the current provisioning request
                    technoServModelInterface.SetMyDatacenterSWAASProvisioningPendingRequest(pendingSw.PendingMyDatacenterSWAASProvisioningId, DateTime.Now, wfStep?.ToString());
                }

                //close transaction
                trans.Complete();
            }

            return wfStep?.ToString() ?? $"{pendingSw.ProvisioningType} executed";
        }

        private ReadModel.DedicatedServerSwitchDetailsInfo RetrieveSwaasDetails(ReadModel.PendingMyDatacenterSWAASProvisioning pendingSw, TECHNO_SERV_ReadModelInterface technoServReadModelInterface, bool returnNotActiveSwitch = false)
        {
            ReadModel.DedicatedServerSwitchDetailsInfo swaasDet = technoServReadModelInterface.GetDedicatedServerSwitchDetails(pendingSw.ServiceId, returnNotActiveSwitch);
            if (swaasDet == null) {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(pendingSw.ServiceId, MyDatacenterModuleType.Switch));
            }
            if (!swaasDet.ExpiringDate.HasValue) {
                throw new Exception($"Switch {pendingSw.ServiceId}: ExpiringDate is null.");
            }

            return swaasDet;
        }

        private string GetAllExcMessage(Exception exc)
        {
            return $"{exc.Message}{(exc.InnerException != null ? $" - Inner exc details: {GetAllExcMessage(exc.InnerException)}" : "")}";
        }

        #endregion Request Processing

        #region Delete switch

        class VirtualNetworksRepository {

            /// <summary>
            /// contains all virtual networks for a given dedicated server switch
            /// </summary>
            public List<SDNVirtualNetworkResponse> AllUserNetworks;
            
            /// <summary>
            /// all user networks with details (e.g. operations, resources, etc)
            /// </summary>
            public List<SDNNetwork> AllUserNetworksDetails;              
            
            /// <summary>
            /// all resources linked to active or suspended networks
            /// </summary>
            public List<SDNResource> AllLinkedResources;                
            
            /// <summary>
            /// cancelled resources for current wf session (first step)
            /// </summary>
            public Dictionary<string, SDNResource> CancelledResources;  
            
            /// <summary>
            /// cancelled networks for current wf session  (second step)
            /// </summary>
            public Dictionary<string, SDNNetwork> CancelledNetworks;    
        }

        private VirtualNetworksRepository InitVirtualNetworksRepository(ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, TECHNO_SERV_ReadModelInterface technoServReadModelInterface) {

            //retrieve all user virtual networks 
            var allUserNetworks = technoServReadModelInterface.GetSWAASVirtualNetworks(swaasDet.SwaasUsername).ToList();

            //init needed execution objects 
            var allLinkedResources = new List<SDNResource>();
            var allActiveNetworks = new List<SDNNetwork>();
            var cancelledResources = new Dictionary<string, SDNResource>();
            var cancelledNetworks = new Dictionary<string, SDNNetwork>();

            return new VirtualNetworksRepository {
                AllUserNetworks = allUserNetworks,
                AllUserNetworksDetails = allActiveNetworks,
                AllLinkedResources = allLinkedResources,
                CancelledResources = cancelledResources,
                CancelledNetworks = cancelledNetworks
            };
        }

        private ReqProcessingStepStatus ExecuteDelete_FirstStep(ref StringBuilder wfStep, VirtualNetworksRepository vnets, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, TECHNO_SERV_ReadModelInterface technoServReadModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface)
        {
            //=>FIRST STEP: RESOURCES CANCELLATION
            wfStep = new StringBuilder("Step 1/3: user virtual networks resources cancellation");

            DeleteResources(vnets, swaasDet, technoServReadModelInterface, technoServModelInterface);

            ThrowIfErrorsInPreviousSession(vnets.AllLinkedResources, swaasDet, ref wfStep); //exc --> exit and remain in this step

            if (AnyCancelledResources(vnets.CancelledResources, ref wfStep)) {
                return ReqProcessingStepStatus.StopExecution;       //exit and remain in this step
            }

            if (AnyDeactivatingResources(vnets.AllLinkedResources, ref wfStep)) {
                return ReqProcessingStepStatus.StopExecution;       //exit and remain in this step
            }

            if (!AllDeactivatedResources(vnets.AllLinkedResources)) {

                //unlikely case: some resources are in an uxpected status: Activating, Reactivating or Suspending
                var text = "Some VNET-RESOURCES on SDN are in unexpected status. They should be cancelled in the next session, otherwise there may be problems on SDN.";
                var operationLogs = new StringBuilder(text);
                operationLogs.AppendLine("\r\nFollowing resources:\r\n");
                foreach (var res in vnets.AllLinkedResources) {
                    operationLogs.AppendLine($"\r\nResource: {res.ResourceName} - Res-Id: {res.ResourceId} - Status: {res.Status}");
                }

                wfStep.AppendLine($"\r\n{text}");
                wfStep.AppendLine(operationLogs.ToString());

                return ReqProcessingStepStatus.StopExecution;       //exit and remain in this step
            }

            return ReqProcessingStepStatus.ContinueExecution;   //go to the second step
            
        }

        private ReqProcessingStepStatus ExecuteDelete_SecondStep(ref StringBuilder wfStep, VirtualNetworksRepository vnets, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, TECHNO_SERV_ReadModelInterface technoServReadModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface)
        {
            //=>SECOND STEP: NETWORKS CANCELLATION
            wfStep = new StringBuilder("Step 2/3: user virtual networks cancellation");
            var swaasUsername = technoServReadModelInterface.GetSwaasUsernameById(swaasDet.Id);


            DeleteNetworks(vnets, swaasDet, technoServModelInterface, swaasUsername);

            ThrowIfErrorsInPreviousSession(vnets.AllUserNetworksDetails, swaasDet, ref wfStep);  //exc --> exit and remain in this step

            if (AnyCancelledNetworks(vnets.CancelledNetworks, ref wfStep)) {
                return ReqProcessingStepStatus.StopExecution;       //exit and remain in this step
            }

            if (AnyDeactivatingNetworks(vnets.AllUserNetworksDetails, ref wfStep)) {
                return ReqProcessingStepStatus.StopExecution;       //exit and remain in this step
            }

            if (!AllDeactivatedNetworks(vnets.AllUserNetworksDetails)) {

                //unlikely case: some networks are in an uxpected status: Activating, Reactivating or Suspending
                var text = "Some VIRTUAL-NETWORKS on SDN are in unexpected status. They should be cancelled in the next session.";
                var operationLogs = new StringBuilder(text);
                operationLogs.AppendLine("\r\nVirtual Networks - id - status:\r\n");
                foreach (var net in vnets.AllUserNetworksDetails) {
                    operationLogs.AppendLine($"\r\nNetwork: {net.FriendlyName} - Net-Id: {net.NetworkId} - Status: {net.Status}");
                }

                wfStep.AppendLine($"\r\n{text}");
                wfStep.AppendLine(operationLogs.ToString());

                return ReqProcessingStepStatus.StopExecution;       //exit and remain in this step
            }

            return ReqProcessingStepStatus.ContinueExecution; //go to the third step
        }

        private ReqProcessingStepStatus ExecuteDelete_ThirdStep(ref StringBuilder wfStep, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, TECHNO_SERV_ModelInterface technoServModelInterface)
        {
            //=>THIRD STEP: SWITCH CANCELLATION AND DEPROV REQ FULFILLMENT
            wfStep = new StringBuilder("Step 3/3: switch cancellation on technorail and deprovisioning request fulfillment");

            //set deletion status on technorail
            technoServModelInterface.DeleteServerDedicatiSwitch(swaasDet.Id);

            //we can now fulfill the request
            return ReqProcessingStepStatus.FulfillRequest;
        }

        #region Resources cancellation
        private void DeleteResources(VirtualNetworksRepository vnets, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, TECHNO_SERV_ReadModelInterface technoServReadModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface)
        {
            //SDN resources cancellation handling
            foreach (var network in vnets.AllUserNetworks) {

                //--> if virtual network status is Active/Suspended:
                //if (network.Status == SDNVirtualNetworkStatus.Active || network.Status == SDNVirtualNetworkStatus.Suspended) {

                    //retrieve current network's resources details
                    var netDetail = technoServReadModelInterface.GetSWAASVirtualNetwork(swaasDet.SwaasUsername, network.NetworkId);

                    vnets.AllUserNetworksDetails.Add(netDetail.Network);

                    foreach (var resource in netDetail.Resources) {

                        vnets.AllLinkedResources.Add(resource);

                        if (resource.Status == SDNResourceStatus.Active || resource.Status == SDNResourceStatus.Suspended || resource.Status == SDNResourceStatus.ActivationFailed) {

                            //execute cancellation on SDN systems
                            var resp = technoServModelInterface.DeleteSwaasVirtualNetworkResource(new SDNDeleteResource { IdResource = resource.ResourceId, IdSwitch = swaasDet.Id, IdVirtualNetwork = network.NetworkId, ResourceName = resource.ResourceName, ResourceType = resource.ResourceType }, swaasDet.SwaasUsername);
                            if (string.IsNullOrEmpty(resp.OperationId?.OperationId) || (resp.Error != null && resp.Error.Status != 0)) {
                                throw new Exception($"VNET-RESOURCES cancel api failed. Virtual Network: {network.FriendlyName} - Net-Id: {network.NetworkId} - Resource: {resource.ResourceName} - Res-Id: {resource.ResourceId} - Api Error Status: {resp.Error?.Status} - Api Error details: {resp.Error?.Title} - {resp.Error?.Detail} - {resp.Error?.ErrorInfo} - TraceId: {resp.Error?.TraceId} - OperationId: {resp.OperationId?.OperationId}");
                            }
                            vnets.CancelledResources.Add(resp.OperationId.OperationId, resource);
                        }
                    }
                //}
            }
        }
        private void ThrowIfErrorsInPreviousSession(List<SDNResource> allLinkedResources, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, ref StringBuilder wfStep)
        {
            //SDN async op errors logs handling
            //if resources with status: DeactivationError/Active 
            if (allLinkedResources.Count > 0 && allLinkedResources.Any(res => res.Status == SDNResourceStatus.Active || res.Status == SDNResourceStatus.Suspended || res.Status == SDNResourceStatus.ActivationFailed)) {

                //--> then retrieve all active and deactivationerror resources list
                var errResources = allLinkedResources.Where(res => res.Status == SDNResourceStatus.Active || res.Status == SDNResourceStatus.Suspended || res.Status == SDNResourceStatus.ActivationFailed).ToList();
                if (errResources.Count > 0) {

                    var hasFailedOps = false;
                    var operationLogs = new StringBuilder();
                    //--> and then retrieve last cancel operation logs for each list's resource and check if failed
                    foreach (var errRes in errResources) {
                        var lastOperation = errRes.Operations.OrderByDescending(op => op.createdAt).Where(op => op.type == "DeleteResource" && op.createdAt > swaasDet.ExpiringDate).FirstOrDefault();
                        if (lastOperation != null && (lastOperation.status == "ProcessingError" || lastOperation.status == "NotProcessed")) {
                            hasFailedOps = true;
                            operationLogs.AppendLine($"\r\nResource: {errRes.ResourceName} - VlanId: {errRes.VlanId} - OperationId: {lastOperation.id} - Date: {lastOperation.createdAt.ToString("dd-MM-yyyy HH:mm:ss")} - Oper Error Status: {lastOperation.status} - Oper Error details: {lastOperation.responseErrorCode} - {lastOperation.responseErrorMessage}.");
                        }
                    }

                    //if failed cancel operations:
                    if (hasFailedOps) {
                        //--> EXIT with the message:
                        var text = "Some async operations started in the previous wf session for VNET-RESOURCES cancellation failed. In this session they have been retried.";
                        wfStep.AppendLine($"\r\n{text}");

                        //...and the logs list for each resource
                        var errorMsg = new StringBuilder(text);
                        errorMsg.AppendLine("\r\nFailed operations logs list:");
                        errorMsg.AppendLine($"\r\n{operationLogs.ToString()}");

                        throw new Exception(errorMsg.ToString());
                    }
                }
            }
        }
        private bool AnyCancelledResources(Dictionary<string, SDNResource> cancelledResources, ref StringBuilder wfStep)
        {
            //if there are resources have been requested for cancellation on SDN in this session
            if (cancelledResources.Any()) {
                //--> EXIT whit success status (but without evade current request) and message:
                var operationLogs = new StringBuilder("Following VNET-RESOURCES resources have been requested for cancellation:");
                foreach (var res in cancelledResources) {
                    operationLogs.AppendLine($"\r\nResource: {res.Value.ResourceName} - Res-Id: {res.Value.ResourceId} - OperationId: {res.Key}");
                }
                wfStep.AppendLine($"\r\n{operationLogs.ToString()}");
                return true;
            }
            return false;
        }
        private bool AnyDeactivatingResources(List<SDNResource> allLinkedResources, ref StringBuilder wfStep)
        {
            if (allLinkedResources.Any(res => res.Status == SDNResourceStatus.Deactivating)) {
                //--> EXIT whit success status (but without evade current request) and message:
                wfStep.AppendLine("\r\nSome VNET-RESOURCES requested for cancellation on SDN are in Deactivating status yet. They should be cancelled in the next session, otherwise there may be problems on SDN.");
                return true;
            }
            return false;
        }
        private bool AllDeactivatedResources(List<SDNResource> allLinkedResources)
        {
            //if all resource have been succesfully cancelled on SDN then go to the second step
            if (allLinkedResources.Count == 0 || allLinkedResources.All(res => res.Status == SDNResourceStatus.Deactivated)) {
                return true;
            }
            return false;
        }

        #endregion Resources cancellation

        #region Networks cancellation

        private static void DeleteNetworks(VirtualNetworksRepository vnets, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, TECHNO_SERV_ModelInterface technoServModelInterface, string swaasUsername)
        {
            //SDN networks cancellation handling
            foreach (var network in vnets.AllUserNetworksDetails) {
                if (network.Status == SDNVirtualNetworkStatus.Active || network.Status == SDNVirtualNetworkStatus.Suspended || network.Status == SDNVirtualNetworkStatus.ActivationFailed) {
                    //execute cancellation on SDN systems
                    var resp = technoServModelInterface.DeleteSwaasVirtualNetwork(network.NetworkId, swaasUsername);/* (new SDNDeleteVirtualNetworkResource { IdSwitch = swaasDet.Id, IdVirtualNetwork = network.NetworkId });*/
                    if (string.IsNullOrEmpty(resp.OperationId?.OperationId) || (resp.Error != null && resp.Error.Status != 0)) {
                        throw new Exception($"VIRTUAL-NETWORKS cancel api failed. Virtual Network: {network.FriendlyName} - id: {network.NetworkId} - Api Error Status: {resp.Error?.Status} - Api Error Descr: {resp.Error?.Title} - {resp.Error?.Detail} - {resp.Error?.ErrorInfo} - TraceId: {resp.Error?.TraceId} - OperationId: {resp.OperationId?.OperationId}.");
                    }
                    vnets.CancelledNetworks.Add(resp.OperationId.OperationId, network);
                }
            }
        }

        private static void ThrowIfErrorsInPreviousSession(List<SDNNetwork> allUserNetworksDetails, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, ref StringBuilder wfStep)
        {
            //SDN async op errors logs handling
            //if networks with status: DeactivationError/Active 
            if (allUserNetworksDetails.Count > 0 && allUserNetworksDetails.Any(net => net.Status == SDNVirtualNetworkStatus.Active || net.Status == SDNVirtualNetworkStatus.Suspended || net.Status == SDNVirtualNetworkStatus.ActivationFailed)) {

                //--> then retrieve all active and deactivationerror network list
                var errNetworks = allUserNetworksDetails.Where(net => net.Status == SDNVirtualNetworkStatus.Active || net.Status == SDNVirtualNetworkStatus.Suspended || net.Status == SDNVirtualNetworkStatus.ActivationFailed).ToList();
                if (errNetworks.Count > 0) {

                    var hasFailedOps = false;
                    var operationLogs = new StringBuilder();
                    //--> and then retrieve last cancel operation logs for each list's netowrk and check if failed
                    foreach (var errNet in errNetworks) {
                        var lastOperation = errNet.Operations.OrderByDescending(op => op.createdAt).Where(op => op.type == "DeleteNetwork" && op.createdAt > swaasDet.ExpiringDate).FirstOrDefault();
                        if (lastOperation != null && (lastOperation.status == "ProcessingError" || lastOperation.status == "NotProcessed")) {
                            hasFailedOps = true;
                            operationLogs.AppendLine($"\r\nNetwork: {errNet.FriendlyName} - id: {errNet.NetworkId} - OperationId: {lastOperation.id} - Date: {lastOperation.createdAt.ToString("dd-MM-yyyy HH:mm:ss")} - Oper Error Status: {lastOperation.status} - Oper Error details: {lastOperation.responseErrorCode} - {lastOperation.responseErrorMessage}.");
                        }
                    }

                    //if failed cancel operations:
                    if (hasFailedOps) {
                        //--> EXIT with the message:
                        var text = "Some async operations started in the previous wf session for VIRTUAL-NETWORKS cancellation failed. In this session they have been retried.";
                        wfStep.AppendLine($"\r\n{text}");

                        //...and the logs list for each resource
                        var errorMsg = new StringBuilder(text);
                        errorMsg.AppendLine("\r\nFailed operations logs list:");
                        errorMsg.AppendLine($"\r\n{operationLogs.ToString()}");

                        throw new Exception(errorMsg.ToString());
                    }
                }
            }
            //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//
        }
        private bool AnyCancelledNetworks(Dictionary<string, SDNNetwork> cancelledNetworks, ref StringBuilder wfStep)
        {
            //if there are networks have been requested for cancellation on SDN in this session
            if (cancelledNetworks.Any()) {
                //--> EXIT whit success status (but without evade current request) and message:
                var operationLogs = new StringBuilder("Following user VIRTUAL-NETWORKS have been requested for cancellation:");
                foreach (var net in cancelledNetworks) {
                    operationLogs.AppendLine($"\r\nNetwork: {net.Value.FriendlyName} - id: {net.Value.NetworkId} - OperationId: {net.Key}");
                }
                wfStep.AppendLine($"\r\n{operationLogs.ToString()}");
                return true;
            }

            return false;
        }
        private bool AnyDeactivatingNetworks(List<SDNNetwork> allUserNetworksDetails, ref StringBuilder wfStep)
        {
            if (allUserNetworksDetails.Any(net => net.Status == SDNVirtualNetworkStatus.Deactivating)) {
                //--> EXIT whit success status (but without evade current request) and message:
                wfStep.AppendLine("\r\nSome VIRTUAL-NETWORKS requested for cancellation on SDN are in Deactivating status yet. They should be cancelled in the next session, otherwise there may be problems on SDN.");
                return true;
            }
            return false;
        }
        private bool AllDeactivatedNetworks(List<SDNNetwork> allUserNetworksDetails)
        {
            //if all networks have been succesfully cancelled on SDN then go to the third step: 
            if (allUserNetworksDetails.Count == 0 || allUserNetworksDetails.All(net => net.Status == SDNVirtualNetworkStatus.Deactivated)) {
                return true;
            }
            return false;
        }

        #endregion Networks cancellation

        #endregion delete switch

        #region Reactivation on sdn
        private ReqProcessingStepStatus ExecuteReactivation_FirstStep(ref StringBuilder wfStep, List<SDNVirtualNetworkResponse> userSuspendedNetworks, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, TECHNO_SERV_ModelInterface technoServModelInterface)
        {
            //=>FIRST STEP: NETWORKS REACTIVATION
            wfStep = new StringBuilder("Step 1/2: user virtual networks reactivation and check results");

            var stopExecution = false;

            var operationLogs = new StringBuilder("Following user VIRTUAL-NETWORKS have been requested for reactivation:");
            foreach (var network in userSuspendedNetworks) {
                if (network.Status == SDNVirtualNetworkStatus.Suspended) {
                    //execute reactivation on SDN systems
                    var resp = technoServModelInterface.ReactivateSwaasVirtualNetwork(network.NetworkId, swaasDet.SwaasUsername);
                    if (string.IsNullOrEmpty(resp.OperationId?.OperationId) || (resp.Error != null && resp.Error.Status != 0)) {
                        throw new Exception($"VIRTUAL-NETWORKS reactivation api failed. Virtual Network: {network.FriendlyName} - id: {network.NetworkId} - Api Error Status: {resp.Error?.Status} - Api Error Descr: {resp.Error?.Title} - {resp.Error?.Detail} - {resp.Error?.ErrorInfo} - TraceId: {resp.Error?.TraceId} - OperationId: {resp.OperationId?.OperationId}.");
                    }
                    operationLogs.AppendLine($"\r\nNetwork: {network.FriendlyName} - id: {network.NetworkId} - OperationId: {resp.OperationId?.OperationId}");
                    stopExecution = true;
                }
            }

            if(stopExecution) {
                wfStep.AppendLine($"\r\n{operationLogs}");
                return ReqProcessingStepStatus.StopExecution;      //exit and remain in this step waiting reactivation
            }

            if (AnyReactivatingNetworks(userSuspendedNetworks, ref wfStep)) {
                return ReqProcessingStepStatus.StopExecution;      //exit and remain in this step waiting reactivation
            }

            if (AnySuspendingNetworks(userSuspendedNetworks, ref wfStep)) {
                return ReqProcessingStepStatus.StopExecution;      //exit and remain in this step waiting reactivation
            }

            return ReqProcessingStepStatus.ContinueExecution;      //all networks reactivated, go to the next step
        }

        private ReqProcessingStepStatus ExecuteReactivation_SecondStep(ref StringBuilder wfStep, ReadModel.DedicatedServerSwitchDetailsInfo swaasDet, TECHNO_SERV_ModelInterface technoServModelInterface)
        {
            //=>SECOND STEP: CHECKS AND FULFILLMENT
            wfStep = new StringBuilder("Step 2/2: reset off-line status and request fulfillment");

            //reset offline status
            technoServModelInterface.SetServerDedicatiSwitchOnline(swaasDet.Id);

            //can fulfill the request
            wfStep.AppendLine("\r\nAll suspended VIRTUAL-NETWORKS have been re-activated and the switch on technorail has been removed from off-line status.");
            return ReqProcessingStepStatus.FulfillRequest;
        }

        private bool AnyReactivatingNetworks(List<SDNVirtualNetworkResponse> userSuspendedNetworks, ref StringBuilder wfStep)
        {
            if (userSuspendedNetworks.Any(net => net.Status == SDNVirtualNetworkStatus.Desuspending)) {
                //--> EXIT whit success status (but without evade current request) and message:
                wfStep.AppendLine("\r\nSome VIRTUAL-NETWORKS requested for reactivation on SDN are in Activating status yet. They should be placed in Active status in the next session, otherwise there may be problems on SDN.");
                return true;
            }
            return false;
        }

        private bool AnySuspendingNetworks(List<SDNVirtualNetworkResponse> userSuspendedNetworks, ref StringBuilder wfStep)
        {
            if (userSuspendedNetworks.Any(net => net.Status == SDNVirtualNetworkStatus.Suspending)) {
                //--> EXIT whit success status (but without evade current request) and message:
                wfStep.AppendLine("\r\nWarning! Some VIRTUAL-NETWORKS are in Suspending status yet. They should be placed in Suspended status before they can be reactivated. Check in the next session if they have been processed, if they haven't, there may be problems on SDN.");
                return true;
            }
            return false;
        }

        #endregion Reactivation on sdn


        #region Utils

        private void SendInternalActivationEmail(DTO.ArubaOrderItem swaasItem, bool throwerrors = false)
        {
            try {

                var mailInterface = new MailInterface();

                var activationEmailRecipient = ConfigurationManager.AppSettings["MYDC.SWAAS.internalmail.activation.address.to"]?.ToString();

                if (string.IsNullOrWhiteSpace(activationEmailRecipient))
                    return;

                var emailData = new EmailData() { 
                    Text = internalmailActivationTemplate,
                    Subject = internalmailActivationTemplate,
                    IdEmail = 0
                };
                mailInterface.SendMail(emailData, activationEmailRecipient, "comunicazioni@staff.aruba.it", null, new BaseKitEmailData {
                    NumeroOrdine = swaasItem.OrderID
                });
            }
            catch (Exception ex) {
                if (throwerrors) {
                    throw new InvalidOperationException($"Internal notification for Swaas activation hasn't been sent. Reason: {ex.Message}", ex);
                }
            }
        }

        #endregion Utils
    }
}
