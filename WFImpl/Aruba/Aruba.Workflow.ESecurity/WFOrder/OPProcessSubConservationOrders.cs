using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client.Notifications;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using Aruba.Workflow.ESecurity.SubConservation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public sealed class OPProcessSubConservationOrders : OperationBase<ProcessESecurityOrdersRequest, ESecurityOrderProcessingResponse, NullWorkflowOperationValidator<ProcessESecurityOrdersRequest>>
    {
        private readonly Business.DTO.Enums.ClassOfService classOfService;
        private readonly string docFlyApiResellerCode;
        private readonly Dictionary<int, DocFlyProvisioningService> subConsProvisioningService;
        private readonly TECHNO_COMM_ModelInterface TechnoComm;
        private readonly TECHNO_COMM_ReadModelInterface TechnoCommReadOnly;
        private readonly DELIVERY_ReadModelInterface DeliveryReadOnly;
        private readonly DELIVERY_ModelInterface Delivery;
        private readonly CUST_ReadModelInterface CustomersReadOnly;
        private readonly INVOICE_ReadModelInterface InvoiceReadModelInterface;
        private readonly Interfaces.Esecurity.Interfaces.ISubConservationBL _bl;

        private Dictionary<int, DocFlyProvisioningService> SubConservationProvisioningService { get { return subConsProvisioningService; } }

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public OPProcessSubConservationOrders(Interfaces.Esecurity.Interfaces.ISubConservationBL bl, ProcessESecurityOrdersRequest parameter)
            : base(parameter)
        {
            classOfService = Business.DTO.Enums.ClassOfService.SubConservation;
            subConsProvisioningService = new Dictionary<int, DocFlyProvisioningService>();
            docFlyApiResellerCode = ConfigurationManager.AppSettings["SubConservation.DocFlyApiResellerCode"] ?? "ARUBA_SPA";

            // V2
            string docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFlyApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/")) docFlyApiBaseUri += "/";
            int docFlyTimeoutInMs;
            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFlyTimeoutInMilliseconds"] ?? "", out docFlyTimeoutInMs)) docFlyTimeoutInMs = 2000;
            subConsProvisioningService.Add(2, new DocFlyProvisioningService(2,
                docFlyApiBaseUri,
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiUserName"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiPassword"] ?? "",
                docFlyTimeoutInMs));

            // V3
            docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFly3ApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/")) docFlyApiBaseUri += "/";
            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFly3ApiValidity"] ?? "", out docFlyTimeoutInMs)) docFlyTimeoutInMs = 2000;

            subConsProvisioningService.Add(3, new DocFlyProvisioningService(3,
                docFlyApiBaseUri,
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiUserName"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientSecret"] ?? "",
                docFlyTimeoutInMs,
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientId"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFly3Provider"] ?? ""
                ));

            TechnoCommReadOnly = new TECHNO_COMM_ReadModelInterface(UserContext);
            TechnoComm = new TECHNO_COMM_ModelInterface(UserContext);
            DeliveryReadOnly = new DELIVERY_ReadModelInterface(UserContext);
            Delivery = new DELIVERY_ModelInterface(UserContext);
            CustomersReadOnly = new CUST_ReadModelInterface(UserContext);
            InvoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);
            _bl = bl;

        }

        public override void Reverse() { }

        public override void Run()
        {

            Result = new ESecurityOrderProcessingResponse();
            DateTime? processUpToDateTime = null;
            Business.ReadModel.ServiceOrderToProcess serviceOrderToProcess = null;
            OrderProcessingQueueItem queueItem = null;

            while (true)
            {
                try
                {
                    serviceOrderToProcess = DeliveryReadOnly.GetAndLockServiceOrderToProcess(processUpToDateTime, new[] { classOfService });

                    if (serviceOrderToProcess == null) break;

                    processUpToDateTime = serviceOrderToProcess.NextDateTimeToProcessFrom;

                    var order = TechnoCommReadOnly.GetDeliveryServiceOrder(serviceOrderToProcess.OrderId);
                    if (order == null)
                    {
                        var orderNotFoundMsg = "{0} Service Order {1} not found.".FormatEx(classOfService, serviceOrderToProcess.OrderId);
                        Trace.TraceWarning(orderNotFoundMsg);

                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ORDER_NOT_FOUND, orderNotFoundMsg);
                    }

                    //Aggiorna la tipologia fiscale nel caso in cui quella recuperata da database sia nulla.
                    if (order.RegistryCustomerTypeId.Equals(Business.ReadModel.Enums.SubjectLegalType.Unknown))
                    {
                        order.RegistryCustomerTypeId = _bl.GetSubjectLegalTypeID(new Business.DTO.ESecurity.SubjectLegalTypeRequest(
                            order.CustomerCountry,
                            order.CustomerFirstName,
                            null,
                            order.CustomerLastNameOrBusinessName,
                            order.CustomerFiscalCode,
                            order.CustomerVatNo
                            ));
                    }

                    var orderIsMissingPayments = !order.IsCanceled && order.Lines.Any(x => !x.IsPaid);

                    if (orderIsMissingPayments)
                    {
                        string errMsg = CreateMissingPaymentMessage(serviceOrderToProcess.ServiceId, order);
                        Trace.WriteLine(errMsg);

                        Delivery.ResetServiceOrderToProcess(serviceOrderToProcess.ServiceId, serviceOrderToProcess.OrderId);

                        // do not process unpaid services                
                        Result.Results.Add(
                            new ESecurityOrderProcessingResult
                            {
                                ClassOfServiceDescription = classOfService.ToString(),
                                ServiceId = serviceOrderToProcess.ServiceId,
                                OrderId = order.Id,
                                Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped,
                                ErrorMessage = errMsg,
                            });
                        continue;
                    }

                    queueItem = new OrderProcessingQueueItem
                    {
                        ServiceReference = serviceOrderToProcess,
                        ServiceOrder = order,
                    };

                    var subConsService = _bl.GetSubConservationService(serviceOrderToProcess.ServiceId);

                    //Get actual expiration date before processing order. 
                    var actualExpirationDate = subConsService.ExpiresOnUtc;

                    Trace.WriteLine("Processing {0} Service {1}, Order {2} for Customer {3}...".FormatEx(
                        classOfService,
                        serviceOrderToProcess.ServiceId,
                        serviceOrderToProcess.OrderId,
                        order.RegistryCustomerId));

                    var processingResult = ProcessOrder(queueItem);

                    if (processingResult.OrderId != 0)
                    {
                        Trace.WriteLine("{0} Service {1}, Order {2} for Customer {3} processed with Status {4}.".FormatEx(
                            classOfService,
                            serviceOrderToProcess.ServiceId,
                            serviceOrderToProcess.OrderId,
                            order.RegistryCustomerId,
                            processingResult.Status));

                        Result.Results.Add(processingResult);

                        switch (processingResult.Status)
                        {
                            case Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped:
                                Delivery.ResetServiceOrderToProcess(serviceOrderToProcess.ServiceId, serviceOrderToProcess.OrderId);
                                continue;

                            case Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Failed:
                                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ORDER_PROVISIONING_FAILED, processingResult.ErrorMessage);
                        }
                    }

                    Delivery.BeginTransaction();
                    Trace.WriteLine("BEGIN TRANSACTION issued to ArubaDelivery DB...");

                    //SWMP-4234 Se è un rinnovo controllo il ServiceDate per generare la data di scadenza corretta
                    if (processingResult.serviceData != null)
                    {
                        int errorCodeUpdate;
                        string errorMessageUpdate;
                        if (!Delivery.TryUpdateSubConservationServiceData(processingResult.serviceData.ServiceID, null, processingResult.serviceData.GbStorage, processingResult.serviceData.Username, processingResult.serviceData.Duration, processingResult.serviceData.ActivatedOn, processingResult.serviceData.ExpiresOn, Business.DTO.Enums.ServiceStatus.Active, out errorCodeUpdate, out errorMessageUpdate))
                        {
                            var errMsg = string.Format("Cannot update SubConservation provisioning data for Service {0}: {1} ({2})", subConsService.ServiceID, errorMessageUpdate, errorCodeUpdate);
                            Trace.TraceError(errMsg);

                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA, errMsg);
                        }
                    }

                    Delivery.MarkServiceOrderAsProcessed(serviceOrderToProcess.ServiceId, serviceOrderToProcess.OrderId);

                    if (!order.IsCanceled)
                    {
                        TechnoComm.BeginTransaction();
                        Trace.WriteLine("BEGIN TRANSACTION issued to Technorail DB...");

                        int errorCode;
                        string errorMessage;
                        bool orderProcessed;

                        if (IsRenewUpgrade(order))
                        {
                            orderProcessed = TechnoComm.TrySetSubConservationRenewUpgradeOrderProcessed(order.Id, actualExpirationDate.Value, out errorCode, out errorMessage);

                            //Insert note for importing order.
                            if (subConsService.ServiceStatusID.Equals((int)Business.DTO.Enums.ServiceStatus.Importing) && orderProcessed)
                            {
                                TechnoComm.AddOrUpdateServiceNotes(new ServiceNote()
                                {
                                    Operator = "aruba\\onearchitecture",
                                    Priority = null,
                                    ServiceId = subConsService.ServiceID,
                                    ServiceTableName = "ArubaDelivery.SubConservationServices",
                                    Text = string.Format("Ordine {0} di importazione servizio da ArubaPec.", order.Id)
                                });
                            }

                            // jira.aruba.it DEV-26882
                            if (!IsUpgradeOnly(order))
                                _bl.SuspendedReminderRemove(subConsService.ServiceID);
                            // jira.aruba.it DEV-26882
                        }
                        else                        
                            orderProcessed = TechnoComm.TrySetSubConservationOrderProcessed(order.Id, out errorCode, out errorMessage);                        

                        if (!orderProcessed)
                        {
                            //Set order as processed failed.
                            var errMsg = string.Format("Cannot update Order {0} in Technorail: {1} ({2})", serviceOrderToProcess.OrderId, errorMessage, errorCode);
                            Trace.TraceError(errMsg);

                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ORDER_CANNOT_UPDATE_TECHNORAIL, errMsg);
                        }

                        TechnoComm.CommitTransaction();
                        Trace.WriteLine("COMMIT TRANSACTION issued to Technorail DB.");
                    }

                    Delivery.CommitTransaction();
                    Trace.WriteLine("COMMIT TRANSACTION issued to ArubaDelivery DB.");

                    Trace.WriteLine("");

                    try
                    {
                        if (!order.IsCanceled)
                        {
                            if (IsRenewUpgrade(order))
                            {
                                var updatedSubConsService = DeliveryReadOnly.GetSubConservationService(serviceOrderToProcess.ServiceId);

                                if (IsUpgradeOnly(order))
                                    NotificationsCaller.SendNotification(
                                        ServiceTypes.Conservazione,
                                        NotificationTypes.ConfAttivaUpgrade,
                                        recipients: new List<Recipient>() { new Recipient(order.CustomerEmail, AddressTypes.Mail) },    /* indirizzo email e/o numero di telefono */
                                        parameters: new List<Parameter>()    /* Parametri della notifica */
                                        {
                                    new Parameter("SPAZIO",updatedSubConsService.NGBStorage.ToString()),
                                    new Parameter("USERNAME", updatedSubConsService.UserName)
                                        },
                                        languageIsoCode: "it",  /* lingua del template */
                                        additionalInfo: new AdditionalInfo  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                                        {
                                            CustomerID = updatedSubConsService.CustomerID,
                                            CompanyID = updatedSubConsService.CompanyID,
                                            OrderID = order.Id.ToString(),
                                            ServiceID = updatedSubConsService.ServiceID,
                                            ContractCode = "",
                                            UniqueContextCode = ""  /* generalmente usato nei WorkFlow di reminder */
                                        },
                                        customInfo: null     /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                                        );
                                else
                                    NotificationsCaller.SendNotification(
                                        ServiceTypes.Conservazione,
                                        NotificationTypes.ConfAttivaRinnovoRicarica,
                                        recipients: new List<Recipient>() { new Recipient(order.CustomerEmail, AddressTypes.Mail) },
                                        parameters: new List<Parameter>()   /* Parametri della notifica */
                                        {
                                    new Parameter("DATASCADENZA", updatedSubConsService.ExpiresOnUtc.Value.ToString("dd/MM/yyyy")),
                                    new Parameter("ORDERID", order.Id.ToString()),
                                    new Parameter("USERNAME", updatedSubConsService.UserName)
                                        },
                                        languageIsoCode: "it",  /* lingua del template */
                                        additionalInfo: new AdditionalInfo  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                                        {
                                            CustomerID = updatedSubConsService.CustomerID,
                                            CompanyID = updatedSubConsService.CompanyID,
                                            OrderID = order.Id.ToString(),
                                            ServiceID = updatedSubConsService.ServiceID,
                                            ContractCode = "",
                                            UniqueContextCode = ""  /* generalmente usato nei WorkFlow di reminder */
                                        },
                                        customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                                    );
                            }
                        }
                    }
                    catch
                    {
                        // Errore non bloccante, si prosegue...
                    }
                }
                catch (Exception ex)
                {
                    try
                    {
                        TechnoComm.RollbackTransaction();
                        Trace.WriteLine("ROLLBACK TRANSACTION issued to Technorail DB.");
                    }
                    catch (Exception rollbackEx)
                    {
                        Trace.TraceError("Unable to issue ROLLBACK TRANSACTION to Technorail DB: {0}".FormatEx(rollbackEx.ToString()));
                    }

                    try
                    {
                        Delivery.RollbackTransaction();
                        Trace.WriteLine("ROLLBACK TRANSACTION issued to ArubaDelivery DB.");
                    }
                    catch (Exception rollbackEx)
                    {
                        Trace.TraceError("Unable to issue ROLLBACK TRANSACTION to ArubaDelivery DB: {0}".FormatEx(rollbackEx.ToString()));
                    }

                    // this should never happen
                    if (queueItem == null) continue;

                    string errMsg;
                    var workflowEx = ex as WorkflowOperationException;
                    if (workflowEx != null)
                    {
                        errMsg = workflowEx.GetDescription();
                    }
                    else
                    {
                        errMsg =
                            "Unable to process {0} Service {1}, Order {2} for Customer {3}: {4}\nStack Trace:\n{5}".FormatEx(
                                classOfService,
                                queueItem.ServiceReference.ServiceId,
                                queueItem.ServiceReference.OrderId,
                                queueItem.ServiceOrder.RegistryCustomerId,
                                ex.Message,
                                ex.StackTrace);
                    }
                    Trace.TraceError(errMsg);

                    Delivery.ResetServiceOrderToProcess(queueItem.ServiceReference.ServiceId, queueItem.ServiceReference.OrderId, errMsg);

                    Result.Results.Add(new ESecurityOrderProcessingResult
                    {
                        ClassOfServiceDescription = classOfService.ToString(),
                        Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Failed,
                        ErrorMessage = errMsg,
                        ErrorCode = -1,
                        OrderId = queueItem.ServiceReference.OrderId,
                        ServiceId = queueItem.ServiceReference.ServiceId,
                        RegistryCustomerId = queueItem.ServiceOrder.RegistryCustomerId,
                    });

                    Trace.WriteLine("");
                }

            }

            Result = PrepareProcessingResult(Result);
        }

        private bool IsRenewUpgrade(DeliveryServiceOrder order)
        {
            return order.Lines.Any(l => l.IsRenewal) || order.Lines.Any(l => l.IsUpgradeOrDowngrade);
        }

        private bool IsUpgradeOnly(DeliveryServiceOrder order)
        {
            return !order.Lines.Any(l => l.IsRenewal) && order.Lines.Any(l => l.IsUpgradeOrDowngrade);
        }

        /// <summary>
        /// SWMP-4234 - Agosto 2022. Sostituito l'oggetto di output con il nuovo ESecurityOrderProcessingResultExtended che contiene 
        /// in più il ServiceData (necessario per calcolare correttamente lda data di scadenza di un rinnovo in caso in cui
        /// il processo si interrompa inaspettatamente)
        /// </summary>
        /// <param name="queueItem"></param>
        /// <returns></returns>
        private ESecurityOrderProcessingResultExtended ProcessOrder(OrderProcessingQueueItem queueItem)
        {
            var serviceId = queueItem.ServiceReference.ServiceId;
            var order = queueItem.ServiceOrder;
            var classId = (Business.DTO.Enums.ClassOfService)queueItem.ServiceReference.ClassOfServiceId;

            if (classId == classOfService)
            {
                if (IsRenewUpgrade(order))
                    return ProcessSubConservationServiceRenewUpgradeOrder(serviceId, order);
                else
                    return ProcessSubConservationServiceOrder(serviceId, order);
            }

            var errMsg = string.Format("Nothing to do for Service {0}, Class {1}.", serviceId, classId);

            return new ESecurityOrderProcessingResultExtended
            {
                ServiceId = serviceId,
                OrderId = order.Id,
                Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped,
                ErrorMessage = errMsg,
                serviceData = null
            };
        }

        /// <summary>
        /// SWMP-4234 - Agosto 2022. Sostituito l'oggetto di output con il nuovo ESecurityOrderProcessingResultExtended che contiene 
        /// in più il ServiceData (necessario per calcolare correttamente lda data di scadenza di un rinnovo in caso in cui
        /// il processo si interrompa inaspettatamente)
        /// </summary>
        /// <param name="queueItem"></param>
        /// <returns></returns>
        private ESecurityOrderProcessingResultExtended ProcessSubConservationServiceRenewUpgradeOrder(int serviceId, DeliveryServiceOrder order)
        {
            var subConsService = DeliveryReadOnly.GetSubConservationService(serviceId, true);
            var serviceStatus = (Business.DTO.Enums.ServiceStatus)subConsService.ServiceStatusID;

            if (order.IsCanceled)
            {
                return new ESecurityOrderProcessingResultExtended()
                {
                    OrderId = order.Id,
                    ServiceId = serviceId,
                    RegistryCustomerId = order.RegistryCustomerId,
                    InitialServiceStatusId = subConsService.ServiceStatusID,
                    Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded,
                    serviceData = null
                };
            }

            var inactiveStatuses = new List<Business.DTO.Enums.ServiceStatus>() {
                Business.DTO.Enums.ServiceStatus.Deleted,
                Business.DTO.Enums.ServiceStatus.Deactivated,
                Business.DTO.Enums.ServiceStatus.NotActive
            };

            if (order.Lines.Any(l => l.IsRenewal)
                && serviceStatus != Business.DTO.Enums.ServiceStatus.Active
                && serviceStatus != Business.DTO.Enums.ServiceStatus.Suspended
                && serviceStatus != Business.DTO.Enums.ServiceStatus.Importing)
            {
                //Renew or renew with upgrade.
                var procStatus = inactiveStatuses.Contains(serviceStatus) ? Business.ReadModel.Enums.ESecurityOrderProcessingStatus.AlreadyProcessed : Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped;

                Trace.WriteLine("Service {0} is in status {1}: processing status will be \"{2}\".".FormatEx(serviceId, serviceStatus, procStatus));

                return new ESecurityOrderProcessingResultExtended
                {
                    OrderId = order.Id,
                    ServiceId = serviceId,
                    RegistryCustomerId = order.RegistryCustomerId,
                    InitialServiceStatusId = subConsService.ServiceStatusID,
                    Status = procStatus,
                    serviceData = null
                };
            }
            else if (!order.Lines.Any(l => l.IsRenewal)
                && order.Lines.Any(l => l.IsUpgradeOrDowngrade)
                && serviceStatus != Business.DTO.Enums.ServiceStatus.Active)
            {
                //Upgrade only.
                var procStatus = (serviceStatus == Business.DTO.Enums.ServiceStatus.Suspended || inactiveStatuses.Contains(serviceStatus)) ? Business.ReadModel.Enums.ESecurityOrderProcessingStatus.AlreadyProcessed : Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped;

                Trace.WriteLine("Service {0} is in status {1}: processing status will be \"{2}\".".FormatEx(serviceId, serviceStatus, procStatus));

                return new ESecurityOrderProcessingResultExtended
                {
                    OrderId = order.Id,
                    ServiceId = serviceId,
                    RegistryCustomerId = order.RegistryCustomerId,
                    InitialServiceStatusId = subConsService.ServiceStatusID,
                    Status = procStatus,
                    serviceData = null
                };
            }

            //Provision SubConservation service renew or renew with upgrade.
            return ProvisionSubConservationServiceRenewUpgrade(subConsService, order);
        }

        /// <summary>
        /// SWMP-4234 - Agosto 2022. Sostituito l'oggetto di output con il nuovo ESecurityOrderProcessingResultExtended che contiene 
        /// in più il ServiceData (necessario per calcolare correttamente lda data di scadenza di un rinnovo in caso in cui
        /// il processo si interrompa inaspettatamente)
        /// </summary>
        /// <param name="queueItem"></param>
        /// <returns></returns>
        private ESecurityOrderProcessingResultExtended ProcessSubConservationServiceOrder(int serviceId, DeliveryServiceOrder order)
        {
            var subConsService = _bl.GetSubConservationService(serviceId, includeDeleted: true);
            var serviceStatus = (Business.DTO.Enums.ServiceStatus)subConsService.ServiceStatusID;
            if (serviceStatus != Business.DTO.Enums.ServiceStatus.Activating)
            {
                var procStatus = serviceStatus == 
                                        Business.DTO.Enums.ServiceStatus.Active 
                    || serviceStatus == Business.DTO.Enums.ServiceStatus.Deleted 
                    || serviceStatus == Business.DTO.Enums.ServiceStatus.Deactivated 
                    || serviceStatus == Business.DTO.Enums.ServiceStatus.NotActive
                        ? Business.ReadModel.Enums.ESecurityOrderProcessingStatus.AlreadyProcessed
                        : Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped;

                Trace.WriteLine("Service {0} is in status {1}: processing status will be \"{2}\".".FormatEx(
                    serviceId,
                    serviceStatus,
                    procStatus));

                // integrity check
                // if, for some reasons, the service has already been canceled but it's being processed again,
                // mark it as processed
                return new ESecurityOrderProcessingResultExtended
                {
                    OrderId = order.Id,
                    ServiceId = serviceId,
                    RegistryCustomerId = order.RegistryCustomerId,
                    InitialServiceStatusId = subConsService.ServiceStatusID,
                    Status = procStatus,
                    serviceData = null
                };
            }

            if (order.IsCanceled)            
                return CancelSubConservationService(serviceId, subConsService, order);            

            // provision subconservation service
            return ProvisionSubConservationService(subConsService, order);
        }

        /// <summary>
        /// SWMP-4234 - Agosto 2022. Sostituito l'oggetto di output con il nuovo ESecurityOrderProcessingResultExtended che contiene 
        /// in più il ServiceData (necessario per calcolare correttamente lda data di scadenza di un rinnovo in caso in cui
        /// il processo si interrompa inaspettatamente)
        /// </summary>
        /// <param name="queueItem"></param>
        /// <returns></returns>
        private ESecurityOrderProcessingResultExtended ProvisionSubConservationService(GetSubConservationServiceResult subConsService, DeliveryServiceOrder order)
        {
            int errorCode;
            string errorMessage;
            string subconsServiceIdExternalRef = "aruba@" + subConsService.ServiceID.ToString(CultureInfo.InvariantCulture);
            var maxDurationInMonths = subConsService.Duration.GetValueOrDefault() * 12;
            var activatedOn = DateTime.Now.Date;
            var expiresOn = activatedOn.AddMonths(maxDurationInMonths).Date;

            if (string.IsNullOrWhiteSpace(subConsService.PECAddress))
            {
                var noPecAddressMsg = "No PEC Email address specified for {0} Service {1} Order {2} Customer {3}. Using order email."
                                        .FormatEx(
                                            classOfService,
                                            subConsService.ServiceID,
                                            order.Id,
                                            order.RegistryCustomerId
                                        );
                Trace.WriteLine(noPecAddressMsg);
            }

            // check login data
            if (string.IsNullOrWhiteSpace(subConsService.Login) || subConsService.Login.IndexOf('@') < 0) // position 0 is not valid
                throw new Exception($"Invalid login for serviceid: '{subConsService.ServiceID}' login: '{subConsService.Login}'");

            // create custom username
            var docFlyUserName = string.Concat("docfly_" , subConsService.Login.Substring(0, subConsService.Login.IndexOf('@')).Trim());

            // get if exists on docfly
            var docFlyUser = GetDocFlyUser(docFlyUserName);

            // boolean for check if user will be to create
            bool askToCreate = true;

            // if exists, check belonging
            if (docFlyUser != null && docFlyUser.data != null) 
            {
                if (!docFlyUser.data.statoUtente.Equals((int)ExternalProviders.DocFly3.Entities.UserStatus.ACTIVE))
                    throw new Exception(string.Concat("DF3 - docFlyUser ", docFlyUserName, " not active [ State: ", docFlyUser.data.statoUtente, "]"));

                // df3 - user already exists
                if (string.IsNullOrWhiteSpace(docFlyUser.data.riferimentoEsterno))
                {
                    // check if username already exists in ArubaDelivery and belong to LoginID
                    var listSrv = _bl.GetSubConservationServicesForCustomer(subConsService.CustomerID, true);
                    
                    // exists username in services
                    if (!listSrv.Any(a =>  a.LoginID.Equals(subConsService.LoginID)  // only services with same login
                                        && a.UserName.ToLowerInvariant().Equals(docFlyUserName.ToLowerInvariant(), StringComparison.InvariantCultureIgnoreCase) // equals username
                            ))
                        throw new Exception(string.Concat("DF3 - UserName ", docFlyUserName, " not associated at LoginID: ", subConsService.Login));
                }
                // df2 use external_service_ref
                else if (!docFlyUser.data.riferimentoEsterno.Equals(subconsServiceIdExternalRef))                
                    throw new Exception(string.Concat("DF2 - riferimentoEsterno ", docFlyUser.data.riferimentoEsterno, " not comparable with: ", subconsServiceIdExternalRef));

                //check if same username
                if (docFlyUserName.ToLower().Equals(docFlyUser.data.username.ToLower(), StringComparison.InvariantCultureIgnoreCase))
                    askToCreate = false; // skip create
            }

            // can create
            if (askToCreate)
            {
                // df3 only CreateDocFlyUser
                var docFlyCreateUserResponse = CreateDocFlyUser(
                        order,
                        subConsService,
                        subconsServiceIdExternalRef,
                        docFlyUserName,
                        expiresOn);                

                // docfly user creation failed
                if (!docFlyCreateUserResponse.Success)
                    throw new Exception($"Error '{docFlyCreateUserResponse.ErrorCode}': '{docFlyCreateUserResponse.ErrorMessage}'");

                // return null data
                if (docFlyCreateUserResponse.data == null)
                    throw new Exception($"CreateDocFlyUser return null data when create user '{docFlyUserName}'");

                // docfly not provide username
                if (docFlyCreateUserResponse.data.username == null)
                    throw new Exception($"CreateDocFlyUser return null 'username' when create user '{docFlyUserName}'");

                // check generate with same username
                if (!docFlyCreateUserResponse.data.username.ToLower().Equals(docFlyUserName.ToLower(), StringComparison.InvariantCultureIgnoreCase))
                    throw new Exception($"CreateDocFlyUser return different 'username' ('{docFlyCreateUserResponse.data.username}') requested: '{docFlyUserName}'");

                // use username
                docFlyUserName = docFlyCreateUserResponse.data.username;
            }

            // 5.2.3 attempt to store docfly username, activation and expiration dates for service
            //       also set service status to active
            if (!Delivery.TryUpdateActivatedSubConservationServiceData(
                subConsService.ServiceID,
                docFlyUserName,
                activatedOn,
                expiresOn,
                out errorCode,
                out errorMessage))
            {
                var errMsg = string.Format("Cannot update SubConservation provisioning data for Service {0}: {1} ({2})",
                    subConsService.ServiceID,
                    errorMessage,
                    errorCode);
                Trace.TraceError(errMsg);

                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA, errMsg);
            }

            return new ESecurityOrderProcessingResultExtended
            {
                Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded,
                OrderId = order.Id,
                ServiceId = subConsService.ServiceID,
                RegistryCustomerId = order.RegistryCustomerId,
                InitialServiceStatusId = subConsService.ServiceStatusID,
                ResultingServiceStatusId = (int)Business.DTO.Enums.ServiceStatus.Active,
                serviceData = null
            };
        }

        private GetInfoAziendaResponse GetDocFlyUser(string username)
        {
            try
            {
                var getInfoAzienda = new OPGetInfoAzienda(new GetInfoAziendaRequest()
                {
                    username = username,
                });

                getInfoAzienda.Run();

                var res = getInfoAzienda.Result;
                
                if (res == null || !res.Success)
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ORDER_PROVISIONING_DOCFLY_FAILURE,
                        "Unable to check user exists:", res.ErrorMessage);

                return res;
            }
            catch (WorkflowOperationException ex)
            {
                // Not Found
                if (ex.MessageCode.Code.Equals("ERR_DOCFLY_GET_INFO_AZIENDA"))
                    return null;

                throw new WorkflowOperationException(ex.MessageCode);
            }

        }

        private MigrationStatusResponse GetMigrationStatus(string username)
        {
            var getMigrationStatus = new DocFly.OPGetMigrationStatus(new UsernameRequest()
            {
                Username = username,
            });

            getMigrationStatus.Run();

            return getMigrationStatus.Result;
        }

        /// <summary>
        /// SWMP-4234 - Agosto 2022. Sostituito l'oggetto di output con il nuovo ESecurityOrderProcessingResultExtended che contiene 
        /// in più il ServiceData (necessario per calcolare correttamente lda data di scadenza di un rinnovo in caso in cui
        /// il processo si interrompa inaspettatamente)
        /// </summary>
        /// <param name="queueItem"></param>
        /// <returns></returns>
        private ESecurityOrderProcessingResultExtended ProvisionSubConservationServiceRenewUpgrade(GetSubConservationServiceResult subConsService, DeliveryServiceOrder order)
        {
            if (string.IsNullOrWhiteSpace(subConsService.PECAddress))
            {
                string noPecAddressMsg = "No PEC Email address specified for {0} Service {1} Order {2} Customer {3}. Using order email.".FormatEx(classOfService, subConsService.ServiceID, order.Id, order.RegistryCustomerId);
                Trace.WriteLine(noPecAddressMsg);
            }

            if (!subConsService.ExpiresOnUtc.HasValue)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ORDER_PROVISIONING_FAILED, "Invalid expiration date.");

            int storage = subConsService.NGBStorage;
            int? duration = subConsService.Duration;
            DateTime expirationDateUtc = subConsService.ExpiresOnUtc.Value;

            int upgradedStorage = 0;
            if (order.Lines.Any(l => l.IsUpgradeOrDowngrade))
            {
                upgradedStorage = order.Lines.Where(l => l.IsUpgradeOrDowngrade).Sum(l => l.Quantity);
                storage += upgradedStorage;
            }

            if (order.Lines.Any(l => l.IsRenewal))
            {
                var addedDuration = order.Lines.Where(l => l.IsRenewal && l.BundleId.HasValue).Max(l => l.Duration) / 12;
                duration += addedDuration;

                expirationDateUtc = expirationDateUtc.AddYears(addedDuration);
            }

            //Update space, status, expirationdate on docfly.
            var serviceStatusResponse = SetServiceStatus(Business.DTO.Enums.ServiceStatus.Active, subConsService.UserName);
            if (!serviceStatusResponse.Success)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_DOCFLY_SET_STATUS.AddPar(serviceStatusResponse.ErrorMessage));

            DocFlyResponseResult<GenericResponse> serviceExpirationDateResponse;
            if (order.Lines.Any(l => l.IsRenewal))
            {
                serviceExpirationDateResponse = SetServiceExpirationDate(expirationDateUtc, subConsService.UserName);
                if (!serviceExpirationDateResponse.Success)
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_DOCFLY_SET_EXPIRATIONDATE.AddPar(serviceExpirationDateResponse.ErrorMessage));
            }

            DocFlyResponseResult<SetQuotaResponse> serviceQuotaResponse;
            if (order.Lines.Any(l => l.IsUpgradeOrDowngrade))
            {
                serviceQuotaResponse = SetServiceQuota(upgradedStorage, subConsService.UserName);
                if (!serviceQuotaResponse.Success)
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_DOCFLY_SET_QUOTA.AddPar(serviceQuotaResponse.ErrorMessage));
            }

            //Activation date is setted only in importing order.
            DateTime? activationDate = null;
            if (subConsService.ServiceStatusID.Equals((int)Business.DTO.Enums.ServiceStatus.Importing))
                activationDate = DateTime.UtcNow;

            //set ServiceData - arricchisce il vecchio oggetto di output ESecurityOrderProcessingResult
            var sd = new ServiceData
            {
                ServiceID = subConsService.ServiceID,
                GbStorage = storage,
                Username = subConsService.UserName,
                Duration = duration,
                ActivatedOn = activationDate,
                ExpiresOn = expirationDateUtc
            };

            return new ESecurityOrderProcessingResultExtended
            {
                Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded,
                OrderId = order.Id,
                ServiceId = subConsService.ServiceID,
                RegistryCustomerId = order.RegistryCustomerId,
                InitialServiceStatusId = subConsService.ServiceStatusID,
                ResultingServiceStatusId = (int)Business.DTO.Enums.ServiceStatus.Active,
                serviceData = sd
            };
        }

        /// <summary>
        /// SWMP-4234 - Agosto 2022. Sostituito l'oggetto di output con il nuovo ESecurityOrderProcessingResultExtended che contiene 
        /// in più il ServiceData (necessario per calcolare correttamente lda data di scadenza di un rinnovo in caso in cui
        /// il processo si interrompa inaspettatamente)
        /// </summary>
        /// <param name="queueItem"></param>
        /// <returns></returns>
        private ESecurityOrderProcessingResultExtended CancelSubConservationService(int serviceId, GetSubConservationServiceResult subConsService, DeliveryServiceOrder order)
        {
            if (!Delivery.ChangeServiceStatus(serviceId, Business.DTO.Enums.ServiceStatus.Deleted))
            {
                var errMsg = "Cannot cancel SubConservation Service {0}".FormatEx(serviceId);
                Trace.TraceError(errMsg);
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ORDER_DELIVERY_CANNOT_CANCEL_SERVICE, errMsg);
            }

            return new ESecurityOrderProcessingResultExtended
            {
                OrderId = order.Id,
                ServiceId = serviceId,
                RegistryCustomerId = order.RegistryCustomerId,
                InitialServiceStatusId = subConsService.ServiceStatusID,
                ResultingServiceStatusId = (int)Business.DTO.Enums.ServiceStatus.Deleted,
                Status = Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded,
                serviceData = null,
            };
        }

        private CreateUserResponse CreateDocFlyUser(
            DeliveryServiceOrder order,
            GetSubConservationServiceResult subConsService,
            string externalRef,
            string username,
            DateTime expiresOn)
        {
            CreateUserResponse docFlyCreateUserResponse = null;

            try
            {
                // I nuovi utenti si creano su DF3
                using (var docFlySession = SubConservationProvisioningService[3].SignIn())
                {
                    //Getting anagraphic data userd to inizialize 'Responsabile conservazione' and 'Responsabile produzione' field
                    var anagInfo = CustomersReadOnly.GetAnagraficaExtendedByIDAnagrafica(subConsService.CustomerID);

                    var docClassesPurchased = subConsService.NClasses;
                    var gigabytesPurchased = subConsService.NGBStorage;

                    var fiscalCode = order.CustomerFiscalCode;
                    if (string.IsNullOrWhiteSpace(fiscalCode))
                        fiscalCode = order.CustomerVatNo;

                    int fiscalType = (int)order.RegistryCustomerTypeId;

                    // se il tipo utente è 3 (Azienda) faccio una chiamata su einvoicing perchè potrebbe essere una pa (tipo utente = 5)
                    if (order.RegistryCustomerTypeId == Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business)
                    {
                        var invoiceData = InvoiceReadModelInterface.GetInvoicingDataByServiceId(subConsService.Login, 1, Business.ReadModel.enums.InvoiceServiceType.ConservazioneSostitutiva, subConsService.ServiceID);

                        if (invoiceData != null)
                            fiscalType = (int)invoiceData.CustomerType;
                    }

                    var nUsers = subConsService.NUsers - 1; // -1 because the admin user is implicit.
                    docFlyCreateUserResponse = docFlySession.CreateUser(
                        new CreateUserRequest
                        {
                            resellerCode = docFlyApiResellerCode,
                            riferimentoEsterno = externalRef,
                            ragioneSociale = order.CustomerLastNameOrBusinessName,
                            codiceFiscale = fiscalCode,
                            partitaiva = order.CustomerVatNo,
                            pec = subConsService.PECAddress,
                            username = username,
                            email = order.CustomerEmail,
                            numUtenti = nUsers,
                            numArchivi = subConsService.NArchives,
                            numClassi = docClassesPurchased,
                            numGb = gigabytesPurchased,
                            dataScadenza = expiresOn,
                            indirizzo = order.CustomerAddress,
                            cap = order.CustomerZipCode,
                            comune = order.CustomerMunicipality,
                            provincia = order.CustomerProvince,
                            stato = order.CustomerCountry,
                            inviaEmailCredenziali = true,
                            inizializzaArchivio = true,
                            utenteDaAttivare = true,
                            anagraficaId = order.RegistryCustomerId,
                            ordineId = order.Id,
                            tipoTitolare = fiscalType // subConsUserType
                        });
                }
            }
            catch (Exception ex)
            {
                var errMsg = "{0}\n{1}".FormatEx(ex.Message ?? "No error information available",
                    ex.StackTrace ?? "No stack trace available");
                Trace.WriteLine(errMsg);
                docFlyCreateUserResponse = new CreateUserResponse
                {
                    Success = false,
                    message = new Dictionary<string, string> { { "error", errMsg } },
                    ErrorMessage = errMsg
                };
            }

            var nullResponseMsg = "Null response from DocFly API service.";
            docFlyCreateUserResponse = docFlyCreateUserResponse ?? new CreateUserResponse
            {
                Success = false,
                message = new Dictionary<string, string> { { "error", nullResponseMsg } },
                ErrorMessage = nullResponseMsg
            };
            return docFlyCreateUserResponse;
        }

        private DocFlyResponseResult<GenericResponse> SetServiceStatus(Business.DTO.Enums.ServiceStatus serviceStatus, string username)
        {
            DocFlyResponseResult<GenericResponse> response;
            int docFlyVersion = GetMigrationStatus(username).GetDocFlyVersionFromMigrationStatus();
            var service = SubConservationProvisioningService[docFlyVersion];

            try
            {
                using (var docFlySession = service.SignIn())
                {
                    response = docFlySession.SetStatus(new StatusRequest()
                    {
                        Username = username,
                        Status = serviceStatus
                    });

                    return response;
                }
            }
            catch (Exception ex)
            {
                var errMsg = "{0}\n{1}".FormatEx(ex.Message ?? "No error information available", ex.StackTrace ?? "No stack trace available");
                Trace.WriteLine(errMsg);

                response = new DocFlyResponseResult<GenericResponse>
                {
                    Success = false,
                    ErrorMessage = errMsg
                };
            }

            return response;
        }

        private DocFlyResponseResult<GenericResponse> SetServiceExpirationDate(DateTime expirationDateUtc, string username)
        {
            DocFlyResponseResult<GenericResponse> response;
            int docFlyVersion = GetMigrationStatus(username).GetDocFlyVersionFromMigrationStatus();
            var service = SubConservationProvisioningService[docFlyVersion];

            try
            {
                using (var docFlySession = service.SignIn())
                {
                    response = docFlySession.SetExpirationDate(new ExpirationDateRequest()
                    {
                        Username = username,
                        ExpirationDateUtc = expirationDateUtc
                    });

                    return response;
                }
            }
            catch (Exception ex)
            {
                var errMsg = "{0}\n{1}".FormatEx(ex.Message ?? "No error information available", ex.StackTrace ?? "No stack trace available");
                Trace.WriteLine(errMsg);

                response = new DocFlyResponseResult<GenericResponse>
                {
                    Success = false,
                    ErrorMessage = errMsg
                };
            }

            return response;
        }

        private DocFlyResponseResult<SetQuotaResponse> SetServiceQuota(int quotaGbIncrement, string username)
        {
            DocFlyResponseResult<SetQuotaResponse> response;
            int docFlyVersion = GetMigrationStatus(username).GetDocFlyVersionFromMigrationStatus();
            var service = SubConservationProvisioningService[docFlyVersion];

            try
            {
                using (var docFlySession = service.SignIn())
                {
                    response = docFlySession.SetQuota(new SetQuotaRequest()
                    {
                        Username = username,
                        SpaceIncrement = quotaGbIncrement
                    });

                    return response;
                }
            }
            catch (Exception ex)
            {
                var errMsg = "{0}\n{1}".FormatEx(ex.Message ?? "No error information available", ex.StackTrace ?? "No stack trace available");
                Trace.WriteLine(errMsg);

                response = new DocFlyResponseResult<SetQuotaResponse>
                {
                    Success = false,
                    ErrorMessage = errMsg
                };
            }

            return response;
        }

        private string CreateMissingPaymentMessage(
            int serviceId,
            DeliveryServiceOrder order)
        {
            string errMsg;
            var unpaidOrderItems = order
                    .Lines
                    .Where(x => !x.IsPaid && x.Price > 0)
                    .Aggregate(
                        // Id UniqueItemId ItemId ItemDescription Quantity Duration Price
                        new StringBuilder().AppendLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}".FormatEx(
                            "Id".PadRight(15),
                            "UniqueItemId".PadRight(15),
                            "ItemId".PadRight(15),
                            "ItemDescription".PadRight(35),
                            "Quantity".PadRight(15),
                            "Duration".PadRight(15),
                            "Price".PadRight(15))),
                        (sb, line) =>
                        {
                            return sb.AppendLine(
                                "{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}".FormatEx(
                                    order.Id.ToString().PadRight(15),
                                    line.UniqueItemId.ToString().PadRight(15),
                                    (line.ItemId ?? 0).ToString().PadRight(15),
                                    (line.ItemDescription ?? "").PadRight(35),
                                    line.Quantity.ToString().PadRight(15),
                                    line.Duration.ToString().PadRight(15),
                                    (line.Price ?? 0m).ToString()).PadRight(15));
                        });

            errMsg = string.Format(
                "Skipping processing of [{0}] Service {1}.\nSome order items in {2} were not paid:\n{3}",
                classOfService,
                serviceId,
                string.IsNullOrWhiteSpace(order.MultiOrderId) ? order.Id.ToString() : order.MultiOrderId,
                unpaidOrderItems);
            return errMsg;
        }

        private static ESecurityOrderProcessingResponse PrepareProcessingResult(
            ESecurityOrderProcessingResponse response)
        {
            var results = response.Results;
            var totalRecordsProcessed = results.Count();
            var totalSucceededProcs = results.Count(r => r.Status == Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Succeeded);
            var totalAlreadyProcessed = results.Count(r => r.Status == Business.ReadModel.Enums.ESecurityOrderProcessingStatus.AlreadyProcessed);
            var failedProcs = results.Where(r => r.Status == Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Failed).ToList();
            var totalFailedProcs = failedProcs.Count;
            var totalSkippedProcs = results.Count(r => r.Status == Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped);

            var procResultMsg = "{0} total service orders processed, {1} already processed, {2} succeeded, {3} failed, {4} skipped."
                .FormatEx(totalRecordsProcessed,
                          totalAlreadyProcessed,
                          totalSucceededProcs,
                          totalFailedProcs,
                          totalSkippedProcs);
            Trace.WriteLine(procResultMsg);

            if (totalFailedProcs > 0)
            {
                var failedProcsLog = failedProcs.Aggregate(
                        new StringBuilder().AppendLine(),
                        (sb, r) =>
                        {
                            sb.AppendLine("Class of Service: " + r.ClassOfServiceDescription ?? "?");
                            sb.AppendLine("Service: " + r.ServiceId);
                            sb.AppendLine("Order: " + r.OrderId);
                            sb.AppendLine("Error Code: " + r.ErrorCode.GetValueOrDefault(0));
                            sb.AppendLine("Error: " + (r.ErrorMessage ?? "An unexpected error occurred. No additional information."));
                            sb.AppendLine();
                            return sb;
                        }).AppendLine().ToString();

                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_ORDER_PROCESSING_FAILED,
                    "The following Service Orders were not provisioned: {0}\n{1}".FormatEx(
                        failedProcsLog,
                        procResultMsg));
            }

            // remove skipped items from resultset
            response.Results = results.Where(x => x.Status != Business.ReadModel.Enums.ESecurityOrderProcessingStatus.Skipped).ToList();
            response.TotalRecordsProcessed = totalRecordsProcessed;
            response.TotalAlreadyProcessed = totalAlreadyProcessed;
            response.TotalSkipped = totalSkippedProcs;
            response.TotalSucceeded = totalSucceededProcs;
            return response;
        }

    }
}
