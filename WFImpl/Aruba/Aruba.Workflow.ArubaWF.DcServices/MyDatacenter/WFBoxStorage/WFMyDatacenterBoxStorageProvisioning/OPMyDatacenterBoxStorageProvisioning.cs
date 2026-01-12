using Aruba.Interfaces.Helpers.Classidra;
using Aruba.Interfaces.Helpers.Classidra.RequestModels.BoxStorage;
using Aruba.Interfaces.Helpers.Classidra.ResponseModels;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{

    class OPMyDatacenterBoxStorageProvisioning : OperationBase<DTO.MyDatacenterBoxStorageProvisioningParameter, ReadModel.MyDatacenterBoxStorageProvisioningResult, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageProvisioningParameter>>
    {
        public OPMyDatacenterBoxStorageProvisioning(DTO.MyDatacenterBoxStorageProvisioningParameter parameter) : base(parameter)
        {
        }

        public override bool CanReverse {
            get {
                return true;
            }
        }

        public override bool CanRetry {
            get {
                return true;
            }
        }

        public override void Reverse()
        {
            
        }

        public override void Run()
        {
            try {

                Result = new ReadModel.MyDatacenterBoxStorageProvisioningResult() { Details = new List<ReadModel.MyDatacenterBoxStorageProvisioningResultDetail>() };

                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                //fetch provisioning pending requests in the queue 
                var pendingRequests = technoServReadModelInterface.GetPendingMyDatacenterBoxStorageProvisionings(Parameter.NumMaxRecordsToProvisioning, Parameter.NumMaxRetryProvisioning);


                //cycle on each request
                foreach (var pendingReq in pendingRequests) {

                    string requestJson = null;
                    StringBuilder wfStep = null;
                    string processMessageResult = null;

                    DateTime? itemStartCompetenceDate = null;
                    DateTime? itemEndCompetenceDate = null;

                    try {

                        DTO.ArubaOrderItem pendingSwItem = null;
                        ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet = null;

                        var bsf = new BoxStorageFeatures(pendingReq.ArticleId, commReadModelInterface); 

                        //validates
                        var result = ValidateCurrentPendingRequest(pendingReq, ref pendingSwItem, ref boxDet, bsf, technoCommReadModelInterface, commReadModelInterface, technoServReadModelInterface, out itemStartCompetenceDate, out itemEndCompetenceDate);

                        switch (result) {

                            case ValidationResults.ValidRequest:

                                //executes provisioning request
                                processMessageResult = ProcessRequest(pendingReq, pendingSwItem, boxDet, bsf, technoServModelInterface, out requestJson, out wfStep, out itemStartCompetenceDate, out itemEndCompetenceDate);
                                break;

                            case ValidationResults.OrderItemAlreadyEvaded:

                                processMessageResult = $"{pendingReq.ProvisioningType} already executed for order item {pendingReq.IDItems}";
                                technoServModelInterface.EvadeMyDatacenterBoxStorageProvisioningPendingRequest(pendingReq.RequestId, pendingReq.IDItems, processMessageResult, true, requestJson);
                                break;


                            case ValidationResults.ServiceRenewalOutdated:

                                processMessageResult = $"Current renew order {pendingReq.IDItems} is outdated, another more recent renew order has been executed.";
                                technoServModelInterface.EvadeMyDatacenterBoxStorageProvisioningPendingRequest(pendingReq.RequestId, pendingReq.IDItems, processMessageResult, false, requestJson, itemStartCompetenceDate, itemEndCompetenceDate);
                                break;

                            case ValidationResults.TryToSuspendRenewedService:
                                processMessageResult = $"Cannot suspend box storage: it has not expired yet (exp-date: {boxDet?.ExpiringDate:dd-MM-yyyy}) or it has been renewed.";
                                technoServModelInterface.EvadeMyDatacenterBoxStorageProvisioningPendingRequest(pendingReq.RequestId, pendingReq.IDItems, processMessageResult, true, requestJson);
                                break;

                            case ValidationResults.SkipRequest:
                                continue;

                            default:
                                throw new Exception("Pending request is invalid");
                        }

                        Result.Details.Add(new ReadModel.MyDatacenterBoxStorageProvisioningResultDetail() {
                            ServiceId = pendingReq.ServiceId,
                            ProcessAction = processMessageResult,
                            Success = true
                        });
                    }
                    catch (Exception ex) {
                        //Log error in table
                        technoServModelInterface.SetMyDatacenterBoxStorageProvisioningPendingRequest(pendingReq.RequestId, DateTime.Now, wfStep?.ToString(), WFUtils.GetAllExcMessage(ex), requestJson);

                        Result.Details.Add(new ReadModel.MyDatacenterBoxStorageProvisioningResultDetail() {
                            ServiceId = pendingReq.ServiceId,
                            Success = false,
                            Error = $"{WFUtils.GetAllExcMessage(ex)}\n\nError with stacktrace:\n{ex}"
                        });
                    }
                }
            }
            catch (WorkflowOperationException wex) {
                throw wex;
            }
            catch (Exception e) {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_PROVISIONING, e);
            }
        }

        #region Request Processing
        enum ValidationResults
        {
            ValidRequest,
            OrderItemAlreadyEvaded,
            ServiceRenewalOutdated,
            TryToSuspendRenewedService,
            SkipRequest
        }

        enum ReqProcessingStepStatus
        {
            StopExecution,
            ContinueExecution,
            FulfillRequest
        }

        private ValidationResults ValidateCurrentPendingRequest(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, ref DTO.ArubaOrderItem pendingSwItem, ref ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet, BoxStorageFeatures bsf, TECHNO_COMM_ReadModelInterface technoCommReadModelInterface, COMM_ReadModelInterface commReadModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface, out DateTime? itemStartCompetenceDate, out DateTime? itemEndCompetenceDate)
        {
            itemStartCompetenceDate = null;
            itemEndCompetenceDate = null;

            //check if there are other valid(paid, not canceled, etc...) pending request before the current for a given service
            if (AnyPendingRequestBefore(pendingReq, technoServReadModelInterface)) {
                return ValidationResults.SkipRequest;
            }

            switch (pendingReq.ProvisioningType) {

                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.FirstOrder:
                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.FirstOrderFulfillment:
                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewOrder:
                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewOrderFulfillment:
                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.UpgradeOrder:
                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.UpgradeOrderFulfillment:
                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrder:
                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrderFulfillment:

                    //retrieve order-item from db
                    if (!pendingReq.OrderId.HasValue) {
                        throw new Exception("OrderID cannot be null!");
                    }
                    pendingSwItem = technoCommReadModelInterface.GetOrderItemsByOrderID(pendingReq.OrderId.Value)?.FirstOrDefault(item => item.ItemsID == pendingReq.IDItems);
                    if (pendingSwItem == null) {
                        throw new Exception($"Order {pendingReq.OrderId} or Item {pendingReq.IDItems} not found!");
                    }

                    //if order item is already evaded exit processing the request
                    if (pendingSwItem.EvadedFlag.HasValue && pendingSwItem.EvadedFlag.Value) {
                        return ValidationResults.OrderItemAlreadyEvaded;
                    }

                    //retrieve details (also for inactives to manage first orders cases...)
                    boxDet = RetrieveBoxStorageDetails(pendingReq, technoServReadModelInterface, true);

                    //avoid renew/upgrade provisioning if the service has been deactivated
                    if(pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewOrder
                     || pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.UpgradeOrder
                     || pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrder) {
                        if (!boxDet.IsActive) {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(pendingReq.ServiceId, DTO.Enums.MyDatacenterModuleType.BoxStorage));
                        }
                    }

                    //validate upgrade requests: box-storage size for the current order
                    //TODO 10 ciro: SaveOrderWFs - aggiungere validazione upgrade di "size" anche nella SaveOrder (e valutare di fare la stessa cosa anche per gli swaas)
                    if (pendingReq.ProvisioningType == ReadModel.Enums. DedicatedServerBoxStorageProvisioningType.UpgradeOrder
                     || pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrder) {

                        //retrieve current active box-storage size 
                        var pfs = commReadModelInterface.GetProductFeatures(boxDet.ProductCode);
                        var pfOldMaxAvailability = bsf.GetMaxAvailableStorageGB(pfs);
                        var pfOldIncludeReplicaStatus = int.Parse(pfs.FirstOrDefault(pf => pf.ProductFeatureCode == BoxStorageFeatures.INCLUDE_REPLICA)?.Value ?? "0") == 1 ? true : false;
                        if (bsf.MaxAvailableStorageGB < pfOldMaxAvailability) { 
                            throw new Exception($"Cannot upgrade the service: invalid new size value [{bsf.MaxAvailableStorageGB}], old value [{pfOldMaxAvailability}] is greater.");
                        }
                        else if (bsf.MaxAvailableStorageGB == pfOldMaxAvailability && bsf.IncludeReplica != pfOldIncludeReplicaStatus && bsf.IncludeReplica == false) {
                            throw new Exception($"Cannot upgrade the service: invalid new size value [{bsf.MaxAvailableStorageGB}] and Replica status, old size value [{pfOldMaxAvailability}] is the same and new Replica status is false.");
                        }
                    }

                    //validates renew requests: desync renew requests issue case handling
                    if (pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewOrderFulfillment
                     || pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrderFulfillment) {

                        //check if current renew request is outdated due another contemporary renew processed before for a desync event occurred
                        var classidraDto = JsonSerializer.StringToObject<DTO.BoxStorageClassidraCBRenewOrderFulfillment>(pendingReq.ApiRequestJson);
                        DateTime? classidraExpiringDate = classidraDto.ExpirationDateUtc.ConvertToItalianDate();
                        DateTime? classidraOldExpiringDate = classidraDto.OldExpirationDateUtc.ConvertToItalianDate();

                        if (classidraExpiringDate < boxDet.ExpiringDate) {
                            
                            itemStartCompetenceDate = classidraOldExpiringDate;
                            itemEndCompetenceDate = classidraExpiringDate;
                            return ValidationResults.ServiceRenewalOutdated;
                        }
                    }

                    //set current product pricelist available sizes
                    if (pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.FirstOrder
                     || pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.UpgradeOrder
                     || pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrder) {

                        //retrieve current active box-storage size 
                        bsf.SetMaxAvailableStorageGBList(boxDet);
                    }


                    //TODO 10 ciro: box-storage downgrade - validare il caso disco pieno (qt di downgrade richiesto < spazio libero disponibile (se maggiore solleva errore))
                    break;

                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ExpiredServiceSuspended:
                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ExpiredServiceDeleted:
                case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ForceReactivationRequest:

                    //retrieve details
                    boxDet = RetrieveBoxStorageDetails(pendingReq, technoServReadModelInterface, true);

                    if (!boxDet.ExpiringDate.HasValue) {
                        throw new Exception($"BoxStorage {pendingReq.ServiceId}: ExpiringDate is null.");
                    }

                    if(pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ExpiredServiceSuspended) {
                        //check exp-date and exit processing the request if current box-storage isn't expired yet (eg renew paid after enqueing for cancellation)
                        if (boxDet.ExpiringDate.Value.Date > DateTime.Now.Date) {
                            return ValidationResults.TryToSuspendRenewedService;
                        }
                    }
                    else
                    if (pendingReq.ProvisioningType == ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ForceReactivationRequest) {
                        //check exp-date and exit processing the request if current box-storage is expired
                        if (boxDet.ExpiringDate.Value.Date <= DateTime.Now.Date) {
                            throw new Exception($"Cannot reactivate: box storage is expired (exp-date: {boxDet?.ExpiringDate:dd-MM-yyyy}).");
                        }
                    }
                    break;

                default:
                    throw new Exception($"Unexpected provisioning type: {pendingReq.ProvisioningType}");
            }

            return ValidationResults.ValidRequest;
        }

        private string ProcessRequest(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, DTO.ArubaOrderItem pendingSwItem, ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet, BoxStorageFeatures bsf, TECHNO_SERV_ModelInterface technoServModelInterface, out string requestJson, out StringBuilder wfStep, out DateTime? itemStartCompetenceDate, out DateTime? itemEndCompetenceDate)
        {
            wfStep = null;
            requestJson = null;
            itemStartCompetenceDate = null;
            itemEndCompetenceDate = null;

            bool canFulfill = false; //each provisioning flow need to specify when fulfill/evade its request
            bool dontEvadeOrderItem = false;

            //start transaction
            using (var trans = new TransactionScope()) {

                //evaluate provisioning type
                switch (pendingReq.ProvisioningType) {

                    #region FirstOrder
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.FirstOrder:                     //SERVICE CREATION ON TRUENAS SYSTEMS VIA CLASSIDRA

                        wfStep = new StringBuilder("Step 1/2 FirstOrder --> Service creation on TrueNas systems via Classidra.");
                        dontEvadeOrderItem = true;

                        //set service size data (available storage, max dataset, max snapshot)
                        technoServModelInterface.SetServerDedicatiBoxStorageSizeData(pendingReq.ServiceId, bsf.MaxAvailableStorageGB, bsf.MaxAvailableDatasets, bsf.MaxAvailableSnapshots, bsf.IncludeReplica);

                        //init classidra create dto and send request
                        CreateBoxStorageService(pendingReq, pendingSwItem, boxDet, bsf, out requestJson, ref wfStep);
                        
                        canFulfill = true;
                        break;

                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.FirstOrderFulfillment:          //CONFIGURE BOX-STORAGE ON TECHNORAIL

                        wfStep = new StringBuilder("Step 2/2 FirstOrder --> Service configuration on Technorail.");

                        ConfigureBoxStorageService(pendingReq, technoServModelInterface);

                        canFulfill = true;
                        break;
                    #endregion FirstOrder

                    #region Renew
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewOrder:                     //RENEW BOX-STORAGE ON TECHNORAIL

                        wfStep = new StringBuilder("Step 1/2 RenewOrder --> Service renew via Classidra.");
                        dontEvadeOrderItem = true;

                        RenewBoxStorageServiceOnClassidra(pendingReq, pendingSwItem, boxDet, out requestJson, ref wfStep);

                        canFulfill = true;
                        break;

                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewOrderFulfillment:

                        wfStep = new StringBuilder("Step 2/2 RenewOrder --> Service renew configuration on Technorail.");

                        RenewBoxStorageServiceOnTechnorail(pendingReq, technoServModelInterface, boxDet, out itemStartCompetenceDate, out itemEndCompetenceDate);

                        canFulfill = true;
                        break;
                    #endregion Renew

                    #region UpgradeOrder
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.UpgradeOrder:                   //UPGRADE BOX-STORAGE ON TECHNORAIL

                        wfStep = new StringBuilder("Step 1/2 UpgradeOrder --> Service upgrade on TrueNas systems via Classidra.");
                        dontEvadeOrderItem = true;

                        UpgradeBoxStorageServiceOnClassidra(pendingReq, pendingSwItem, boxDet, bsf, out requestJson, ref wfStep);

                        canFulfill = true;
                        break;

                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.UpgradeOrderFulfillment:

                        wfStep = new StringBuilder("Step 2/2 UpgradeOrder --> Service upgrade configuration on Technorail.");

                        UpgradeBoxStorageServiceOnTechnorail(pendingReq, pendingSwItem, technoServModelInterface, bsf);

                        //set order end competence date as service expiry date at the time of the order (when the prov request was enqueued)
                        itemEndCompetenceDate = pendingReq.BoxStorageCurrentExpiryDate;

                        canFulfill = true;
                        break;
                    #endregion UpgradeOrder

                    #region RenewUpgradeOrder
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrder:              //RENEW + UPGRADE BOX-STORAGE ON TECHNORAIL

                        wfStep = new StringBuilder("Step 1/2 RenewUpgradeOrder --> Service renew with upgrade on TrueNas systems via Classidra.");
                        dontEvadeOrderItem = true;

                        //evaluate adjustment months
                        var hlp = new MyDatacenterOrderHelper(null, null, null, null);
                        var adjustmenteMonths = hlp.GetMissingMonthsToExpirationDate(boxDet.ExpiringDate.Value);

                        RenewUpgradeBoxStorageServiceOnClassidra(adjustmenteMonths, pendingReq, pendingSwItem, boxDet, bsf, out requestJson, ref wfStep);

                        canFulfill = true;
                        break;

                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrderFulfillment:

                        wfStep = new StringBuilder("Step 2/2 RenewUpgradeOrder --> Service renew with upgrade configuration on Technorail.");

                        RenewUpgradeBoxStorageServiceOnTechnorail(pendingReq, pendingSwItem, boxDet, technoServModelInterface, bsf);

                        canFulfill = true;
                        break;
                    #endregion RenewUpgradeOrder

                    #region Expired Service Suspended
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ExpiredServiceSuspended:

                        wfStep = new StringBuilder("Step 1/1 ExpiredServiceSuspended --> Configures service as suspended (offline) on Technorail after it has been suspended on TrueNas by Classidra.");

                        SuspendBoxStorageServiceOnTechnorail(pendingReq, technoServModelInterface);

                        canFulfill = true;
                        break;
                    #endregion Expired Service Suspended        

                    #region Expired Service Deleted
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ExpiredServiceDeleted:
                        wfStep = new StringBuilder("Step 1/1 ExpiredServiceDeleted --> Configures service as deleted (spianato) on Technorail after it has been deleted on TrueNas by Classidra.");

                        DeleteBoxStorageServiceOnTechnorail(pendingReq, technoServModelInterface);

                        canFulfill = true;
                        break;
                    #endregion Expired Service Deleted

                    #region Intranet
                    //TODO 10 ciro: provisioning della sospensione dei box storage da implementare...
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ForceSuspensionRequest:              //SUSPENDS ON TRUENAS
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ForceSuspensionRequestFulfillment:              
                        throw new NotImplementedException();
                        //break;

                    //TODO 10 ciro: provisioning della riattivazione dei box storage da implementare...
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ForceReactivationRequest:            //REACTIVATES ON TRUENAS
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ForceReactivationRequestFulfillment:
                        throw new NotImplementedException();
                        //break;

                    //TODO 10 ciro: provisioning della cancellazione forzata dei box storage da implementare...
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ForceDeletionRequest:               //DELETE SERVICE ON TRUENAS
                    case ReadModel.Enums.DedicatedServerBoxStorageProvisioningType.ForceDeletionRequestFulfillment:
                        throw new NotImplementedException();
                        //break;
                    #endregion Intranet
                }

                //close current provisioning session
                if (canFulfill) {
                    //set processed pending queue box-storage and eventually evade order-item if exists one
                    technoServModelInterface.EvadeMyDatacenterBoxStorageProvisioningPendingRequest(pendingReq.RequestId, pendingReq.IDItems, wfStep?.ToString(), dontEvadeOrderItem, requestJson, itemStartCompetenceDate, itemEndCompetenceDate);
                }
                else {
                    //allow to execute other steps for the current provisioning request
                    technoServModelInterface.SetMyDatacenterBoxStorageProvisioningPendingRequest(pendingReq.RequestId, DateTime.Now, wfStep?.ToString(), null, requestJson);
                }

                //close transaction
                trans.Complete();
            }

            return wfStep?.ToString() ?? $"{pendingReq.ProvisioningType} executed";
        }

        private ReadModel.DedicatedServerBoxStorageDetailsInfo RetrieveBoxStorageDetails(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, TECHNO_SERV_ReadModelInterface technoServReadModelInterface, bool returnNotActiveService = false)
        {
            ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet = technoServReadModelInterface.GetDedicatedServerBoxStorageDetails(pendingReq.ServiceId, returnNotActiveService);
            if (boxDet == null) {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(pendingReq.ServiceId, DTO.Enums.MyDatacenterModuleType.BoxStorage));
            }
            return boxDet;
        }

        private bool AnyPendingRequestBefore(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest provisioningReq, TECHNO_SERV_ReadModelInterface technoServReadModelInterface)
        {

            if (technoServReadModelInterface.GetPendingMyDatacenterBoxStorageProvisioningsByServiceId(provisioningReq.ServiceId)
                .Any(preq => preq.ToBeProcessedDate <= provisioningReq.ToBeProcessedDate && preq.RequestId != provisioningReq.RequestId)){
                return true;
            }
            return false;
        }

        #endregion Request Processing

        #region Box Storage Product Features 
        public class BoxStorageFeatures
        {

            public const string MAX_AVAILABLE_STORAGE = "MAX_AVAILABLE_STORAGESPACE_GB";
            public const string MAX_AVAILABLE_SNAPSHOT = "MAX_AVAILABLE_SNAPSHOT";
            public const string MAX_AVAILABLE_DATASETS = "MAX_AVAILABLE_DATSASETS";
            public const string INCLUDE_REPLICA = "INCLUDE_REPLICA";

            public int MaxAvailableStorageGB { get; private set; }  //size
            public int MaxAvailableDatasets { get; private set; }
            public int MaxAvailableSnapshots { get; private set; }
            public bool IncludeReplica { get; private set; }

            public List<int> MaxAvailableStorageGBList { get; private set; }    //current product pricelist allowed sizes

            private COMM_ReadModelInterface _commReadModelInterface = null;

            public BoxStorageFeatures(int? articleID, COMM_ReadModelInterface commReadModelInterface)
            {

                MaxAvailableDatasets = 0;
                MaxAvailableSnapshots = 0;
                MaxAvailableStorageGB = 0;
                IncludeReplica = false;

                MaxAvailableStorageGBList = null;

                _commReadModelInterface = commReadModelInterface;

                if (articleID.HasValue) {

                    var commItemProduct = commReadModelInterface.GetProductByTechnorailArticleId(articleID.Value);
                    var pfs = commReadModelInterface.GetProductFeatures(commItemProduct?.ProductCode);

                    if (pfs == null || pfs.Count == 0) {
                        throw new Exception($"Invalid box-storage product code: there aren't any the product features set for product {commItemProduct?.ProductCode}.");
                    }

                    MaxAvailableStorageGB = GetMaxAvailableStorageGB(pfs);
                    if (MaxAvailableStorageGB == 0) {
                        throw new Exception($"Invalid new box-storage max size value: the product feature {MAX_AVAILABLE_STORAGE} hasn't been set for product {commItemProduct?.ProductCode}.");
                    }

                    MaxAvailableDatasets = int.Parse(pfs.FirstOrDefault(pf => pf.ProductFeatureCode == MAX_AVAILABLE_DATASETS)?.Value ?? "0");
                    if (MaxAvailableDatasets == 0) {
                        throw new Exception($"Invalid new box-storage max datasets value: the product feature {MAX_AVAILABLE_DATASETS} hasn't been set for product {commItemProduct?.ProductCode}.");
                    }

                    MaxAvailableSnapshots = int.Parse(pfs.FirstOrDefault(pf => pf.ProductFeatureCode == MAX_AVAILABLE_SNAPSHOT)?.Value ?? "0");
                    if (MaxAvailableSnapshots == 0) {
                        throw new Exception($"Invalid new box-storage max snapshots value: the product feature {MAX_AVAILABLE_SNAPSHOT} hasn't been set for product {commItemProduct?.ProductCode}.");
                    }

                    int includeReplica;
                    if (!int.TryParse(pfs.FirstOrDefault(pf => pf.ProductFeatureCode == INCLUDE_REPLICA)?.Value, out includeReplica) && includeReplica != 0 && includeReplica != 1) {
                        throw new Exception($"Invalid new box-storage include-replica flag value: the product feature {INCLUDE_REPLICA} hasn't been set for product {commItemProduct?.ProductCode} or is invalid (admitted values: 0|1).");
                    }
                    IncludeReplica = includeReplica == 1 ? true : false;

                }
            }

            public void SetMaxAvailableStorageGBList(ReadModel.DedicatedServerBoxStorageDetailsInfo bxDetails)
            {
                MaxAvailableStorageGBList = new List<int>();

                var catalog = _commReadModelInterface.GetCatalog(null, "Aruba", "DED-SRV", false, null, bxDetails.PriceListCode);

                var boxStorages = catalog.Products.Where(p => p.CategoryCode == "BOXSTORAGE").ToList();

                foreach(var bs in boxStorages) {

                    var size = GetMaxAvailableStorageGB(bs.ProductCode);

                    if (!MaxAvailableStorageGBList.Contains(size)) {
                        MaxAvailableStorageGBList.Add(size);
                    }
                }
            }

            public int GetMaxAvailableStorageGB(string commsysProductCode)
            {
                var pfs = _commReadModelInterface.GetProductFeatures(commsysProductCode);
                return GetMaxAvailableStorageGB(pfs);
            }

            public int GetMaxAvailableStorageGB(List<ReadModel.ProductFeature> pfs)
            {
                //only for test purpose!!
                try {
                    int reductionFactor;
                    if (int.TryParse(ConfigurationManager.AppSettings["TESTBoxStorageSizeReductionFactor"], out reductionFactor)) {
                        if (reductionFactor > 0) {
                            return int.Parse(pfs.FirstOrDefault(pf => pf.ProductFeatureCode == MAX_AVAILABLE_STORAGE)?.Value ?? "0") / reductionFactor;
                        }
                    }
                }
                catch { /*intentionally suppressed error*/ }

                return int.Parse(pfs.FirstOrDefault(pf => pf.ProductFeatureCode == MAX_AVAILABLE_STORAGE)?.Value ?? "0");
            }
        }
        #endregion Box Storage Product Features 

        #region FirstOrder
        private void CreateBoxStorageService(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, DTO.ArubaOrderItem pendingSwItem, ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet, BoxStorageFeatures bsf, out string requestJson, ref StringBuilder wfStep)
        {
            var createRequestDto = new CreateBoxStorage {
                Login = pendingReq.Login,
                Url = boxDet.Url,
                OrderID = pendingReq.OrderId.Value,
                ArticleID = pendingSwItem.ArticleID.Value,
                AnagraphicID = pendingSwItem.AnagFatID.Value,
                OrderDateUTC = pendingReq.OrderDate.Value.ToUniversalTime(),
                CreationDateUTC = pendingReq.PaymentDate.Value.ToUniversalTime(),
                Duration_yy = 0,
                Duration_mm = pendingSwItem.Duration.Value,
                Duration_dd = 0,
                ServiceID = boxDet.Name,
                RequestID = pendingReq.RequestId,
                Size = bsf.MaxAvailableStorageGB.ToString(), 
                SizeList = bsf.MaxAvailableStorageGBList
            };

            CallClassidraApi(createRequestDto, out requestJson, ref wfStep);
        }

        private void ConfigureBoxStorageService(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, TECHNO_SERV_ModelInterface technoServModelInterface)
        {
            //set activation/expiring date and set as configured the service
            var classidraDto = JsonSerializer.StringToObject<DTO.BoxStorageCBCallbackFirstOrderFulfillment>(pendingReq.ApiRequestJson);
            DateTime? activationDate = classidraDto.ActivationDateUtc.ConvertToItalianDate();
            DateTime? expiryDate = classidraDto.ExpirationDateUtc.ConvertToItalianDate();
            var ipAddr = classidraDto.IPAddress;
            var maskSfx = classidraDto.MaskSuffix;

            if(activationDate == null)
            {
                throw new Exception("Invalid Classidra Callback Dto ActivationDateUtc value: NULL value");
            }

            if (expiryDate == null)
            {
                throw new Exception("Invalid Classidra Callback Dto ExpirationDateUtc value: NULL value");
            }

            technoServModelInterface.ActivateServerDedicatiBoxStorage(pendingReq.ServiceId, activationDate, expiryDate, ipAddr, maskSfx, null, true);
        }
        #endregion FirstOrder

        #region RenewOrder
        private void RenewBoxStorageServiceOnClassidra(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, DTO.ArubaOrderItem pendingSwItem, ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet, out string requestJson, ref StringBuilder wfStep)
        {
            var renewRequestDto = new RenewBoxStorage {
                Login = pendingReq.Login,
                OrderID = pendingReq.OrderId.Value,
                ArticleID = pendingSwItem.ArticleID.Value,
                AnagraphicID = pendingSwItem.AnagFatID.Value,
                OrderDateUTC = pendingReq.OrderDate.Value.ToUniversalTime(),
                CreationDateUTC = pendingReq.PaymentDate.Value.ToUniversalTime(),
                Duration_yy = 0,
                Duration_mm = pendingSwItem.Duration.Value,
                Duration_dd = 0,
                ServiceID = boxDet.Name,
                RequestID = pendingReq.RequestId
            };

            CallClassidraApi(renewRequestDto, out requestJson, ref wfStep);
        }

        private void RenewBoxStorageServiceOnTechnorail(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, TECHNO_SERV_ModelInterface technoServModelInterface, ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet, out DateTime? itemStartCompetenceDate, out DateTime? itemEndCompetenceDate)
        {
            //set expiring date and set online the service if it was previously suspended and then reactivated on TrueNas
            var classidraDto = JsonSerializer.StringToObject<DTO.BoxStorageClassidraCBRenewOrderFulfillment>(pendingReq.ApiRequestJson);
            DateTime? expiryDate = classidraDto.ExpirationDateUtc.ConvertToItalianDate();
            DateTime? oldExpiryDate = classidraDto.OldExpirationDateUtc.ConvertToItalianDate();

            DTO.Enums.DedicatedServerBoxStorageStatus serviceStatus; 
            if(!Enum.TryParse(classidraDto.ServiceStatus, true, out serviceStatus)) {
                throw new Exception($"Invalid Classidra Callback Dto ServiceStatus value: {classidraDto.ServiceStatus ?? "NULL"}");
            }

            if (expiryDate == null)
            {
                throw new Exception("Invalid Classidra Callback Dto ExpirationDateUtc value: NULL value");
            }

            if (oldExpiryDate == null)
            {
                throw new Exception("Invalid Classidra Callback Dto OldExpirationDateUtc value: NULL value");
            }

            technoServModelInterface.ExtendServerDedicatiBoxStorage(pendingReq.ServiceId, expiryDate.Value);

            //check serverstatus to set online the service
            if (serviceStatus == DTO.Enums.DedicatedServerBoxStorageStatus.Active)
            {
                technoServModelInterface.SetServerDedicatiBoxStorageOnline(pendingReq.ServiceId);
            }
            else if (serviceStatus == DTO.Enums.DedicatedServerBoxStorageStatus.Suspend && !boxDet.Staccato)
            {
                technoServModelInterface.SetServerDedicatiBoxStorageOffline(pendingReq.ServiceId);
            }

            itemStartCompetenceDate = oldExpiryDate;
            itemEndCompetenceDate = expiryDate;
        }
        #endregion RenewOrder

        #region UpgradeOrder
        private void UpgradeBoxStorageServiceOnClassidra(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, DTO.ArubaOrderItem pendingSwItem, ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet, BoxStorageFeatures bsf, out string requestJson, ref StringBuilder wfStep)
        {
            var renewRequestDto = new UpgradeBoxStorage {
                Login = pendingReq.Login,
                OrderID = pendingReq.OrderId.Value,
                ArticleID = pendingSwItem.ArticleID.Value,
                AnagraphicID = pendingSwItem.AnagFatID.Value,
                OrderDateUTC = pendingReq.OrderDate.Value.ToUniversalTime(),
                CreationDateUTC = pendingReq.PaymentDate.Value.ToUniversalTime(),
                ServiceID = boxDet.Name,
                RequestID = pendingReq.RequestId,
                Size = bsf.MaxAvailableStorageGB.ToString(),
                SizeList = bsf.MaxAvailableStorageGBList
            };

            CallClassidraApi(renewRequestDto, out requestJson, ref wfStep);
        }

        private void UpgradeBoxStorageServiceOnTechnorail(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, DTO.ArubaOrderItem pendingSwItem, TECHNO_SERV_ModelInterface technoServModelInterface, BoxStorageFeatures bsf)
        {
            //set new size data on the service record
            technoServModelInterface.UpgradeServerDedicatiBoxStorage(pendingReq.ServiceId, pendingSwItem.ArticleID, pendingSwItem.ItemsID, bsf.MaxAvailableStorageGB, bsf.MaxAvailableDatasets, bsf.MaxAvailableSnapshots, bsf.IncludeReplica);
        }
        #endregion UpgradeOrder

        #region RenewUpgradeOrder
        private void RenewUpgradeBoxStorageServiceOnClassidra(int adjustmentMonth, ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, DTO.ArubaOrderItem pendingSwItem, ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet, BoxStorageFeatures bsf, out string requestJson, ref StringBuilder wfStep)
        {
            var renewRequestDto = new RenewUpgradeBoxStorage {
                Login = pendingReq.Login,
                OrderID = pendingReq.OrderId.Value,
                ArticleID = pendingSwItem.ArticleID.Value,
                AnagraphicID = pendingSwItem.AnagFatID.Value,
                OrderDateUTC = pendingReq.OrderDate.Value.ToUniversalTime(),
                CreationDateUTC = pendingReq.PaymentDate.Value.ToUniversalTime(),
                ServiceID = boxDet.Name,
                RequestID = pendingReq.RequestId,
                Duration_dd = 0,
                Duration_mm = pendingSwItem.Duration.Value - adjustmentMonth,
                Duration_yy = 0,
                Size = bsf.MaxAvailableStorageGB.ToString(),
                SizeList = bsf.MaxAvailableStorageGBList
            };

            CallClassidraApi(renewRequestDto, out requestJson, ref wfStep);
        }

        private void RenewUpgradeBoxStorageServiceOnTechnorail(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, DTO.ArubaOrderItem pendingSwItem, ReadModel.DedicatedServerBoxStorageDetailsInfo boxDet, TECHNO_SERV_ModelInterface technoServModelInterface, BoxStorageFeatures bsf)
        {
            //set new size data on the service record
            technoServModelInterface.UpgradeServerDedicatiBoxStorage(pendingReq.ServiceId, pendingSwItem.ArticleID, pendingSwItem.ItemsID, bsf.MaxAvailableStorageGB, bsf.MaxAvailableDatasets, bsf.MaxAvailableSnapshots, bsf.IncludeReplica);

            //set expiring date and set online the service if it was previously suspended and then reactivated on TrueNas
            var classidraDto = JsonSerializer.StringToObject<DTO.BoxStorageClassidraCBRenewUpgradeOrderFulfillment>(pendingReq.ApiRequestJson);
            DateTime? expiryDate = classidraDto.ExpirationDateUtc.ConvertToItalianDate();
            
            DTO.Enums.DedicatedServerBoxStorageStatus serviceStatus;
            if (!Enum.TryParse(classidraDto.ServiceStatus, true, out serviceStatus)) {
                throw new Exception($"Invalid Classidra Callback Dto ServiceStatus value: {classidraDto.ServiceStatus ?? "NULL"}");
            }

            if (expiryDate == null)
            {
                throw new Exception("Invalid Classidra Callback Dto ExpirationDateUtc value: NULL value");
            }

            technoServModelInterface.ExtendServerDedicatiBoxStorage(pendingReq.ServiceId, expiryDate.Value);

            //check serverstatus to set online the service
            if (serviceStatus == DTO.Enums.DedicatedServerBoxStorageStatus.Active) {
                technoServModelInterface.SetServerDedicatiBoxStorageOnline(pendingReq.ServiceId);
            }
            else if (serviceStatus == DTO.Enums.DedicatedServerBoxStorageStatus.Suspend && !boxDet.Staccato)
            {
                technoServModelInterface.SetServerDedicatiBoxStorageOffline(pendingReq.ServiceId);
            }

        }
        #endregion RenewUpgradeOrder

        #region Expired Service Suspended

        private static void SuspendBoxStorageServiceOnTechnorail(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, TECHNO_SERV_ModelInterface technoServModelInterface)
        {
            //set service offline status
            var classidraDto = JsonSerializer.StringToObject<DTO.BoxStorageClassidraCBExpiredServiceSuspended>(pendingReq.ApiRequestJson);
            DateTime? offlineDate = classidraDto.OfflineDateUtc.ConvertToItalianDate();

            technoServModelInterface.SetServerDedicatiBoxStorageOffline(pendingReq.ServiceId, offlineDate);
        }
        #endregion Expired Service Suspended

        #region Expired Service Deleted

        private static void DeleteBoxStorageServiceOnTechnorail(ReadModel.MyDatacenterBoxStorageProvisioningPendingRequest pendingReq, TECHNO_SERV_ModelInterface technoServModelInterface)
        {
            //set service offline status
            var classidraDto = JsonSerializer.StringToObject<DTO.BoxStorageClassidraCBExpiredServiceDeleted>(pendingReq.ApiRequestJson);
            DateTime? deletionDate = classidraDto.DeleteDateUtc.ConvertToItalianDate();

            technoServModelInterface.DeleteServerDedicatiBoxStorage(pendingReq.ServiceId, deletionDate);
        }
        #endregion Expired Service Deleted


        #region Classidra Api Handling

        private ClassidraAPIBoxStorage classidraAPIBoxStorage = null;

        private void CallClassidraApi(object requestDto, out string requestJson, ref StringBuilder wfStep)
        {
            int retry = 0;
            requestJson = null;

            ClassidraAPIResponse res = null;

            try {
                while ((res == null && retry++ == 0)|| (res.StatusCode == HttpStatusCode.Unauthorized && retry++ <= 1)) {

                    classidraAPIBoxStorage = GetClassidraAPIBoxStorageInstance();

                    if (requestDto is CreateBoxStorage) {
                        res = classidraAPIBoxStorage.Create(requestDto as CreateBoxStorage);
                    }
                    else if (requestDto is RenewBoxStorage) {
                        res = classidraAPIBoxStorage.Renew(requestDto as RenewBoxStorage);
                    }
                    else if (requestDto is UpgradeBoxStorage) {
                        res = classidraAPIBoxStorage.Upgrade(requestDto as UpgradeBoxStorage);
                    }
                    else if (requestDto is RenewUpgradeBoxStorage) {
                        res = classidraAPIBoxStorage.RenewWithUpgrade(requestDto as RenewUpgradeBoxStorage);
                    }
                    else {
                        throw new Exception($"Invalid classidra request dto type: [{requestDto.GetType()}] and value: [{requestDto}]");
                    }

                    if(res.StatusCode == HttpStatusCode.Unauthorized) {
                        classidraAPIBoxStorage = null;
                        continue;
                    }
                }

                if (res.Success || res.StatusCode == HttpStatusCode.Conflict) {
                    wfStep.AppendLine($"\n\rClassidra result message: {res.ResultMessage ?? res.ErrorMessage}");
                }
                else {
                    throw new Exception($"\n\rErrorCode: {res.StatusCode} - Message : {res.ErrorMessage} - Original request TransactionId: {res.APITransactionID}");
                }

            }
            catch (Exception ex) {
                throw new Exception("Error returned from Classidra api", ex);
            }
            finally {
                requestJson = res?.RequestBody;
            }
        }

        private ClassidraAPIBoxStorage GetClassidraAPIBoxStorageInstance()
        {
            return classidraAPIBoxStorage ?? new ClassidraAPIBoxStorage();
        }
        #endregion Classidra Api Handling
    }
}