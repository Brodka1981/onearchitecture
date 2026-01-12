using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.DnsProvider;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Provisioning;
using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Technorail.DAL;
using System.Runtime.Remoting.Contexts;

namespace Aruba.Workflow.Office365.Schedulers
{
    /// <summary>
    /// OPProcessActivatingOffice365Orders: wf/op che esegue l'attivazione di una sottoscrizione MSO365 acquistata per la prima volta da un cliente Aruba
    /// </summary>
    internal class OPProcessActivatingOffice365Orders : OPBaseProcessOffice365Orders
    {
        private readonly string ApplicationId = "OneArchitecture.ActivatingOffice365";

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessActivatingOffice365Orders(ProcessOffice365OrdersRequest parameter)
            : base(parameter)
        {

        }

        public override void Run()
        {
            ArubaTechnorailDAL techdal = new ArubaTechnorailDAL();
            ArubaTechnorailEntities techdalContext = techdal.ArubaTechnorailContext;
            var dns = new DnsHelper(this.ClientIP, ApplicationId);
            this.Result = new ProcessOffice365OrderResult();
            using (var scope = new SingleOperationMemoryTraceScope())
            {
                try
                {
                    var tecno = new TECHNO_SERV_ReadModelInterface(null);
                    if (!Parameter.ServiceID.HasValue)
                    {
                        var message = "Missing ServiceID parameter";
                        // Set service notes
                        deliveryModelInterface.TryInsertServiceNote(this.Result.ServiceId, message, UserContext.UserName);
                        SetFailedStatus(this.Result, message);

                        return;
                    }

                    var serviceOrderToProcess = deliveryReadModelInterface.GetAndLockServiceOrderToProcessByServiceId(Parameter.ServiceID.Value);

                    this.Result.ServiceId = serviceOrderToProcess.ServiceId;
                    this.Result.OrderId = serviceOrderToProcess.OrderId;

                    var order = technoCommReadModelInterface.GetDeliveryServiceOrder(serviceOrderToProcess.OrderId);
                    if (order == null)
                    {
                        var orderNotFoundMsg = "Service Order {1} not found.".FormatEx(serviceOrderToProcess.OrderId);

                        Trace.TraceWarning(orderNotFoundMsg);

                        this.Result.Status = Office365OrderProcessingStatus.Failed;
                        this.Result.ErrorMessage = orderNotFoundMsg;

                        return;
                    }

                    this.Result.RegistryCustomerId = order.RegistryCustomerId;

                    //Get last service not yet preocessed among fulfilled orders
                    var service = deliveryReadModelInterface.GetOffice365ServiceByServiceID(serviceOrderToProcess.ServiceId);

                    if (service.ServiceStatusID != (int)ServiceStatuses.Activating)
                    {
                        var message = "ServiceStatusID is not Activating";
                        // Set service notes
                        deliveryModelInterface.TryInsertServiceNote(this.Result.ServiceId, message, UserContext.UserName);
                        SetFailedStatus(this.Result, message);

                        return;
                    }

                    // Check if order paid, not canceled and not processed
                    var isValidOrderData = ValidateOrderData(this.Result, serviceOrderToProcess, order, service);
                    if (!isValidOrderData)
                        return;

                    Trace.WriteLine("Processing Service {0}, Order {1} for Customer {2}...".FormatEx(
                        serviceOrderToProcess.ServiceId,
                        serviceOrderToProcess.OrderId,
                        order.RegistryCustomerId));

                    BeginTransaction();

                    var linesToProcess = order.Lines.Where(p => !p.IsProcessed).ToList();

                    this.Result.InitialServiceStatusId = service.ServiceStatusID;
                    this.Result.ResultingServiceStatusId = service.ServiceStatusID;

                    using (var office365ProvisioningHelper = new Office365ProvisioningHelper(this.UserContext, this.ClientIP))
                    {
                        this.Result.ResultingServiceStatusId = (int)ServiceStatuses.Activating;
                        this.Result.Status = Office365OrderProcessingStatus.Activating;

                        if (linesToProcess.Count != 1)
                            throw new NotSupportedException();

                        var item = linesToProcess[0];

                        if (!service.CorrelationServiceID.HasValue)
                        {
                            if (string.IsNullOrWhiteSpace(service.PartnerCenterCustomerId))
                            {
                                //Check if just exists a MS username for this PrimaryDomainName
                                var office365Services = deliveryReadModelInterface
                                    .GetOffice365ServicesByUsernameMicrosoft(service.UserNameMicrosoft)
                                    .ToList();

                                if (office365Services != null && office365Services.Count > 0)
                                {
                                    var selectedUserName = office365Services.Where(p => !string.IsNullOrWhiteSpace(p.PartnerCenterCustomerId))
                                        .OrderByDescending(p => p.ServiceID)
                                        .FirstOrDefault(un => un.ServiceStatusID != (int)ServiceStatuses.Deleted);

                                    if (selectedUserName != null)
                                    {
                                        service.PartnerCenterCustomerId = selectedUserName.PartnerCenterCustomerId;
                                    }
                                }
                            }

                            //Get anagrafica and set phone number
                            var usp_GetAnagraficaDetails = techdalContext.USP_GetAnagraficaDetails(order.RegistryCustomerId /*RegistryCustomerId == IdAnagrafica*/).ToList();
                            order.CustomerPhone = !string.IsNullOrWhiteSpace(usp_GetAnagraficaDetails.Select(a => a.Cell).SingleOrDefault())
                                ? usp_GetAnagraficaDetails.Select(a => a.Cell).SingleOrDefault()
                                : !string.IsNullOrWhiteSpace(usp_GetAnagraficaDetails.Select(a => a.Tel).SingleOrDefault())
                                    ? usp_GetAnagraficaDetails.Select(a => a.Tel).SingleOrDefault()
                                    : null;

                            var provisioningData = office365ProvisioningHelper.Map(service, order);
                            provisioningData.Office365PurchasedLicenses = item.Quantity;

                            //Create Customer and Admin User
                            if (string.IsNullOrWhiteSpace(provisioningData.PartnerCenterCustomerId))
                            {
                                provisioningData = office365ProvisioningHelper.CreatePartnerCenterCustomer(provisioningData);
                            }

                            //Add, to the Default Relationship, AdminAgent Group, Microsoft Entra Roles and AutoExtend AdminRelationship
                            bool groupAdded = false;
                            if (!string.IsNullOrWhiteSpace(provisioningData.PartnerCenterCustomerId))
                            {
                                groupAdded = office365ProvisioningHelper.CheckGroupToDefaultRelationshipAdded(provisioningData);
                                if (!groupAdded)
                                {
                                    provisioningData = office365ProvisioningHelper.AddGroupToDefaultRelationship(provisioningData);
                                }
                            }
                            //WAIT UNTILS IS SET
                            System.Threading.Thread.Sleep(180000);
                            //Add password to  admin
                            if (!string.IsNullOrWhiteSpace(provisioningData.PartnerCenterCustomerId) &&
                                string.IsNullOrWhiteSpace(provisioningData.ArubaAdminPartnerCenterCustomerUserId))
                            {
                                provisioningData = office365ProvisioningHelper.SetArubaAdminPassword(provisioningData);
                            }

                            //get refresh token if exist
                            Office365InternalCerberoTenantsResult office365InternalCerberoTenantResult = deliveryReadModelInterface.GetOffice365InternalCerberoTenant(provisioningData.PartnerCenterCustomerId);
                            string refreshTokenGraph = null;
                            if (office365InternalCerberoTenantResult != null)
                            {
                                refreshTokenGraph = tecno.GetServicePasswordCerberoConcatenation(CerberoServiceType.Office365, office365InternalCerberoTenantResult.InternalCerberoTenantID);
                                provisioningData.Office365InternalCerberoTenantID = office365InternalCerberoTenantResult.InternalCerberoTenantID;
                            }
                            provisioningData.Office365RefreshTokenGraph = refreshTokenGraph;

                            //Add User client
                            provisioningData = office365ProvisioningHelper.CreateCustomerDomainAndCustomerAdminUser(provisioningData);

                            //Add Acceptance
                            CheckAndTryConfirmCustomerAcceptance(service, office365ProvisioningHelper, provisioningData);

                            //Send Authorization
                            //No other if, change status to "IN APPROVAL"
                            if (provisioningData.Office365RefreshTokenGraph == null)
                            {
                                deliveryReadModelInterface.CreateAuthorizationLinkByServiceID(service.ServiceID);
                                deliveryReadModelInterface.SetOffice365InternalCerberoTenants(service.PartnerCenterCustomerId ?? provisioningData.PartnerCenterCustomerId);
                                this.Result.NotificationsToBeSent.Add(new Office365Notification()
                                {
                                    Username = provisioningData.CustomerAdminUserName,
                                    Password = new SecureString(provisioningData.CustomerAdminUserPassword),
                                    Type = Office365Notification.NotificationType.SERVICE_PASSWORD_AND_PERMISSIONS,
                                });

                                deliveryModelInterface.ChangeOffice365Status(service.ServiceID, (int)ServiceStatuses.InApproval, null, null, null, null, null, this.ContextUserName, null, null);
                                this.Result.Status = Office365OrderProcessingStatus.InApproval;
                                this.Result.ResultingServiceStatusId = (int)ServiceStatuses.InApproval;
                            }

                            //Add Domain
                            if (!String.IsNullOrWhiteSpace(provisioningData.Office365RefreshTokenGraph) &&
                                !string.IsNullOrWhiteSpace(provisioningData.PartnerCenterCustomerId) &&
                                !string.IsNullOrWhiteSpace(provisioningData.ArubaAdminPartnerCenterCustomerUserId) &&
                                string.IsNullOrWhiteSpace(provisioningData.Office365DomainNameVerificationLabel))
                            {
                                provisioningData.Office365DomainName = provisioningData.Office365DomainName.Replace(" ", "");
                                provisioningData = office365ProvisioningHelper.TryAddExternalDomain(provisioningData);

                                if (!string.IsNullOrWhiteSpace(provisioningData.Office365DomainNameVerificationLabel))
                                {
                                    if (!provisioningData.Office365DomainNameVerified)
                                    {
                                        switch (provisioningData.DomainConfigurationTypeID)
                                        {
                                            case (int)Office365DomainTypes.Third_Level_Aruba:
                                                string errorMessage = null;

                                                if (!dns.SetVerificationRecord(provisioningData.Office365DomainName, provisioningData.Office365DomainNameVerificationLabel, out errorMessage))
                                                {
                                                    deliveryModelInterface.InsertServiceNote(service.ServiceID, $"Unable to create a txt record in our dns. Details: {errorMessage}", UserContext.UserName);
                                                    Trace.TraceWarning("unable to create a txt record in our dns. It might have been already created.");
                                                }

                                                var domainRedirection = new ReadModel.REDIRECT.DomainRedirection()
                                                {
                                                    DomainName = provisioningData.Office365DomainName,
                                                    DestinationUrl = "portal.office.com",
                                                    Protocol = "https",
                                                    RedirectType = "301"
                                                };
                                                redirectModelInterface.SetDomainRedirect(domainRedirection);
                                                break;

                                            case (int)Office365DomainTypes.Second_Level_Custom_Aruba:

                                                var domain = technoSrvReadModelInterface.GetDomainDetail(provisioningData.Office365DomainName);
                                                if (domain == null)
                                                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_BACKUPDNS_MISSINGDOMAIN.AddPar(provisioningData.Office365DomainName));

                                                dns.BackupHost(domain.DomainId, domain.DomainName, domain.ServiceArticleId);
                                                dns.InsertHost(provisioningData.Office365DomainName, provisioningData.Office365DomainNameVerificationLabel);
                                                break;
                                            default:
                                                {
                                                    // no dns management
                                                    this.Result.NotificationsToBeSent.Add(new Office365Notification()
                                                    {
                                                        Type = Office365Notification.NotificationType.SERVICE_DNS_CONFIGURATION,
                                                    });
                                                }
                                                break;
                                        }
                                    }

                                    office365ProvisioningHelper.UpdateService(provisioningData);
                                }
                            }

                            string messageExceptionVerifyDomain = "";


                            //Verify Domain, change if
                            if (!String.IsNullOrWhiteSpace(provisioningData.Office365RefreshTokenGraph) &&
                                !string.IsNullOrWhiteSpace(provisioningData.PartnerCenterCustomerId) &&
                                !string.IsNullOrWhiteSpace(provisioningData.ArubaAdminPartnerCenterCustomerUserId) &&
                                !provisioningData.Office365DomainNameVerified)
                            {
                                var resultExternalDomain = office365ProvisioningHelper.TryConfirmExternalDomain(provisioningData);
                                messageExceptionVerifyDomain = resultExternalDomain.Exception != null ? resultExternalDomain.Exception?.Message : "";
                                provisioningData = resultExternalDomain.Result;
                                if (!provisioningData.Office365DomainNameVerified)
                                {
                                    Trace.TraceInformation("Domain verification incomplete. Wait for DNS setup, cache propagation or check trace for errors.");
                                }
                            }

                            //Creation Subscription
                            if (!String.IsNullOrWhiteSpace(provisioningData.Office365RefreshTokenGraph) &&
                                !string.IsNullOrWhiteSpace(provisioningData.PartnerCenterCustomerId) &&
                                !string.IsNullOrWhiteSpace(provisioningData.ArubaAdminPartnerCenterCustomerUserId) &&
                                provisioningData.Office365DomainNameVerified)
                            {
                                provisioningData = office365ProvisioningHelper.PlaceOrder(provisioningData);
                                if (!string.IsNullOrEmpty(provisioningData.Office365CatalogItemId))
                                {
                                    deliveryModelInterface.InsertServiceNote(service.ServiceID, $"Creato ordine sul Partner Center di Microsoft: Id-ordine: {provisioningData.Office365OrderId} - Catalog Item Id del prodotto: {provisioningData.Office365CatalogItemId}", UserContext.UserName);
                                }
                                try
                                {
                                    office365ProvisioningHelper.AssignLicenseToCustomerAdminUser(provisioningData);
                                }
                                catch (Exception ex)
                                {
                                    var note = string.Format("Can't assign license to customer admin user ({0})", ex.Message);
                                    deliveryModelInterface.InsertServiceNote(service.ServiceID, note, UserContext.UserName);
                                }

                                var serviceActivationDate = DateTime.UtcNow.Date;
                                var serviceExpirationDate = serviceActivationDate.AddMonths(item.Duration);

                                deliveryModelInterface.ChangeOffice365Status(service.ServiceID, (int)ServiceStatuses.Active, null, serviceExpirationDate, serviceActivationDate, null, DateTime.UtcNow, this.ContextUserName, null, null);
                                technoSrvReadModelInterface.SetOffice365OrderAsProcessed(item.UniqueItemId, serviceExpirationDate.ToLocalTime());

                                this.Result.NotificationsToBeSent.Add(new Office365Notification()
                                {
                                    Username = provisioningData.CustomerAdminUserName,
                                    Password = new SecureString(string.Empty), //new SecureString(provisioningData.CustomerAdminUserPassword),
                                    Type = Office365Notification.NotificationType.SERVICE_ACTIVATED,
                                });

                                this.Result.ServiceExpiresOnUtc = serviceExpirationDate;
                                this.Result.ResultingServiceStatusId = (int)ServiceStatuses.Active;
                                this.Result.Status = Office365OrderProcessingStatus.Succeeded;
                            }

                            if (!String.IsNullOrWhiteSpace(provisioningData.Office365RefreshTokenGraph) &&
                                !string.IsNullOrWhiteSpace(provisioningData.PartnerCenterCustomerId) &&
                                !string.IsNullOrWhiteSpace(provisioningData.ArubaAdminPartnerCenterCustomerUserId)
                                && !provisioningData.Office365DomainNameVerified)
                            {
                                string additionalMessageWaitValidation = "";
                                switch (provisioningData.DomainConfigurationTypeID)
                                {
                                    case (int)Office365DomainTypes.Third_Level_Aruba:
                                        additionalMessageWaitValidation = "for Third Level Aruba ";
                                        break;

                                    case (int)Office365DomainTypes.Second_Level_Custom_Aruba:
                                        additionalMessageWaitValidation = "for Second Level Aruba ";
                                        break;
                                    default:
                                        additionalMessageWaitValidation = "for Client Domain";
                                        break;
                                }
                                deliveryModelInterface.InsertServiceNote(provisioningData.ServiceID, $"Wait domain validation {additionalMessageWaitValidation}, see log for more info", "");
                                this.Result.ErrorMessage = $"Wait domain validation,  message in calling domain/verify: {messageExceptionVerifyDomain}";
                                this.Result.Status = Office365OrderProcessingStatus.Activating;
                            }
                        }
                        else
                        {
                            ////Get anagrafica and set phone number
                            //var usp_GetAnagraficaDetails = techdalContext.USP_GetAnagraficaDetails(order.RegistryCustomerId /*RegistryCustomerId == IdAnagrafica*/).ToList();
                            //order.CustomerPhone = !string.IsNullOrWhiteSpace(usp_GetAnagraficaDetails.Select(a => a.Cell).SingleOrDefault())
                            //    ? usp_GetAnagraficaDetails.Select(a => a.Cell).SingleOrDefault()
                            //    : !string.IsNullOrWhiteSpace(usp_GetAnagraficaDetails.Select(a => a.Tel).SingleOrDefault())
                            //        ? usp_GetAnagraficaDetails.Select(a => a.Tel).SingleOrDefault()
                            //        : null;

                            var provisioningData = office365ProvisioningHelper.Map(service, order);

                            CheckAndTryConfirmCustomerAcceptance(service, office365ProvisioningHelper, provisioningData);

                            provisioningData.Office365PurchasedLicenses = item.Quantity;
                            provisioningData = office365ProvisioningHelper.PlaceOrder(provisioningData);
                            if (!string.IsNullOrEmpty(provisioningData.Office365CatalogItemId))
                            {
                                deliveryModelInterface.InsertServiceNote(service.ServiceID, $"Creato ordine sul Partner Center di Microsoft: Id-ordine: {provisioningData.Office365OrderId} - Catalog Item Id del prodotto: {provisioningData.Office365CatalogItemId}", UserContext.UserName);
                            }

                            var serviceActivationDate = DateTime.UtcNow.Date;
                            var serviceExpirationDate = serviceActivationDate.AddMonths(item.Duration);

                            deliveryModelInterface.ChangeOffice365Status(service.ServiceID, (int)ServiceStatuses.Active, null, serviceExpirationDate, serviceActivationDate, null, DateTime.UtcNow, this.ContextUserName, null, null);
                            technoSrvReadModelInterface.SetOffice365OrderAsProcessed(item.UniqueItemId, serviceExpirationDate.ToLocalTime());

                            this.Result.NotificationsToBeSent.Add(new Office365Notification()
                            {
                                Username = provisioningData.CustomerAdminUserName,
                                Password = new SecureString(string.Empty),
                                Type = Office365Notification.NotificationType.SERVICE_ACTIVATED,
                            });

                            this.Result.ServiceExpiresOnUtc = serviceExpirationDate;
                            this.Result.ResultingServiceStatusId = (int)ServiceStatuses.Active;
                            this.Result.Status = Office365OrderProcessingStatus.Succeeded;
                        }
                    }

                    Trace.WriteLine("Service {0}, Order {1} for Customer {2} processed with Status {3}.".FormatEx(
                        serviceOrderToProcess.ServiceId,
                        serviceOrderToProcess.OrderId,
                        order.RegistryCustomerId,
                        this.Result.Status));

                    // Set ServiceOrderToProcessed table
                    HandleProcessOrderResult(this.Result, serviceOrderToProcess);

                    // Commit transaction
                    CommitTransaction();

                    // Send operation notification
                    SendNotifications(this.Result);
                }
                catch (WorkflowOperationException wex)
                {
                    SafeRollback();

                    var errorMessage = wex.GetDescription();
                    Trace.TraceError(errorMessage);

                    // Set service notes
                    deliveryModelInterface.TryInsertServiceNote(this.Result.ServiceId, wex.Message, UserContext.UserName);

                    SetFailedStatus(this.Result, errorMessage);
                }
                catch (Interfaces.Office365.Exceptions.CultureNotFoundException ex)
                {
                    SafeRollback();

                    string errorMessage = GetProcessingErrorMessage(this.Result, ex);
                    Trace.TraceError(errorMessage);

                    // Set service notes
                    deliveryModelInterface.TryInsertServiceNote(this.Result.ServiceId, ex.Message, UserContext.UserName);

                    // Change service status to ActivatingError
                    deliveryModelInterface.ChangeOffice365Status(this.Result.ServiceId, (int)ServiceStatuses.ActivatingError, null, null, null, null, null, null, null, null);

                    SetFailedStatus(this.Result, errorMessage);
                }
                catch (Interfaces.Office365.PowerShell.MsOnlineConnectException mex)
                {
                    // Insert note only for non MsOnlineConnectException exceptions
                    SafeRollback();

                    string errorMessage = GetProcessingErrorMessage(this.Result, mex);
                    Trace.TraceError(errorMessage);

                    SetFailedStatus(this.Result, errorMessage);
                }
                catch (Interfaces.Office365.PowerShell.MsOnlineNewDomainException ex)
                {
                    SafeRollback();

                    string errorMessage = GetProcessingErrorMessage(this.Result, ex);
                    Trace.TraceError(errorMessage);

                    // Set service notes
                    deliveryModelInterface.TryInsertServiceNote(this.Result.ServiceId, ex.Message, UserContext.UserName);

                    // Change service status to ActivatingError
                    deliveryModelInterface.ChangeOffice365Status(this.Result.ServiceId, (int)ServiceStatuses.ActivatingError, null, null, null, null, null, null, null, null);

                    // Send mail to customer
                    this.Result.NotificationsToBeSent.Add(new Office365Notification()
                    {
                        Type = Office365Notification.NotificationType.SERVICE_ACTIVATING_ERROR,
                    });
                    SendNotifications(this.Result);

                    SetFailedStatus(this.Result, errorMessage);
                }
                catch (RefreshTokenExpiredException ex)
                {
                    base.ExecuteWorkflowAsync("Aruba.Workflow.Office365",
                        "Aruba.Workflow.Office365.Schedulers.WFSendAdminAlertOffice365Email",
                        new SendAdminAlertOffice365Email()
                        {
                            Message = $"Provisioning Office365: {ex.Message}",
                        });

                    SafeRollback();

                    string errorMessage = GetProcessingErrorMessage(this.Result, ex);
                    Trace.TraceError(errorMessage);

                    // Set service notes
                    deliveryModelInterface.TryInsertServiceNote(this.Result.ServiceId, ex.Message, UserContext.UserName);

                    SetFailedStatus(this.Result, errorMessage);
                }
                catch (Exception ex)
                {
                    SafeRollback();

                    string errorMessage = GetProcessingErrorMessage(this.Result, ex);
                    Trace.TraceError(errorMessage);

                    // Set service notes
                    deliveryModelInterface.TryInsertServiceNote(this.Result.ServiceId, ex.Message, UserContext.UserName);

                    SetFailedStatus(this.Result, errorMessage);
                }
                finally
                {
                    if (techdalContext != null)
                    {
                        techdalContext.Dispose();
                    }
                }

                this.Result.Trace = scope.ToString();
            }

        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
