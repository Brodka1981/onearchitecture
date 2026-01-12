using Aruba.Business.DTO;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.ExternalServices.Request.Exentrica;
using Aruba.Business.DTO.ExternalServices.Response.Excentrica;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client.Notifications;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public sealed class OPProcessSpidOrders : OperationBase<ProcessSpidOrders,
                                              ESecurityOrderProcessingResponse,
                                              NullWorkflowOperationValidator<ProcessSpidOrders>>
    {
        private const string NoteOperatorName = "WF.ProcessSpidOrder";
        private const string NoteServiceTabName = "Arubadelivery.SPIDServices";
        private readonly TECHNO_COMM_ModelInterface TechnoComm;
        private readonly TECHNO_COMM_ReadModelInterface TechnoCommReadOnly;
        private readonly DELIVERY_ReadModelInterface DeliveryReadOnly;
        private readonly DELIVERY_ModelInterface Delivery;
        private readonly CUST_ReadModelInterface CustomersReadOnly;
        private readonly COMM_ReadModelInterface CommSysReadOnly;
        private readonly ISpidBusinessLayer _spidBl;
        private readonly ISpidProvisioningProvider _spidProvisioner;
        private readonly string activationLinkFormat;

        private static readonly IDictionary<string, Business.DTO.Enums.AidpDeviceType> aidpDeviceTypeMap
            = new Dictionary<string, Business.DTO.Enums.AidpDeviceType>
            {
                  { "SPID_OTP_MOBILE", Business.DTO.Enums.AidpDeviceType.OtpNewMobile },
                  { "SPID_OTP_DISPLAY", Business.DTO.Enums.AidpDeviceType.OtpDisplay },
                  { "SPID_OTP_USB", Business.DTO.Enums.AidpDeviceType.OtpUsb },
                  { "SPID_OTP_DISPLAY_CARD", Business.DTO.Enums.AidpDeviceType.OtpDisplayCard },
            };

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public override void Reverse() { }

        public OPProcessSpidOrders(
                     ISpidBusinessLayer spidBl,
                     ISpidProvisioningProvider spidProvisioner,
                     ProcessSpidOrders parameter)
            : base(parameter)
        {
            this.activationLinkFormat = ConfigurationManager.AppSettings["Spid.ExentricaActivationLinkFormat"] ?? "";

            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPProcessSpidOrders", "ISpidBusinessLayer"));
            _spidBl = spidBl;

            if (spidProvisioner == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPProcessSpidOrders", "ISpidProvisioningProvider"));
            _spidProvisioner = spidProvisioner;

            TechnoCommReadOnly = new TECHNO_COMM_ReadModelInterface(UserContext);
            TechnoComm = new TECHNO_COMM_ModelInterface(UserContext);
            DeliveryReadOnly = new DELIVERY_ReadModelInterface(UserContext);
            Delivery = new DELIVERY_ModelInterface(UserContext);
            CustomersReadOnly = new CUST_ReadModelInterface(UserContext);
            CommSysReadOnly = new COMM_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ESecurityOrderProcessingResponse();

            var serviceOrdersToProcessEnumerator = new ServiceOrdersToProcessEnumerator(
                Delivery,
                DeliveryReadOnly,
                TechnoCommReadOnly,
                classesOfService: new[] { Business.DTO.Enums.ClassOfService.Spid });

            bool isImportedOrder = false;
            bool renew = false;
            string logMsg = string.Empty;
            bool parentIsActive = true;
            string productCode = string.Empty;
            int? maybeParentServiceId = null;
            DateTime? payDate = null;
            DateTime? processedIdentityExpirationDate = null;
            DeliveryServiceOrder orderToProcess = null;
            Business.ReadModel.ServiceOrderToProcess serviceToProcess = null;
            SpidOrderProcessingResult processingResult = null;
            DeliveryServiceOrder parentServiceOrder = null;
            GetSpidServiceDetailResult spidService = null;
            DeliveryServiceOrderLine item = null;
            Business.DTO.Enums.ServiceStatus? parentServiceStatus = null;
            // Start Loop
            foreach (var serviceOrderToProcess in serviceOrdersToProcessEnumerator)
            {                
                orderToProcess = serviceOrderToProcess.Order;
                serviceToProcess = serviceOrderToProcess.ServiceOrder;

                // reset
                isImportedOrder = false;
                renew = false;
                logMsg = string.Empty;
                parentIsActive = true;
                productCode = string.Empty;
                maybeParentServiceId = null;
                payDate = null;
                processedIdentityExpirationDate = null;
                processingResult = null;
                parentServiceOrder = null;
                spidService = null;
                item = null;
                parentServiceStatus = null;
                try
                {
                    renew = orderToProcess.Lines.Any(l => l.IsRenewal);

                    // Errore nel recupero dei dati dal db
                    if (!serviceOrderToProcess.Success)
                    {
                        AddInResultsAndCheckBlockOrResetProvision(
                        null,
                        orderToProcess != null ? orderToProcess.RegistryCustomerId : -1,
                        serviceToProcess.ServiceId,
                        serviceToProcess.OrderId,
                        payDate,
                        Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped,
                        serviceOrderToProcess.ErrorMessage);

                        continue;
                    }

                    // Get PaymentDate
                    if (orderToProcess != null
                        && orderToProcess.Lines != null
                        && orderToProcess.Lines.Any(z => z.PaymentDate.HasValue)
                        )
                    {
                        payDate = serviceOrderToProcess.Order.Lines
                            .Where(k => k.PaymentDate.HasValue)
                            .Select(z => z.PaymentDate.Value)
                            .Distinct()
                            .OrderBy(f => f)
                            .FirstOrDefault();
                    }

                    // Skip ordini non pagati
                    if (!orderToProcess.IsCanceled && orderToProcess.Lines.Any(x => !x.IsPaid))
                    {
                        serviceOrderToProcess.ResetServiceOrder();

                        // do not process unpaid services                
                        Result.Results.Add(new ESecurityOrderProcessingResult()
                        {
                            ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                            ServiceId = serviceToProcess.ServiceId,
                            OrderId = orderToProcess.Id,
                            Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped,
                            ErrorMessage = string.Format(
                                                        "Skipping processing Service with ID {0}. Some Items in {1} were not paid: {2}",
                                                        serviceToProcess.ServiceId,
                                                        string.IsNullOrWhiteSpace(orderToProcess.MultiOrderId) ? orderToProcess.Id.ToString() : orderToProcess.MultiOrderId
                                                        , string.Join(",", orderToProcess.Lines.Where(x => !x.IsPaid && x.Price.HasValue && x.Price.Value > 0).Select(v => v.UniqueItemId).Distinct().ToList())
                                                        )
                        });

                        continue;
                    }

                    //If this service has a parent service, ensure the parent has been processed first and then act accordingly.

                    //TODOLS
                    // se sto processando un servizio figlio(tipo la credenziale) si assicura che il parent sia stato già processato e attivato
                    maybeParentServiceId = DeliveryReadOnly.GetServiceParentId(serviceToProcess.ServiceId); // from Delivery

                    if (maybeParentServiceId.HasValue)
                    {
                        parentServiceOrder = RetrieveDeliveryParentOrderFromServiceId(maybeParentServiceId.Value, orderToProcess.Id); // from Delivery

                        if (parentServiceOrder == null)
                        {
                            logMsg = "Service {0}, Order {1}: Unable to find Order for Parent Service {2}".FormatEx(
                                serviceToProcess.ServiceId,
                                orderToProcess.Id,
                                maybeParentServiceId.Value);

                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_ORDER_NOT_FOUND, logMsg);
                        }

                        parentServiceStatus = DeliveryReadOnly.GetServiceStatus(maybeParentServiceId.Value);
                        if (!parentServiceStatus.HasValue)
                        {
                            logMsg = "Unable to activate Service {0} because its Parent Service {1} has no status or does not exist.".FormatEx(
                                serviceToProcess.ServiceId,
                                maybeParentServiceId.Value);
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_PARENT_SERVICE_NOT_FOUND, logMsg);
                        }

                        bool identityProcessed = true;
                        var pendingParent = DeliveryReadOnly.GetServiceProvisioningStatus(parentServiceOrder.Id, maybeParentServiceId.Value);
                        if (pendingParent != null)
                            identityProcessed = pendingParent.Processed == 1 && pendingParent.Success;

                        //If service is active and the parent service order was processed.
                        parentIsActive = parentServiceStatus.Value != Business.DTO.Enums.ServiceStatus.Activating && identityProcessed;

                        //Get actual identity expiration date before processing order. 
                        if (parentIsActive)
                            processedIdentityExpirationDate = DeliveryReadOnly.GetSpidServiceDetail(maybeParentServiceId.Value).ExpiresOnUtc;
                    }

                    spidService = DeliveryReadOnly.GetSpidServiceDetail(serviceToProcess.ServiceId);

                    if (spidService == null)
                    {
                        logMsg = "Unable to retrieve Service with ID {0} or not exist.".FormatEx(
                            serviceToProcess.ServiceId,
                            maybeParentServiceId.Value);
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_PARENT_SERVICE_NOT_FOUND, logMsg);
                    }

                    item = orderToProcess.Lines.FirstOrDefault(l => l.ServiceLinkId == serviceToProcess.ServiceId);
                    if (item != null && item.ItemId.HasValue)
                        productCode = CommSysReadOnly.GetProductFromTechnorailArticleId(item.ItemId.Value).ProductCode;

                    // verifica presenza ordini attivit sulla identita'                    
                    if (
                        (parentServiceOrder != null && parentServiceOrder.IsCanceled) // se l'identità ha l'ultimo ordine annullato
                        || orderToProcess.IsCanceled // l'ordine che sto valutando è annullato
                    )
                    {
                        if (renew) // se è un rinnovo, non devo cancellare l'ordine perché bloccherebbe l'inserimento di ulteriori ordini ( ex: un nuovo ordine di rinnovo )
                        {
                            Business.DTO.Enums.ServiceStatus? serviceStatus = DeliveryReadOnly.GetServiceStatus(serviceToProcess.ServiceId);

                            processingResult = new SpidOrderProcessingResult
                            {
                                InitialServiceStatusId = serviceStatus.ToInt(),
                                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                                Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded,
                                OrderId = orderToProcess.Id,
                                ServiceId = serviceToProcess.ServiceId,
                                ResultingServiceStatusId = serviceStatus.ToInt(),
                                ErrorMessage = string.Concat("parentServiceOrder ",
                                parentServiceOrder != null ? parentServiceOrder.Id : orderToProcess.Id
                                , " is Canceled"),
                            };
                        }
                        // se è un primo ordine il parentServiceOrder o il orderToProcess, vuol dire che devo cancellare anche il servizio
                        else
                            processingResult = CancelSpidService(serviceToProcess.ServiceId, orderToProcess.Id, productCode);

                    }
                    else if (!parentIsActive)
                    {
                        logMsg = "Unable to activate Service {0} because its Parent Service {1} status is {2} or has some pending orders ".FormatEx(serviceToProcess.ServiceId, maybeParentServiceId.GetValueOrDefault(), parentServiceStatus.GetValueOrDefault().ToString());
                        processingResult = new SpidOrderProcessingResult
                        {
                            ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                            Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped,
                            ErrorCode = -1,
                            ErrorMessage = logMsg,
                            OrderId = orderToProcess.Id,
                            ServiceId = serviceToProcess.ServiceId,
                            InitialServiceStatusId = spidService.ServiceStatusID,
                        };
                    }
                    else 
                    {
                        processingResult = renew ?
                            ProcessSpidServiceRenewOrder(_spidProvisioner, serviceToProcess.ServiceId, orderToProcess, item, productCode, spidService.ExpiresOnUtc,  processedIdentityExpirationDate)
                            : ProcessSpidServiceOrder(_spidProvisioner, serviceToProcess.ServiceId, orderToProcess, productCode, ref isImportedOrder,  spidService.ExpiresOnUtc, processedIdentityExpirationDate);
                    }

                    switch (processingResult.Status)
                    {
                        case Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped:
                            AddInResultsAndCheckBlockOrResetProvision(
                            processingResult.ErrorCode,
                            orderToProcess != null ? orderToProcess.RegistryCustomerId : -1,
                            serviceToProcess.ServiceId,
                            serviceToProcess.OrderId,
                            payDate,
                            Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped,
                            processingResult.ErrorMessage);
                            continue;
                        case Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Failed:
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_PROVISIONING_ERROR, processingResult.ErrorMessage);
                    }

                    var provisioningStatus = DeliveryReadOnly.GetServiceProvisioningStatus(orderToProcess.Id);
                    var lastServiceProvisioned = provisioningStatus != null && provisioningStatus.NotProcessed == 1;

                    // recupero la data di scadenza del servizio padre perchè è necessario alla UPDATE_USP_SPID_EvadiOrdineRinnovo
                    // la recupero qui perchè ho la data aggiornata
                    if (renew && !processedIdentityExpirationDate.HasValue)
                        processedIdentityExpirationDate = DeliveryReadOnly.GetSpidServiceDetail(serviceToProcess.ServiceId).ExpiresOnUtc;

                    Delivery.BeginTransaction();

                    if (lastServiceProvisioned
                        && !orderToProcess.IsCanceled
                        && !orderToProcess.Lines.All(dso => dso.IsProcessed)
                        && (processingResult.HasPhysicalOTP == null || !processingResult.HasPhysicalOTP.Value || renew || isImportedOrder))
                    {
                        TechnoComm.BeginTransaction();

                        //Update spid OTP order data.
                        int errorCode;
                        if (renew)
                        {
                            if (!TechnoComm.TrySetSpidRenewOrderProcessed(orderToProcess.Id, spidService.ExpiresOnUtc.Value, processedIdentityExpirationDate, out errorCode, out logMsg))
                                logMsg = "Unable to save processing status for Order {0}: {1} ({2})".FormatEx(orderToProcess.Id, logMsg, errorCode);
                        }
                        else
                        {
                            if (!TechnoComm.TrySetSpidOrderProcessed(orderToProcess.Id, out errorCode, out logMsg))
                                logMsg = "Unable to save processing status for Order {0}: {1} ({2})".FormatEx(orderToProcess.Id, logMsg, errorCode);
                        }

                        if (!string.IsNullOrWhiteSpace(logMsg))
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_ORDER_CANNOT_UPDATE_TECHNORAIL, logMsg);                        

                        TechnoComm.CommitTransaction();
                    }

                    serviceOrderToProcess.MarkServiceOrderAsProcessed();

                    Delivery.CommitTransaction();

                    Result.Results.Add(processingResult);
                }
                catch (Exception ex)
                {

                    try
                    {
                        TechnoComm.RollbackTransaction();
                    }
                    catch //(Exception rollbackEx)
                    {
                       // Trace.TraceError("Unable to issue ROLLBACK TRANSACTION to Technorail DB: {0}".FormatEx(rollbackEx.ToString()));
                    }

                    try
                    {
                        Delivery.RollbackTransaction();
                    }
                    catch //(Exception rollbackEx)
                    {
                        //Trace.TraceError("Unable to issue ROLLBACK TRANSACTION to ArubaDelivery DB: {0}".FormatEx(rollbackEx.ToString()));
                    }

                    string errMsg;
                    var workflowEx = ex as WorkflowOperationException;
                    if (workflowEx != null)
                        errMsg = workflowEx.GetDescription();
                    else
                        errMsg = "Unable to process {0} Service {1}, Order {2} for Customer {3}: {4}\nStack Trace:\n{5}".FormatEx(
                            Business.DTO.Enums.ClassOfService.Spid,
                            serviceToProcess.ServiceId,
                            serviceToProcess.OrderId,
                            (orderToProcess != null ? orderToProcess.RegistryCustomerId : -1),
                            ex.Message,
                            ex.StackTrace);

                    AddInResultsAndCheckBlockOrResetProvision(
                    -1,
                    orderToProcess != null ? orderToProcess.RegistryCustomerId : -1,
                    serviceToProcess.ServiceId,
                    serviceToProcess.OrderId,
                    payDate,
                    processingResult != null ? processingResult.Status : Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Failed,
                    errMsg);

                }
            } // End Loop           

            PrepareProcessingResult();
        }

        private SpidOrderProcessingResult ProcessSpidServiceOrder(
            ISpidProvisioningProvider _spidProvisioner,
            int serviceId,
            DeliveryServiceOrder order,
            string productCategoryCode,
            ref bool isImported,
            DateTime? serviceExpirationDate,
            DateTime? parentExpirationDate)
        {
            isImported = false;
            if (order == null)
            {
                throw new ArgumentNullException("order");
            }

            SpidOrderProcessingResult result;

            switch (productCategoryCode)
            {
                case "SPID_IDENTITY_INDIVIDUAL":
                case "SPID_IDENTITY_LEGAL":
                case "SPID_IDENTITY_PROFESSIONAL":
                    if (IsImportedOrder(order))
                    {
                        result = ProvisionSpidIdentityServiceImported(serviceId, order);
                        isImported = true;
                    }
                    else
                    {
                        var spidIdentification = DeliveryReadOnly.GetSpidIdentityService(serviceId);
                        result = ProvisionSpidIdentityService(_spidProvisioner, serviceId, order, spidIdentification, productCategoryCode);
                    }
                    break;
                case "SPID_IDENTITY_UNDERAGE":

                    var subAccount = DeliveryReadOnly.GetSpidSubAccount(serviceId).FirstOrDefault();

                    if (subAccount == null)
                        throw new Exception(string.Format("SPID_IDENTITY_UNDERAGE serviceId: {0} subAccount not found", serviceId));


                    var datiAggiuntiviUnderage = new SpidUnderageProvisioningData()
                    {
                        Name = subAccount.Nome,
                        ParentAidp = subAccount.ParentIdentityId
                    };

                    if (IsImportedOrder(order))
                    {
                        throw new NotImplementedException("Import order for SPID_IDENTITY_UNDERAGE not yet implemented.");
                    }
                    else
                    {
                        var spidIdentification = DeliveryReadOnly.GetSpidIdentityService(serviceId);
                        result = ProvisionSpidIdentityService(_spidProvisioner, serviceId, order, spidIdentification, productCategoryCode, datiAggiuntiviUnderage);
                    }
                    break;

                case "SPID_OTP_MOBILE":
                case "SPID_OTP_DISPLAY":
                case "SPID_OTP_USB":
                case "SPID_OTP_DISPLAY_CARD":
                    var spidOtp = DeliveryReadOnly.GetSpidOtpService(serviceId);

                    if (IsImportedOrder(order))
                    {

                        result = ProvisionSpidOtpServiceImported(serviceId, order, spidOtp);
                        isImported = true;
                    }
                    else
                    {
                        ValidateParentExpirationDate(parentExpirationDate);

                        result = ProvisionSpidOtpService(_spidProvisioner, serviceId, order, spidOtp, serviceExpirationDate, parentExpirationDate);
                    }

                    break;

                case "SPID_IDENTIFICATION_DEVISU_ONLINE":
                case "SPID_IDENTIFICATION_TS_CNS":
                case "SPID_IDENTIFICATION_SIGNATURE":
                case "SPID_IDENTIFICATION_REMOTE_SIGNATURE":
                //case "SPID_IDENTIFICATION_CIE": // Rimosso perchè per CIE basta allocateIdentity ed inoltre per minore va manipolata la string enum inviata a signupClient
                    result = ProvisionDeVisu(_spidProvisioner, serviceId, order, MapProductCategoryCodeToAidpRecognitionType(productCategoryCode));
                    break;
                case "SPID_L3_ASSOCIATION":
                    var l3Item = DeliveryReadOnly.GetSpidL3Service(serviceId, true);

                    if (IsImportedOrder(order))
                    {
                        result = ProvisionL3AssociationImported(serviceId, order, l3Item);
                        isImported = true;
                    }
                    else
                    {
                        ValidateParentExpirationDate(parentExpirationDate);
                        result = ProvisionL3Association(_spidProvisioner, serviceId, order, l3Item, serviceExpirationDate, parentExpirationDate);
                    }
                    break;
                default:
                    throw new NotImplementedException("Provisioning of additional SPID products not yet implemented.");
            }

            return result;
        }

        private static void ValidateParentExpirationDate(DateTime? parentExpirationDate)
        {
            // a null or a past date is not a valid expiration date for identity service
            if (parentExpirationDate == null || parentExpirationDate.Value.Date < DateTime.Now.Date)
            {
                string logMsg = string.Format("An invalid expiration date has been provided. expirationDate: {0}", parentExpirationDate);
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_ORDER_DATA_INVALID_EXPIRATION_DATE,
                    logMsg);
            }
        }

        private Business.DTO.Enums.AidpRecognitionType MapProductCategoryCodeToAidpRecognitionType(string articleCode)
        {
            switch (articleCode)
            {
                case "SPID_IDENTIFICATION_DEVISU_ONLINE": return Business.DTO.Enums.AidpRecognitionType.Online;
                case "SPID_IDENTIFICATION_CIE": return Business.DTO.Enums.AidpRecognitionType.Cie;
                case "SPID_IDENTIFICATION_TS_CNS": return Business.DTO.Enums.AidpRecognitionType.TsCns;
                case "SPID_IDENTIFICATION_SIGNATURE": return Business.DTO.Enums.AidpRecognitionType.Signature;
                case "SPID_IDENTIFICATION_REMOTE_SIGNATURE": return Business.DTO.Enums.AidpRecognitionType.RemoteSignature;
                default: throw new Exception("Product Category Code not found");
            }
        }

        private SpidOrderProcessingResult ProvisionDeVisu(
            ISpidProvisioningProvider _spidProvisioner,
            int serviceId,
            DeliveryServiceOrder order,
            Business.DTO.Enums.AidpRecognitionType deVisuType)
        {
            var identityId = _spidBl.GetSpidIdentityIdFromServiceId(serviceId);
            var request = new AllocateAidpDeVisuRequest(identityId, deVisuType);

            var response = _spidProvisioner.AllocateAidpDeVisu(request);
            var status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Failed;

            var errorCode = -1;
            string errorMsg , notifyErrorMsg = null;

            if (!response.Success)
                errorMsg = "Unable to provision DeVisu for Order {0}: {1} ({2})".FormatEx(order.Id, response.ErrorMessage, response.ErrorCode);
            else
            {                
                status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded;
                var deVisuKey = _spidBl.GetIdentificationLabel(deVisuType);

                if (_spidBl.ChangeIdentificationType(serviceId, deVisuKey, out errorCode, out errorMsg))
                {
                    // reset
                    errorCode = -1;
                    errorMsg = null;
                    //mail for successful devisu activation
                    notifyErrorMsg = SendSpidDeVisuActivatedNotification(order, serviceId);

                    if (!string.IsNullOrWhiteSpace(notifyErrorMsg))
                        errorMsg = "SendSpidDeVisuActivatedNotification for Order {0}: {1} ({2})".FormatEx(order.Id, notifyErrorMsg, errorCode);                
                }
                else
                    errorMsg = "Unable to provision DeVisu for Order {0}: {1} ({2})".FormatEx(order.Id, errorMsg, errorCode);                
            }
            
            return new SpidOrderProcessingResult
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                Status = status,
                ServiceId = serviceId,
                ErrorCode = errorCode,
                ErrorMessage = errorMsg,
                NotificationError = notifyErrorMsg
            };
        }

        private ConventionData GetConventionData(string conventionCode, DateTime validInDate)
        {
            return CommSysReadOnly.GetConventionData(conventionCode, validInDate).FirstOrDefault();
        }

        private bool IsImportedOrder(DeliveryServiceOrder order)
        {
            if (order != null && !string.IsNullOrEmpty(order.ConventionCode))
            {
                var ConventionData = GetConventionData(order.ConventionCode, DateTime.Now.Date);

                if (ConventionData != null)
                {
                    return ConventionData.ConventionTypeID == Business.DTO.Enums.CommConventionType.Import;
                }
            }
            return false;
        }

        private bool IsConversion(DeliveryServiceOrder order)
        {
            if (order == null)
                return false;

            if (order != null && !string.IsNullOrEmpty(order.ConventionCode))
            {
                var ConventionData = GetConventionData(order.ConventionCode, DateTime.Now.Date);

                if (ConventionData != null)
                {
                    return ConventionData.ConventionTypeID.Equals(Business.DTO.Enums.CommConventionType.Conversion);
                }
            }
            return false;
        }

        private SpidOrderProcessingResult ProvisionSpidIdentityServiceImported(
            int serviceId,
            DeliveryServiceOrder order)
        {
            if (order == null)
                throw new ArgumentNullException("DeliveryServiceOrder");

            var result = new SpidOrderProcessingResult
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                ServiceId = serviceId,
                OrderId = order.Id,
                RegistryCustomerId = order.RegistryCustomerId,
                NotificationSent = true
            };

            result.Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded;
            return result;
        }

        private SpidOrderProcessingResult ProvisionSpidIdentityService(
            ISpidProvisioningProvider _spidProvisioner,
            int serviceId,
            DeliveryServiceOrder order,
            GetSpidIdentityServiceResult identity,
            string productCategoryCode,
            SpidUnderageProvisioningData subAccountData = null
            )
        {
            if (identity == null)
                throw new ArgumentNullException("identity");

            var identTypeId = identity.SpidIdentificationTypeId;
            var identDesc = identity.SpidIdentificationTypeDescription;

            var deVisuType = _spidBl.GetIdentificationType(identity.SpidIdentificationTypeCode);

            var result = new SpidOrderProcessingResult
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                ServiceId = serviceId,
                OrderId = order.Id,
                RegistryCustomerId = order.RegistryCustomerId,
            };

            int errorCode;
            string logMsg = string.Empty, errorMessage;

            //because order hasn't Cell , get from Anagrafica
            var anagraficaResult = CustomersReadOnly.GetAnagraficaExtendedByIDAnagrafica(order.RegistryCustomerId);

            // attempt to recover customer type when it is null or Unknown
            if (order.RegistryCustomerTypeId.Equals(Business.ReadModel.Enums.SubjectLegalType.Unknown))
                order.RegistryCustomerTypeId = _spidBl.GetSubjectLegalTypeID(
                    new Business.DTO.ESecurity.SubjectLegalTypeRequest(
                        anagraficaResult?.Anagrafica?.Stato,
                        anagraficaResult?.Anagrafica?.Nome,
                        anagraficaResult?.DatiAggiuntivi?.Cognome,
                        anagraficaResult?.Anagrafica?.CognomeRs,
                        anagraficaResult?.Anagrafica?.CodiceFiscale,
                        anagraficaResult?.Anagrafica?.PartitaIva
                    )
                );
            
            int levelRecognitionSpid = 2; // used for spid professional
            var customerType = Business.DTO.Enums.AidpCustomerType.Unknown;

            switch (productCategoryCode)
            {
                case "SPID_IDENTITY_INDIVIDUAL":
                    customerType = Business.DTO.Enums.AidpCustomerType.Individual;
                    break;
                case "SPID_IDENTITY_LEGAL":
                    customerType = Business.DTO.Enums.AidpCustomerType.LegalEntity;
                    break;
                case "SPID_IDENTITY_PROFESSIONAL":
                    customerType = Business.DTO.Enums.AidpCustomerType.Professional;

                    if (deVisuType.Equals(Business.DTO.Enums.AidpRecognitionType.SpidPersonal))
                    {
                        // Chiamata a db
                        var l3 = _spidBl.GetSpidL3ServiceDetails(order.RegistryCustomerId);
                        if (l3 != null && l3.Any())
                            levelRecognitionSpid = 3;
                    }
                    break;
                case "SPID_IDENTITY_UNDERAGE":
                    customerType = Business.DTO.Enums.AidpCustomerType.Underage;

                    bool useLegacyCie=true; 
                    Boolean.TryParse( ConfigurationManager.AppSettings["Spid.UseUnderageLegacyCie"],out useLegacyCie);
                    
                    if (deVisuType.Equals(Business.DTO.Enums.AidpRecognitionType.Cie) && useLegacyCie)
                    {
                        //CIE UNDERAGE LEGACY
                        deVisuType = Business.DTO.Enums.AidpRecognitionType.CieLegacy;
                    }

                    break;
                default:
                    customerType = Business.DTO.Enums.AidpCustomerType.Unknown;
                    break;
            }

            //Fix #SWVS-294
            var isIndividual = customerType == Business.DTO.Enums.AidpCustomerType.Individual || customerType == Business.DTO.Enums.AidpCustomerType.Professional || customerType == Business.DTO.Enums.AidpCustomerType.Underage;
            var isLegalEntity = customerType == Business.DTO.Enums.AidpCustomerType.LegalEntity;

            var isIndividualBusiness = order.RegistryCustomerTypeId.Equals(Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness)
                                       && (customerType.Equals(Business.DTO.Enums.AidpCustomerType.Individual) || customerType == Business.DTO.Enums.AidpCustomerType.Professional);

            string municipalityCode = ResolveMunicipalityCode(order);

            // CHECK FISCALCODE
            if ((isIndividual || isIndividualBusiness)
               && !string.IsNullOrWhiteSpace(order.CustomerFiscalCode)
               && !Utils.FiscalValidator.IsFormalFiscalCodeValid(
                    order.CustomerFiscalCode,
                    order.CustomerCountry, true)
                )
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INVALID_FISCALCODE);

            var customerData = new AidpCustomerData
            (
                type: customerType,
                address: order.CustomerAddress,
                businessName: isLegalEntity ? order.CustomerLastNameOrBusinessName : string.Empty,
                country: order.CustomerCountry,
                email: order.CustomerEmail,
                firstName: isIndividual && !isIndividualBusiness ? order.CustomerFirstName : string.Empty,
                fiscalCode: order.CustomerFiscalCode,
                id: order.RegistryCustomerId,
                lastName: isIndividual && !isIndividualBusiness ? order.CustomerLastNameOrBusinessName : string.Empty,
                municipality: order.CustomerMunicipality,
                municipalityCode: municipalityCode,
                province: order.CustomerProvince,
                vatNo: order.CustomerVatNo,
                zipCode: order.CustomerZipCode,
                typeInOrder: order.RegistryCustomerTypeId,
                phoneNumber: anagraficaResult?.Anagrafica?.Cell
            );

            //DEV-21342
            // check, for only physical person, if already exists a service with same fiscal code            
            if (isIndividual || isIndividualBusiness)
            {
                // get all AIDP
                var listOfAidps = _spidProvisioner.GetListOfAidps(
                   order.CustomerFiscalCode,
                    _spidBl.ToAidpCustomerType(productCategoryCode),
                    new List<Business.DTO.Enums.AidpIdentityStates>()
                    {
                             Business.DTO.Enums.AidpIdentityStates.ATTIVA,
                             Business.DTO.Enums.AidpIdentityStates.SOSPESA,
                             Business.DTO.Enums.AidpIdentityStates.RICHIESTA,
                             Business.DTO.Enums.AidpIdentityStates.RIFIUTATA,
                    });

                // cycle on aidps
                if (listOfAidps != null && listOfAidps.Any())
                {
                    if (listOfAidps.Any(h => h.StateIdentity.HasValue && ( 
                                        h.StateIdentity.Equals(Business.DTO.Enums.AidpIdentityStates.ATTIVA)
                                     || h.StateIdentity.Equals(Business.DTO.Enums.AidpIdentityStates.SOSPESA)))
                        )
                    {
                        if (isIndividual)
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT);
                        if (isIndividualBusiness)
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_PROFESSIONAL_ALREADY_PRESENT);
                    }
                    else
                    {
                        foreach (var aidp in listOfAidps.Where(h => 
                                       !h.StateIdentity.HasValue
                                     || h.StateIdentity.Equals(Business.DTO.Enums.AidpIdentityStates.RICHIESTA)
                                     || h.StateIdentity.Equals(Business.DTO.Enums.AidpIdentityStates.RIFIUTATA))
                            )
                        {
                            // check if have a VERIFICA_UNIVOCITA_ID
                            // if found a aidp that not respect condition, break
                            if (aidp.Success
                                && !string.IsNullOrWhiteSpace(aidp.IdentityId)
                                && _spidProvisioner.CheckUniquenessIdentity(aidp.IdentityId)
                            )
                            {
                                if (isIndividual)
                                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT);
                                if (isIndividualBusiness)
                                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_PROFESSIONAL_ALREADY_PRESENT);
                            }
                        }
                    }
                }
            }
            //DEV-21342

            string[] splitted = ConfigurationManager.AppSettings["Spid.IdentityArticleId"].Split(',');

            int durationContractIdentity = order.Lines.Find(x => x.ItemId.HasValue && splitted.Contains(x.ItemId.Value.ToString())).Duration;

            var duration = order.Lines.First(l => l.ServiceLinkId == serviceId).Duration;

            var allocAidpIdentityResponse = AllocateIdentity(_spidProvisioner, serviceId, order, ref logMsg, deVisuType, customerData, durationContractIdentity, duration, levelRecognitionSpid, subAccountData);

            if (!Delivery.TryUpdateRootSpidServiceProvisioningData(
                serviceId,
                allocAidpIdentityResponse.IdentityId,
                allocAidpIdentityResponse.EncryptedIdentityId,
                duration,
                out errorCode,
                out errorMessage))
            {
                logMsg = "Unable to persist Spid Provisioning data for Service {0}".FormatEx(
                    serviceId);

                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA,
                    logMsg);
            }

            //mail for spid activation
            result.NotificationError = SendSpidActivationLinkNotification(allocAidpIdentityResponse, order, identity, anagraficaResult);
            result.Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded;
            return result;
        }

        private AllocateAidpIdentityResponse AllocateIdentity(
            ISpidProvisioningProvider _spidProvisioner,
            int serviceId,
            DeliveryServiceOrder order,
            ref string logMsg,
            Business.DTO.Enums.AidpRecognitionType deVisuType,
            AidpCustomerData customerData,
            int durationContractIdentity,
            int duration,
            int levelRecognitionSpid,
            SpidUnderageProvisioningData subAccountData = null
            )
        {
            AllocateAidpIdentityResponse allocAidpIdentityResponse;

            try
            {
                string spidCoreExternalId = _spidBl.FormatSpidCoreExternalId(customerData.Type, order.RegistryCustomerId, serviceId);

                allocAidpIdentityResponse = _spidProvisioner.AllocateAidpIdentity(new AllocateAidpIdentityRequest
                (
                    serviceId,
                    duration,
                    durationContractIdentity,
                    null,
                    null,
                    spidCoreExternalId,
                    levelRecognitionSpid,
                    deVisuType,
                    customerData,
                    subAccountData

                ));

                int errorCode;
                string errorMessage;

                Delivery.TryUpdateRootSpidServiceIdentytyId(
                    serviceId,
                    allocAidpIdentityResponse.IdentityId,
                    allocAidpIdentityResponse.EncryptedIdentityId,
                    out errorCode,
                    out errorMessage);

                if (!errorCode.Equals(1))
                {
                    errorMessage = "Unable to persist Spid Provisioning IdentityId for Service {0} - {1}".FormatEx(serviceId, errorMessage);
                    throw new WorkflowOperationException(
                        MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA,
                        errorMessage);
                }

            }
            catch (WorkflowAnagraphicDataUpdateException ex)
            {
                logMsg = "Error in anagraphical data Update, Service {0}, message: {1} - {2}.".FormatEx(serviceId, ex.Message, ex.InnerException.Message);

                InsertNotDuplicatedNoteAsynch(serviceId, NoteServiceTabName, DateTime.Now.ToString("yyyyMM") + " - " + logMsg, NoteOperatorName);

                try
                {
                    RunDispachMail(new EsecurityErrorNotificationSetUp
                    {
                        ErrMessageBackend = ex.Message,
                        ErrorNotification = new EsecurityErrorNotification
                        {
                            OrderId = order.Id,
                            OrderDate = order.CreatedOn,
                            Email = order.CustomerEmail,
                            ServiceId = serviceId,
                            CustomerName = order.CustomerFirstName,
                            CustomerLastNameOrBusinessName = order.CustomerLastNameOrBusinessName,
                            MultiOrderId = order.MultiOrderId,
                            ProductName = order.Description
                        }
                    });
                }
                catch (Exception exSemd)
                {
                    logMsg = "Unable to dispach email to customer for error in anagraphical data Update, Service {0}, message: {1}.".FormatEx(
                    serviceId,
                    exSemd.Message);
                }
                finally
                {
                    throw new InvalidOperationException(ex.InnerException.Message);
                }


            }

            if (!allocAidpIdentityResponse.Success)
            {
                logMsg = "Unable to allocate Identity for Service {0}. Exentrica code {1}, message: {2}".FormatEx(
                    serviceId,
                    allocAidpIdentityResponse.ErrorCode,
                    allocAidpIdentityResponse.ErrorMessage);

                if (subAccountData != null)
                    logMsg += string.Format(" subAccountName: {0}, subAccountParentId: {1}", subAccountData.Name, subAccountData.ParentAidp);

                InsertNotDuplicatedNoteAsynch(serviceId, NoteServiceTabName, DateTime.Now.ToString("yyyyMM") + " - " + logMsg, NoteOperatorName);

                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_EXENTRICA_FAILURE,
                    logMsg);
            }

            return allocAidpIdentityResponse;
        }

        /// <summary>
        /// InsertNotDuplicatedNoteAsynch
        /// </summary>
        /// <param name="idTabServizio"></param>
        /// <param name="serviceTabName"></param>
        /// <param name="noteText"></param>
        /// <param name="operatore"></param>
        public void InsertNotDuplicatedNoteAsynch(int idTabServizio, string serviceTabName, string noteText, string operatore)
        {
            new Task(() =>
            {
                try
                {
                    TechnoComm.InsertNotDuplicatedNote(idTabServizio, serviceTabName, noteText, operatore);
                }
                catch //(Exception noteEx)
                {
                    //Trace.TraceError("Unable to write Note on DB: {0}, Service {1}, Note:{2}".FormatEx(noteEx.ToString(), idTabServizio.ToString(), noteText));
                }
            }
                ).Start();
        }

        private string SendSpidActivationLinkNotification(
            AllocateAidpIdentityResponse allocAidpIdentityResponse, 
            DeliveryServiceOrder order, 
            GetSpidIdentityServiceResult identity,
            AnagraficaExtended customerData
        )
        {
            var warnings = new StringBuilder();
            try
            {
                var createdOn = order.CreatedOn ?? DateTime.Today;
                string multiOrderId = String.IsNullOrWhiteSpace(order.MultiOrderId) ? order.Id.ToString(CultureInfo.InvariantCulture) : order.MultiOrderId;
                string customerLanguage = customerData.DatiAggiuntivi != null ? customerData.DatiAggiuntivi.CommLanguage : "it";

                NotificationTypes notificationType;
                var parameters = new List<Parameter>();
                var urlEncodedIdentityId = WebUtility.UrlEncode(allocAidpIdentityResponse.EncryptedIdentityId);
                var activationLink = activationLinkFormat.FormatEx(urlEncodedIdentityId);
                string login = string.Empty;
                var spidDetails = _spidBl.GetSpidServiceDetail(identity.ServiceID);
                if (identity.SpidIdentityTypeCode.Equals("SPID_IDENTITY_UNDERAGE", StringComparison.InvariantCultureIgnoreCase))
                {
                    login = spidDetails.Login;
                    notificationType = NotificationTypes.ConfAttivazioneMinore;
                    parameters = new List<Parameter>()
                    {
                    new Parameter("DATAORDINE", createdOn.ToString("dd/MM/yyyy")),
                    new Parameter("IDMULTIORDINE", multiOrderId),
                    //parametro aggiunto per popolare la login nel master template
                    new Parameter("P:LOGIN", login)
                  
                    };

                }
                else
                {  
                    notificationType = NotificationTypes.ConfAttivazione;
                    login = spidDetails.Login;
                    parameters = new List<Parameter>()
                    {
                        new Parameter("ACTIVATIONLINK", activationLink),
                        new Parameter("IDMULTIORDINE", multiOrderId),
                        new Parameter("COGNOMEORRAGIONESOCIALE", customerData.Anagrafica.CognomeRs),
                        new Parameter("LOGIN", spidDetails.Login),
                        new Parameter("NOME", customerData.Anagrafica.Nome),
                        new Parameter("PRODUCTNAME", "SPID " + spidDetails.SpidIdentityTypesDescription.ToUpper()),
                        //parametro aggiunto per popolare la login nel master template
                        new Parameter("P:LOGIN", login),
                    };
                }

                string logMessage = "NotificationTypes '{0}', Login '{1}', multiOrderId:'{2}' ".FormatEx(
                           notificationType,
                           login,
                           multiOrderId
                       );

                NotificationsCaller.SendNotification(
                    ServiceTypes.SPID,
                    notificationType,
                    recipients: new List<Recipient>()
                    {
                    new Recipient(order.CustomerEmail, AddressTypes.Mail)
                    },
                    parameters: parameters,
                    languageIsoCode: customerLanguage,
                    additionalInfo: new AdditionalInfo
                    {
                        CustomerID = order.RegistryCustomerId,
                        OrderID = multiOrderId,
                        ServiceID = identity.ServiceID,
                    }
                );
            }
            catch (Exception ex)
            {
                warnings.AppendLine(string.Format(
                    "An error occurred while preparing a Spid Activation Link notification: {0} StackTrace: {1}"
                    , ex.Message
                    , ex.StackTrace));

            }

            return warnings.ToString();

        }

        public void RunDispachMail(EsecurityErrorNotificationSetUp parameter)
        {
            var ucc = string.Format("OID:{0}", parameter.ErrorNotification.OrderId);
            if (NotificationsCaller.IsNotificationSent(ServiceTypes.SPID,
                NotificationTypes.ErrorUpdateAnagrafica,
                uniqueContextCode: ucc))
            {
                return;
            }

            if (parameter.ErrorNotification == null || !parameter.ErrorNotification.OrderDate.HasValue || string.IsNullOrEmpty(parameter.ErrMessageBackend))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_NOTIFICATION_INVALID_DATA);

            NotificationsCaller.SendNotification(
                serviceType: ServiceTypes.SPID,
                notificationType: NotificationTypes.ErrorUpdateAnagrafica,
                recipients: new List<Recipient>() { new Recipient(parameter.ErrorNotification.Email, AddressTypes.Mail) },
                parameters: new List<Parameter>()
                {
                    new Parameter("DATAORDINE", parameter.ErrorNotification.OrderDate.Value.ToString("dd/MM/yyyy")),
                    new Parameter("IDORDINE", parameter.ErrorNotification.OrderId.ToString()),
                    new Parameter("MESSAGGIO_ERRORE_BACKEND", parameter.ErrMessageBackend),
                    new Parameter("NOME", parameter.ErrorNotification.CustomerName),
                    new Parameter("COGNOMEORRAGIONESOCIALE", parameter.ErrorNotification.CustomerLastNameOrBusinessName),
                    new Parameter("IDMULTIORDINE", parameter.ErrorNotification.MultiOrderId),
                    new Parameter("PRODUCTNAME", parameter.ErrorNotification.ProductName),
                 
                },
                languageIsoCode: "it",
                additionalInfo: new AdditionalInfo
                {
                    OrderID = parameter.ErrorNotification.OrderId.ToString(),
                    ServiceID = parameter.ErrorNotification.ServiceId,
                    UniqueContextCode = ucc
                }
            );
        }

        private SpidOrderProcessingResult ProvisionL3AssociationImported(
            int serviceId,
            DeliveryServiceOrder order,
            GetSpidL3ServiceResult l3Item)
        {
            //string logMsg = string.Empty;
            if (l3Item == null)
            {
                throw new InvalidOperationException("Cannot process a SPID order without an L3 Association Service.");
            }
            var result = new SpidOrderProcessingResult
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                ServiceId = serviceId,
                OrderId = order.Id,
                RegistryCustomerId = order.RegistryCustomerId,
            };

            result.Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded;
            return result;
        }

        private SpidOrderProcessingResult ProvisionL3Association(
            ISpidProvisioningProvider _spidProvisioner,
            int serviceId,
            DeliveryServiceOrder order,
            GetSpidL3ServiceResult l3Item,
            DateTime? serviceExpirationDate,
            DateTime? parentExpirationDate)
        {
            string logMsg = string.Empty;
            if (l3Item == null)
                throw new InvalidOperationException("Cannot process a SPID order without an L3 Association Service.");

            var result = new SpidOrderProcessingResult
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                ServiceId = serviceId,
                OrderId = order.Id,
                RegistryCustomerId = order.RegistryCustomerId,
            };
            int errorCode;
            string errorMessage;

            // this L3 association needs to be linked to an existing IdentityId
            var identityId = _spidBl.GetSpidIdentityIdFromServiceId(serviceId);
            if (string.IsNullOrWhiteSpace(identityId))
            {
                logMsg = "Unable to resolve an Identity Id for L3Service {0}.".FormatEx(
                    serviceId);

                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_FAILED_CANNOT_RESOLVE_IDENTITY_ID,
                    logMsg);
            }

            int L3DurationInMonths = order.Lines.Find(x => x.ServiceLinkId == serviceId).Duration;
            DateTime newExpirationDate = DateTime.Now.AddMonths(L3DurationInMonths);

            if (parentExpirationDate.HasValue)
            {
                if (serviceExpirationDate.HasValue)
                {
                    newExpirationDate = serviceExpirationDate.Value.AddMonths(L3DurationInMonths);
                }

                serviceExpirationDate = CalculateAlignedExpirationDates(newExpirationDate, parentExpirationDate.Value);
            }

            var request = new AddIdentityCredentialRequest
            (
                identityId,
                0,
                L3DurationInMonths,
                null,
                l3Item.ExpiresOnUtc,
                Business.DTO.Enums.AidpTokenType.UNDEFINED,
                Business.DTO.Enums.AidpCredentialType.SPID3_GENERIC,
                serviceExpirationDate
            );

            // provisioning the L3 association
            var L3AssociationResponse = _spidProvisioner.AddIdentityCredential(request);

            if (!L3AssociationResponse.Success)
            {
                logMsg = "Unable to provision the Level 3 association {0}. Exentrica error code {1}, message: {2}".FormatEx(
                    serviceId,
                    L3AssociationResponse.ErrorCode,
                    L3AssociationResponse.ErrorMessage);

                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_EXENTRICA_FAILURE,
                    logMsg);
            }

            if (!Delivery.TryUpdateSpidL3ServiceProvisioningData(
                serviceId,
                L3AssociationResponse.CredentialId.GetValueOrDefault(),
                (int)Business.DTO.Enums.ServiceStatus.Active,
                out errorCode,
                out errorMessage))
            {
                logMsg = "Unable to persist Spid L3 Association Provisioning data for Service {0}".FormatEx(
                    serviceId);

                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA,
                    logMsg);
            }

            result.Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded;
            return result;
        }

        private SpidOrderProcessingResult ProvisionSpidOtpServiceImported(
            int serviceId,
            DeliveryServiceOrder order,
            GetSpidOtpServiceResult otp)
        {

            if (otp == null)            
                throw new InvalidOperationException("Cannot process a SPID OTP Order without an OTP Service.");                                 

            Business.DTO.Enums.AidpDeviceType deviceType;
            var otpTypeCode = otp.SpidOtpCode;
            if (!aidpDeviceTypeMap.TryGetValue(otpTypeCode, out deviceType))            
                deviceType = Business.DTO.Enums.AidpDeviceType.None;            

            return new SpidOrderProcessingResult
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                ServiceId = serviceId,
                OrderId = order.Id,
                RegistryCustomerId = order.RegistryCustomerId,           
                HasPhysicalOTP = (deviceType != Business.DTO.Enums.AidpDeviceType.OtpNewMobile),
                Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded,
            };

        }

        private SpidOrderProcessingResult ProvisionSpidOtpService(
            ISpidProvisioningProvider _spidProvisioner,
            int serviceId,
            DeliveryServiceOrder order,
            GetSpidOtpServiceResult otp,
            DateTime? serviceExpirationDate,
            DateTime? parentExpirationDate)
        {
            string logMsg;
            if (otp == null)
                throw new InvalidOperationException("Cannot process a SPID OTP Order without an OTP Service.");

            var otpTypeCode = otp.SpidOtpCode;
            var otpTypeId = otp.SpidOtpServiceTypeId;
            var otpDesc = otp.SpidOtpDescription;
            var otpQuantity = otp.SpidOtpQuantity;

            Business.DTO.Enums.AidpDeviceType deviceType;
            if (!aidpDeviceTypeMap.TryGetValue(otpTypeCode, out deviceType))
                deviceType = Business.DTO.Enums.AidpDeviceType.None;

            var result = new SpidOrderProcessingResult
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                ServiceId = serviceId,
                OrderId = order.Id,
                RegistryCustomerId = order.RegistryCustomerId,
            };
            int errorCode;
            string errorMessage;

            // this OTP needs to be linked to an existing IdentityId
            var identityId = _spidBl.GetSpidIdentityIdFromServiceId(serviceId);
            if (string.IsNullOrWhiteSpace(identityId))
            {
                logMsg = "Unable to resolve an Identity Id for Spid Otp Service {0}.".FormatEx(
                    serviceId);

                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_FAILED_CANNOT_RESOLVE_IDENTITY_ID,
                    logMsg);
            }

            int durationInMonths = order.Lines.Find(x => x.ServiceLinkId == serviceId).Duration;
            DateTime newExpirationDate = DateTime.Now.AddMonths(durationInMonths);
            //ValidateParentExpirationDate(parentExpirationDate);
            if (serviceExpirationDate.HasValue)
            {
                newExpirationDate = serviceExpirationDate.Value.AddMonths(durationInMonths);
            }

            serviceExpirationDate = CalculateAlignedExpirationDates(newExpirationDate, parentExpirationDate.Value);

            // provision the OTP addition
            var addOtpDeviceResponse = _spidProvisioner.AddOtpDevice(new AddOtpDeviceRequest(deviceType, durationInMonths, identityId, serviceExpirationDate));

            if (!addOtpDeviceResponse.Success)
            {
                logMsg = "Unable to provision Spid Otp Service {0}. Exentrica error code {1}, message: {2}".FormatEx(
                    serviceId,
                    addOtpDeviceResponse.ErrorCode,
                    addOtpDeviceResponse.ErrorMessage);

                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_EXENTRICA_FAILURE,
                    logMsg);
            }

            // update spid service data
            // TODO: IMPORTANT: Check stored procedure. Expiration date IS NOT updated correctly.
            result.HasPhysicalOTP = (deviceType != Business.DTO.Enums.AidpDeviceType.OtpNewMobile);
            var newServiceStatus =
                result.HasPhysicalOTP.Value ? Business.DTO.Enums.ServiceStatus.ToBeActivated : Business.DTO.Enums.ServiceStatus.Active;

            if (!Delivery.TryUpdateSpidOtpServiceProvisioningData(
                serviceId,
                addOtpDeviceResponse.DeviceId.GetValueOrDefault(),
                newServiceStatus,
                serviceExpirationDate,
                out errorCode,
                out errorMessage))
            {
                logMsg = "Unable to persist Spid OTP Provisioning data for Service {0}".FormatEx(
                    serviceId);

                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA,
                    logMsg);
            }

            result.Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded;
            return result;
        }

        private string SendSpidDeVisuActivatedNotification(
            DeliveryServiceOrder order,
            int serviceId)
        {
            string msg = string.Empty, login = ContextUserName, activationLink = string.Empty;

            try
            {
                var customerData = CustomersReadOnly.GetAnagraficaExtendedByIDAnagrafica(order.RegistryCustomerId);

                var customerLanguage = customerData.DatiAggiuntivi != null
                                     ? customerData.DatiAggiuntivi.CommLanguage
                                     : "it";
                 
                var spidDetails = _spidBl.GetSpidServiceDetail(serviceId);

                if (spidDetails != null)
                {
                    login = spidDetails.Login;
                    if(!string.IsNullOrWhiteSpace(spidDetails.EncryptedIdentityId))
                        activationLink = activationLinkFormat.FormatEx(WebUtility.UrlEncode(spidDetails.EncryptedIdentityId));
                }          

                NotificationsCaller.SendNotification(
                    ServiceTypes.SPID,
                    NotificationTypes.ConfAttivaDeVisu,
                    recipients: new List<Recipient>() { 
                        new Recipient(order.CustomerEmail,AddressTypes.Mail) 
                    },
                    parameters: new List<Parameter>()
                    {
                        new Parameter("RICONOSCIMENTODEVISU", "Devisu Con Webcam"),
                        //parametro aggiunto per popolare la login nel master template
                        new Parameter("P:LOGIN", login)   ,
                        new Parameter("ACTIVATIONLINK", activationLink),
                    },
                    languageIsoCode: customerLanguage,
                    additionalInfo: new AdditionalInfo
                    {
                        CustomerID = order.RegistryCustomerId,
                        OrderID = order.Id.ToString(),
                        ServiceID = serviceId,
                    }
                );
            }
            catch (Exception ex)
            {
                msg = string.Format("Warning: unable to retrieve extended customer information with the given parameters: {0}. Error: {1} - StackTrace: {2}",
                    order.RegistryCustomerId, ex.Message, ex.StackTrace
                    );
            }

            return msg;
        }

        private SpidOrderProcessingResult CancelSpidService(int serviceId, int order, string productCode)
        {
            // il devisu è cancellato quando lo è il padre.
            if (!string.IsNullOrEmpty(productCode) && productCode != "SPID_IDENTIFICATION_DEVISU_ONLINE")
            {
                if (!Delivery.ChangeServiceStatus(serviceId, Business.DTO.Enums.ServiceStatus.Deleted))
                {
                    var logMsg = "Unable to set Service {0} Status to Deleted.".FormatEx(serviceId);
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_ORDER_DELIVERY_CANNOT_CANCEL_SERVICE,
                        logMsg);
                }
            }

            return new SpidOrderProcessingResult
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded,
                OrderId = order,
                ServiceId = serviceId,
                ResultingServiceStatusId = (int)Business.DTO.Enums.ServiceStatus.Deleted
            };
        }

        private DeliveryServiceOrder RetrieveDeliveryParentOrderFromServiceId(int parentServiceId, int orderId)
        {
            // Get ALL orders id from ServiceOrdersToProcess
            var get = _spidBl.GetOrdersToProcessIdFromServiceId(parentServiceId);

            if (get == null)
                return null;

            List<int> ordersId = get.ToList();

            if (!ordersId.Any())
                return null;

            //if there are more than 1 order remove all cancelled orders (only when the cancelled order is not the current order)
            if (ordersId.Count() > 1)
            {
                // rimuovo l'ordine da trattare 
                ordersId.Remove(orderId);

                // GET all orders id of cancelled orders
                var get2 = _spidBl.GetSpidOrdersByServiceIDList(new List<int> { parentServiceId }, true);

                if(get2 != null)
                {
                    var canceledOrdersIds = get2.ToList()                                               
                                                .Where(b => b.Annullato.HasValue && b.Annullato.Value )
                                                .Select(o => o.IDOrdine)
                                                .Distinct();

                    // remove from current orders collection ids all cancelled orders ids that are not the current order
                    if (canceledOrdersIds != null && canceledOrdersIds.Any())
                        ordersId.RemoveAll(x => canceledOrdersIds.Any(y => y.Equals(x)));


                    var shipOrdersIds = get2.ToList()
                                            .Where(a => a.ServiceID.Equals(parentServiceId) && a.IDArticolo_Items.Equals(4044))
                                            .Select(o => o.IDOrdine)
                                            .Distinct();

                    // remove from current orders collection, shipping orders that are not belong with the current order
                    if (shipOrdersIds != null && shipOrdersIds.Any())
                        ordersId.RemoveAll(x => shipOrdersIds.Any(y => y.Equals(x)));


                }
            }

            return _spidBl.GetDeliveryServiceOrder(ordersId.OrderByDescending(x => x).First());
        }

        private string ResolveMunicipalityCode(DeliveryServiceOrder order)
        {
            var municipality = order.CustomerMunicipality;
            var municipalityCode = ResolveMunicipalityCodeCore(municipality);

            if (string.IsNullOrWhiteSpace(municipalityCode))
            {
                municipality = _spidProvisioner.TurnVowelAndApostropheToAccentedVowel(municipality);
                municipalityCode = ResolveMunicipalityCodeCore(municipality);
            }

            return municipalityCode;
        }

        private string ResolveMunicipalityCodeCore(string municipality)
        {
            var city = CustomersReadOnly.GetCityByName(municipality);
            if (city != null) return city.Code;
            return null;
        }

        private void PrepareProcessingResult()
        {
            var totalRecordsProcessed = Result.Results.Count();
            var totalSucceededProcs = Result.Results.Count(r => r.Status == Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded);
            var totalAlreadyProcessed = Result.Results.Count(r => r.Status == Business.ReadModel.Enums.ESecurityOrderProcessingStatus.AlreadyProcessed);
            var failedProcs = Result.Results.Where(r => r.Status == Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Failed).ToList();
            var totalSkippedProcs = Result.Results.Count(r => r.Status == Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped);
           
            Result.TotalRecordsProcessed = totalRecordsProcessed;
            Result.TotalAlreadyProcessed = totalAlreadyProcessed;
            Result.TotalSkipped = totalSkippedProcs;
            Result.TotalSucceeded = totalSucceededProcs;
        }

        private SpidOrderProcessingResult ProcessSpidServiceRenewOrder(
            ISpidProvisioningProvider _spidProvisioner,
            int serviceId,
            DeliveryServiceOrder order,
            DeliveryServiceOrderLine item,
            string productCategoryCode,
            DateTime? serviceExpirationDate,
            DateTime? parentExpirationDate)
        {
            var result = new SpidOrderProcessingResult
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                ErrorCode = 0,
                HasPhysicalOTP = false,
                Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded,
                ErrorMessage = null,
                OrderId = order.Id,
                ServiceId = serviceId,
                RegistryCustomerId = order.RegistryCustomerId
            };

            if (order == null)
                throw new ArgumentNullException("order");

            //Set request and response.
            RenewIdentityCredentialResponse resp = null;
            string aidp = _spidBl.GetSpidIdentityIdFromServiceId(serviceId);
            string logMsg;
            DateTime newExpDate;
            int yearsDuration;

            bool imported = IsImportedOrder(order);
            bool isConversion = IsConversion(order);

            switch (productCategoryCode)
            {
                case "SPID_IDENTITY_PROFESSIONAL":
                case "SPID_IDENTITY_UNDERAGE":
                case "SPID_IDENTITY_INDIVIDUAL":
                case "SPID_IDENTITY_LEGAL":
                    if (isConversion || imported)
                    {
                        result = ProvisionSpidIdentityServiceImported(serviceId, order);
                        break;
                    }

                    try
                    {
                        var spid = DeliveryReadOnly.GetSpidIdentityService(serviceId);

                        if (spid == null)                     
                           throw new Exception(string.Format("Error on provision renew Spid Identity - service not found with ServiceID: {0}.", serviceId));

                        if (!spid.ExpiresOnUtc.HasValue)
                            throw new Exception(string.Format("Error on provision renew Spid Identity - ServiceID: {0} hasn't ExpiresOnUtc.", serviceId));

                        if (!spid.ActivatedOnUtc.HasValue)
                            throw new Exception(string.Format("Error on provision renew Spid Identity - ServiceID: {0} hasn't ActivatedOnUtc.", serviceId));

                        var otpMobileItem = order.Lines.Where(l => !l.ServiceLinkId.Equals(spid.ServiceID)).SingleOrDefault();                    

                        if (otpMobileItem == null || !otpMobileItem.ServiceLinkId.HasValue)
                            throw new Exception(string.Format("Unable to retrieve Otp Mobile order item from the order for Identity serviceId: {0}, orderId: {1} ", serviceId, order.Id));

                        newExpDate = spid.ExpiresOnUtc.Value.AddMonths(item.Duration);
                        yearsDuration = newExpDate.Year - spid.ActivatedOnUtc.Value.Year;

                        int otpMobileServiceId = otpMobileItem.ServiceLinkId.Value;
                        var otpMobile = DeliveryReadOnly.GetSpidOtpService(otpMobileServiceId);

                        if (!otpMobile.CredentialID.HasValue)
                            throw new Exception(string.Format("OtpMobile not found for serviceId {0}", serviceId));

                        string mode = "RENEW";
                        if (otpMobileItem != null && otpMobileItem.UniqueItemId > 0)
                            mode = TechnoCommReadOnly.IsItemExtended(otpMobileItem.UniqueItemId) ? "EXTEND" : "RENEW";

                        // Il codice è stato spostato qui per problemi dovuti all'aggiornamento dei dati tra l'evasione dell'dentità e l'evasione di otp mobile
                        resp = _spidProvisioner.UpdateIdentityCredential(
                                new RenewIdentityCredentialRequest(aidp,
                                                                   otpMobile.CredentialID.Value,
                                                                   0,
                                                                   newExpDate,
                                                                   mode
                                                                   )
                                );

                        if (!resp.Success)                        
                            throw new Exception("Unable to provision renew of the Level 2 association {0}. Exentrica error code {1}, message: {2}".FormatEx(otpMobile.ServiceID, resp.Code, resp.Message));                                                   
                       
                        Delivery.BeginTransaction();

                        try
                        {
                            // aggiornamento dati identità
                            Delivery.UpdateSpidService(spid.ServiceID, null, null, null, newExpDate, (int)Business.DTO.Enums.ServiceStatus.Active);
                            // aggiornamento dati otp mobile
                            Delivery.UpdateSpidService(otpMobile.ServiceID, null, null, null, newExpDate, (int)Business.DTO.Enums.ServiceStatus.Active);
                            Delivery.UpdateSpidOtpService(otpMobile.ServiceID, null, null, item.Quantity, yearsDuration);

                            Delivery.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            Delivery.RollbackTransaction();
                            throw new Exception(string.Format("Error on provision renew of the Level 1 association {0}. Error: {1}", spid.ServiceID, ex.Message));
                        }
                   
                    }
                    catch (Exception ex)
                    {
                        result.Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Failed;
                        result.ErrorMessage = ex.Message;
                    }
                    break;
                case "SPID_OTP_MOBILE":
                    /*
                    L'evasione dell'otp mobile viene eseguito in concomitanza della identità.
                    Pertanto, non è necessario eseguire nessuna operazione.
                    Questo, solo se non è una importazione/conversione
                    */
                    var otpMob = DeliveryReadOnly.GetSpidOtpService(serviceId);

                    if (isConversion || imported)
                    {
                        result = ProvisionSpidOtpServiceImported(serviceId, order, otpMob);
                        break;
                    }                

                    break;
                case "SPID_OTP_DISPLAY":
                case "SPID_OTP_USB":
                case "SPID_OTP_DISPLAY_CARD":
                    result.HasPhysicalOTP = true;

                    var otp = DeliveryReadOnly.GetSpidOtpService(serviceId);

                    if (isConversion || imported)
                    {
                        result = ProvisionSpidOtpServiceImported(serviceId, order, otp);
                        break;
                    }

                    if (otp.CredentialID.HasValue)
                    {
                        newExpDate = otp.ExpiresOnUtc.Value.AddMonths(item.Duration);

                        yearsDuration = otp.SpidOtpDuration + (item.Duration / 12);

                        ValidateParentExpirationDate(parentExpirationDate);
                        if (serviceExpirationDate.HasValue)
                        {
                            newExpDate = CalculateAlignedExpirationDates(newExpDate, parentExpirationDate.Value);
                        }

                        resp = _spidProvisioner.UpdateIdentityCredential(new RenewIdentityCredentialRequest(aidp, otp.CredentialID.Value, item.Duration, newExpDate, "EXTEND"));

                        if (resp.Success)
                        {
                            Delivery.BeginTransaction();

                            try
                            {
                                Delivery.UpdateSpidService(otp.ServiceID, null, null, null, newExpDate, (int?)Business.DTO.Enums.ServiceStatus.Active);
                                Delivery.UpdateSpidOtpService(otp.ServiceID, null, null, item.Quantity, yearsDuration);

                                Delivery.CommitTransaction();
                            }
                            catch (Exception ex)
                            {
                                Delivery.RollbackTransaction();

                                logMsg = string.Format("Error on provision renew of the Level 2 association {0}. Error: {1}", serviceId, ex.Message);
                                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_FAILED, logMsg);
                            }
                        }
                        else
                        {
                            logMsg = "Unable to provision renew of the Level 2 association {0}. Exentrica error code {1}, message: {2}".FormatEx(serviceId, resp.Code, resp.Message);
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_EXENTRICA_FAILURE, logMsg);
                        }
                    }
                    break;
                case "SPID_L3_ASSOCIATION":
                    //result.HasPhysicalOTP = true;

                    var l3 = DeliveryReadOnly.GetSpidL3Service(serviceId);

                    if (isConversion || imported)
                    {
                        result = ProvisionL3AssociationImported(serviceId, order, l3);
                        break;
                    }

                    if (l3.CredentialID.HasValue)
                    {
                        newExpDate = l3.ExpiresOnUtc.Value.AddMonths(item.Duration);

                        ValidateParentExpirationDate(parentExpirationDate);
                        if (serviceExpirationDate.HasValue)
                        {
                            newExpDate = CalculateAlignedExpirationDates(newExpDate, parentExpirationDate.Value);
                        }

                        yearsDuration = l3.SpidL3Duration + (item.Duration / 12);

                        resp = _spidProvisioner.UpdateIdentityCredential(new RenewIdentityCredentialRequest(aidp, l3.CredentialID.Value, item.Duration, newExpDate,"EXTEND"));

                        if (resp.Success)
                        {
                            Delivery.BeginTransaction();

                            try
                            {
                                Delivery.UpdateSpidService(l3.ServiceID, null, null, null, newExpDate, (int?)Business.DTO.Enums.ServiceStatus.Active);
                                Delivery.UpdateSpidL3Service(l3.ServiceID, null, null, item.Quantity, yearsDuration);

                                Delivery.CommitTransaction();
                            }
                            catch (Exception ex)
                            {
                                Delivery.RollbackTransaction();

                                logMsg = string.Format("Error on provision renew of the Level 3 association {0}. Error: {1}", serviceId, ex.Message);
                                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_FAILED, logMsg);
                            }
                        }
                        else
                        {
                            logMsg = "Unable to provision renew of the Level 3 association {0}. Exentrica error code {1}, message: {2}".FormatEx(serviceId, resp.Code, resp.Message);                           
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_EXENTRICA_FAILURE, logMsg);
                        }
                    }
                    break;
                default:
                    throw new NotImplementedException("Renew SPID products not yet implemented. Product Code: " + productCategoryCode);
            }

            return result;
        }

        public DateTime CalculateAlignedExpirationDates(DateTime serviceExpirationDate, DateTime parentExpirationDate)
        {
            if (   serviceExpirationDate > parentExpirationDate 
                || AreOnSameMonth(serviceExpirationDate, parentExpirationDate)) 
                return parentExpirationDate;
            
            return serviceExpirationDate;
        }

        public bool IsValidExpirationDate(DateTime? expirationDate)
        {
            if (!expirationDate.HasValue)
                return false;
            if (expirationDate.Value.Date < DateTime.Now.Date)
                return false;

            return true;
        }

        private bool AreOnSameMonth(DateTime d1,  DateTime d2)
        {
            return d1.Year.Equals(d2.Year) && d1.Month.Equals(d2.Month);
        }

        private void AddInResultsAndCheckBlockOrResetProvision(
            int? errorCode,
            int customerID,
            int serviceId,
            int orderId,
            DateTime? payOrderDate,
            Business.ReadModel.Enums.ESecurityOrderProcessingStatus status,
            string logMsg
            )
        {
            // stop provisioning after some days
            if (Parameter != null
                && Parameter.AfterDaysToBlock.HasValue
                && !Parameter.AfterDaysToBlock.Equals(0)
                && payOrderDate.HasValue
                && DateTime.Now > payOrderDate.Value.AddDays(Parameter.AfterDaysToBlock.Value)
                )
            {
                Delivery.MarkServiceOrderAsProcessed(serviceId, orderId);

                logMsg = string.Format(
                    "STOPPROV {0} - OrderID: {1} provision blocked after {2} days - ESecurityOrderProcessingStatus: {3} Error: {4}"
                    , DateTime.Now.ToShortDateString()
                    , orderId
                    , Parameter.AfterDaysToBlock.Value
                    , status
                    , logMsg
                    );

                InsertNotDuplicatedNoteAsynch(serviceId, NoteServiceTabName, logMsg, NoteOperatorName);
            }
            else
                Delivery.ResetServiceOrderToProcess(serviceId, orderId, logMsg);

            Result.Results.Add(new ESecurityOrderProcessingResult()
            {
                ClassOfServiceDescription = Business.DTO.Enums.ClassOfService.Spid.ToString(),
                ServiceId = serviceId,
                OrderId = orderId,
                Status = status,
                ErrorCode = errorCode,
                ErrorMessage = logMsg,
                RegistryCustomerId = customerID,
            });
        }
    }

}
