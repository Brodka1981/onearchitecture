using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.Office365.Provisioning;
using System;
using System.Diagnostics;
using System.Linq;

namespace Aruba.Workflow.Office365.Schedulers
{
    /// <summary>
    /// OPProcessActiveOffice365Orders: wf/op che riattiva sottoscrizioni scadute o sospese oppure per aggiornare il numero delle licenze
    /// </summary>
    internal class OPProcessActiveOffice365Orders : OPBaseProcessOffice365Orders
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessActiveOffice365Orders(ProcessOffice365OrdersRequest parameter)
            : base(parameter)
        {
        
        }

        public override void Run()
        {
            ArubaTechnorailDAL techdal = new ArubaTechnorailDAL();
            ArubaTechnorailEntities techdalContext = techdal.ArubaTechnorailContext;
            this.Result = new ProcessOffice365OrderResult();

            using (var scope = new SingleOperationMemoryTraceScope())
            {
                try
                {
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

                    switch (service.ServiceStatusID)
                    {
                        case (int)ServiceStatuses.Active:
                        case (int)ServiceStatuses.ToBeUpgraded:
                        case (int)ServiceStatuses.Suspended:

                            break;

                        default:

                            var message = "ServiceStatusID is not Active, ToBeUpgraded or Suspended ";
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
                        if (service.ExpiresOnUtc == null)
                            throw new NotSupportedException("service ExpiresOnUtc is null");

                        ////Get anagrafica and set phone number                
                        //var usp_GetAnagraficaDetails = techdalContext.USP_GetAnagraficaDetails(service.CustomerID).ToList();
                        //order.CustomerPhone = !string.IsNullOrWhiteSpace(usp_GetAnagraficaDetails.Select(a => a.Cell).SingleOrDefault())
                        //    ? usp_GetAnagraficaDetails.Select(a => a.Cell).SingleOrDefault()
                        //    : !string.IsNullOrWhiteSpace(usp_GetAnagraficaDetails.Select(a => a.Tel).SingleOrDefault())
                        //        ? usp_GetAnagraficaDetails.Select(a => a.Tel).SingleOrDefault()
                        //        : null;


                        var provisioningData = office365ProvisioningHelper.Map(service, order);
                        CheckAndTryConfirmCustomerAcceptance(service, office365ProvisioningHelper, provisioningData);

                        var serviceExpirationDate = service.ExpiresOnUtc.Value;
                        var orderLinesUpgrade = linesToProcess.Where(p => !p.IsRenewal);
                        var orderLinesRenew = linesToProcess.Where(p => p.IsRenewal);

                        if (orderLinesRenew.Any() && service.ServiceStatusID != (int)ServiceStatuses.Active)
                        {
                            //Called to activate subscription if it is expired on Microsoft system
                            //chiamata del metodo reactive-subscr del'helper per riattivare una sottoscrizione sospesa o scaduta su MS 
                            office365ProvisioningHelper.ReactivateSusbscription(provisioningData);
                        }

                        foreach (var item in orderLinesUpgrade)
                        {
                            service.NumberOfSeats += item.Quantity;
                            provisioningData.Office365PurchasedLicenses += item.Quantity;

                            //Update Microsoft licenses
                            //chiamata del metodo update-order dell'helper per aggiornare il numero delle licenze di una sottoscrizione attiva
                            provisioningData = office365ProvisioningHelper.UpdateOrder(provisioningData);

                            deliveryModelInterface.ChangeOffice365Status(service.ServiceID, (int)ServiceStatuses.Active, service.NumberOfSeats, null, null, null, null, null, null, null);

                            technoSrvReadModelInterface.SetOffice365OrderAsProcessed(item.UniqueItemId, serviceExpirationDate.ToLocalTime());
                        }

                        foreach (var item in orderLinesRenew)
                        {
                            serviceExpirationDate = service.ExpiresOnUtc.Value.AddMonths(item.Duration);

                            deliveryModelInterface.SetOffice365ServiceDuration(service.ServiceID, item.Duration);
                            deliveryModelInterface.ChangeOffice365Status(service.ServiceID, (int)ServiceStatuses.Active, null, serviceExpirationDate, null, null, null, null, null, null);

                            technoSrvReadModelInterface.SetOffice365OrderAsProcessed(item.UniqueItemId, serviceExpirationDate.ToLocalTime());
                        }

                        if (service.ServiceStatusID == (int)ServiceStatuses.Suspended)
                        {
                            this.Result.NotificationsToBeSent.Add(new Office365Notification()
                            {
                                Type = Office365Notification.NotificationType.SERVICE_REACTIVATED,
                            });
                        }
                        else if (orderLinesUpgrade.Any())
                        {
                            this.Result.NotificationsToBeSent.Add(new Office365Notification()
                            {
                                Type = Office365Notification.NotificationType.SERVICE_UPGRADED,
                            });
                        }

                        this.Result.ServiceExpiresOnUtc = service.ExpiresOnUtc.Value;
                        this.Result.ResultingServiceStatusId = (int)ServiceStatuses.Active;
                        this.Result.Status = Office365OrderProcessingStatus.Succeeded;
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
