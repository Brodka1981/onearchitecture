using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSchedulerConnectivityAutoRenewAlertsAndActions : OperationBase<DTO.SchedulerConnectivityAutoRenewAlertsAndActionsParameter, ReadModel.SchedulerConnectivityAutoRenewAlertsAndActionsResult, NullWorkflowOperationValidator<DTO.SchedulerConnectivityAutoRenewAlertsAndActionsParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private const string ACTION_CODE_SUSPEND = "SUSPEND";
        private const string ACTION_CODE_SUSPEND_REVERSED_SDD = "SUSPEND_REVERSED_SDD";
        private const string ACTION_CODE_DEACTIVATE = "DEACTIVATE";

        public OPSchedulerConnectivityAutoRenewAlertsAndActions(DTO.SchedulerConnectivityAutoRenewAlertsAndActionsParameter parameter) : base(parameter) { }

        private static readonly TimeSpan? ProcessingMinTimeOfDay = DateTimeTimeOfDayUtility.TryParseTimeOfDay(ConfigurationManager.AppSettings.Get("Fiber.AutoRenewAlertsAndActions.ProcessingMinTimeOfDay"));
        private static readonly TimeSpan? ProcessingMaxTimeOfDay = DateTimeTimeOfDayUtility.TryParseTimeOfDay(ConfigurationManager.AppSettings.Get("Fiber.AutoRenewAlertsAndActions.ProcessingMaxTimeOfDay"));
        private static readonly bool IsRevertedSddAutomaticSuspensionEnabled = ConfigurationManager.AppSettings.Get("Fiber.RevertedSdd.AutomaticSuspension").ToBool(true);

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;

        private int daysFromExpirationSuspension = 0;
        private int daysFromExpirationDeactivation = 0;

        public override void Run()
        {
            if ((ProcessingMinTimeOfDay.HasValue && DateTime.Now.TimeOfDay < ProcessingMinTimeOfDay.Value) || (ProcessingMaxTimeOfDay.HasValue && DateTime.Now.TimeOfDay > ProcessingMaxTimeOfDay.Value))
            {
                Result = new ReadModel.SchedulerConnectivityAutoRenewAlertsAndActionsResult { IsProcessingWindow = false };
                return;
            }

            //This workflow take all position to renew and send notification or make action
            Result = new ReadModel.SchedulerConnectivityAutoRenewAlertsAndActionsResult() { Details = new List<ReadModel.SchedulerConnectivityAutoRenewAlertsAndActionsDetail>(), IsProcessingWindow = true };

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);

            //Fiber
            var daysFromExpire = Parameter.Details.Min(d => d.DaysFromExpire);
            var daysBeforeExpire = -daysFromExpire;
            var fibersToRenew = deliveryReadModelInterface.GetFiberToAutoRenew(daysBeforeExpire);
            Result.NumServicesToAutorenewFound = fibersToRenew.Count;

            List<ReadModel.FiberServiceRevertedSddToSuspend> revertedSddToSuspend = GetRevertedSddToSuspend();

            var configurationSuspension = Parameter.Details.OrderBy(c => c.DaysFromExpire).FirstOrDefault(d => d.ActionCode == ACTION_CODE_SUSPEND);
            if (configurationSuspension != null)
            {
                daysFromExpirationSuspension = configurationSuspension.DaysFromExpire;
            }

            var configurationDeactivation = Parameter.Details.OrderBy(c => c.DaysFromExpire).FirstOrDefault(d => d.ActionCode == ACTION_CODE_DEACTIVATE);
            if (configurationDeactivation != null)
            {
                daysFromExpirationDeactivation = configurationDeactivation.DaysFromExpire;
            }

            foreach (var fiberToRenew in fibersToRenew)
            {
                ReadModel.SchedulerConnectivityAutoRenewAlertsAndActionsDetail detailResult = null;
                ReadModel.FiberService service = null;
                ReadModel.FiberOrderInfo pendingRenewOrderInfo = null;

                try
                {
                    var daysFromExpireService = (DateTime.UtcNow.Date - fiberToRenew.ExpireDate.Date).Days;
                    detailResult = new ReadModel.SchedulerConnectivityAutoRenewAlertsAndActionsDetail() { ServiceId = fiberToRenew.ServiceId, ExpireDate = fiberToRenew.ExpireDate };

                    var configurationForNotification = Parameter.Details.FirstOrDefault(d => d.DaysFromExpire == daysFromExpireService);
                    if (configurationForNotification != null)
                    {
                        if (fiberToRenew.PendingRenewOrderId.HasValue)
                        {
                            pendingRenewOrderInfo = technoServReadModelInterface.GetFiberOrderInfo(fiberToRenew.PendingRenewOrderId.Value);
                        }

                        service = deliveryReadModelInterface.GetFiberService(fiberToRenew.ServiceId);

                        FiberRenewalNotification customerNotificationInfo = GetCustomerNotificationInfo(configurationForNotification.CustomerNotificationCode, service, fiberToRenew, pendingRenewOrderInfo);
                        bool isCustomerNotificationPending = customerNotificationInfo != null;

                        if (isCustomerNotificationPending)
                        {
                            var notification = new FiberCustomerNotification
                            {
                                Type = customerNotificationInfo.Type,
                                Parameters = customerNotificationInfo.Parameters,
                                Context = new FiberNotification.ContextData
                                {
                                    ServiceId = service.ServiceID // for compatibility reasons we match the "IsCustomerNotificationSent" check only on service ID and context code (rest of the context parameters will be added by the SendCustomerNotification method)
                                },
                                ContextCode = GetCustomerNotificationContextCode(configurationForNotification, fiberToRenew.ExpireDate),
                                SendEmailToCustomer = customerNotificationInfo.SendEmailToCustomer,
                                SendSmsToCustomer = customerNotificationInfo.SendSmsToCustomer,
                                SendOnce = false // explicit check is performed below
                            };

                            if (!notificationHelper.IsCustomerNotificationSent(notification))
                            {
                                int idOrdine = fiberToRenew.PendingRenewOrderId ?? 0; // for compatibility reasons (only for these notifications) it must be set to 0 if not present
                                notificationHelper.SendCustomerNotification(service, idOrdine, notification);

                                detailResult.NotificationCodeSent = customerNotificationInfo.Type.NotificationTypeCode;
                            }
                        }
                    }

                    //Make action
                    var actionConfiguration = Parameter.Details.Where(d => d.DaysFromExpire <= daysFromExpireService && !string.IsNullOrWhiteSpace(d.ActionCode)).OrderByDescending(d => d.DaysFromExpire).FirstOrDefault();

                    if (actionConfiguration != null && !string.IsNullOrWhiteSpace(actionConfiguration.ActionCode) && fiberToRenew.PendingRenewOrderId.HasValue)
                    {
                        if (pendingRenewOrderInfo == null)
                        {
                            pendingRenewOrderInfo = technoServReadModelInterface.GetFiberOrderInfo(fiberToRenew.PendingRenewOrderId.Value);
                        }

                        if (!pendingRenewOrderInfo.IsPaid && !pendingRenewOrderInfo.IsSddPaymentInProgress)
                        {
                            if (service == null)
                            {
                                service = deliveryReadModelInterface.GetFiberService(fiberToRenew.ServiceId);
                            }

                            if (actionConfiguration.ActionCode == ACTION_CODE_SUSPEND && service.IsAutoSuspensionEnabled)
                            {
                                if (service.ConnectivityStatus != ConnectivityServiceStatus.Suspended && service.ConnectivityStatus != ConnectivityServiceStatus.Deactivated)
                                {
                                    bool isSddSuspensionPerformed = false;

                                    List<ReadModel.FiberServiceRevertedSddToSuspend> revertedSddToProcess = revertedSddToSuspend.Where(revertedSdd => revertedSdd.ServiceId == fiberToRenew.ServiceId).ToList();
                                    foreach (ReadModel.FiberServiceRevertedSddToSuspend revertedSdd in revertedSddToProcess)
                                    {
                                        if (!isSddSuspensionPerformed)
                                        {
                                            isSddSuspensionPerformed = RequestRevertedSddSuspension(revertedSdd.ServiceId, revertedSdd.OrderId);
                                        }
                                        revertedSddToSuspend.Remove(revertedSdd);
                                    }

                                    if (isSddSuspensionPerformed)
                                    {
                                        detailResult.ActionExecuted = ACTION_CODE_SUSPEND_REVERSED_SDD;
                                    }
                                    else
                                    {
                                        deliveryModelInterface.SetFiberServiceAutoSuspensionRequest(fiberToRenew.ServiceId, isRequested: true, suspensionReason: DTO.Enums.FiberServiceSuspensionReason.Expiration);
                                        detailResult.ActionExecuted = actionConfiguration.ActionCode;
                                    }
                                }
                            }
                            else if (actionConfiguration.ActionCode == ACTION_CODE_DEACTIVATE && service.IsAutoDeactivationEnabled)
                            {
                                if (service.ConnectivityStatus != ConnectivityServiceStatus.Deactivated)
                                {
                                    //Deactivate Service
                                    deliveryModelInterface.SetFiberServiceAutoDeactivationRequest(fiberToRenew.ServiceId, true);
                                    detailResult.ActionExecuted = actionConfiguration.ActionCode;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    detailResult.Errors = ex.ToString();
                }
                finally
                {
                    if (detailResult != null && (!string.IsNullOrWhiteSpace(detailResult.ActionExecuted) || !string.IsNullOrWhiteSpace(detailResult.NotificationCodeSent) || !string.IsNullOrWhiteSpace(detailResult.Errors)))
                    {
                        Result.Details.Add(detailResult);
                    }
                }
            }

            foreach (ReadModel.FiberServiceRevertedSddToSuspend revertedSdd in revertedSddToSuspend)
            {
                var detailResult = new ReadModel.SchedulerConnectivityAutoRenewAlertsAndActionsDetail
                {
                    ServiceId = revertedSdd.ServiceId,
                    ExpireDate = revertedSdd.ExpirationDate
                };

                try
                {
                    if (revertedSdd.IsAutoSuspensionEnabled)
                    {
                        bool isSddSuspensionPerformed = RequestRevertedSddSuspension(revertedSdd.ServiceId, revertedSdd.OrderId);
                        if (isSddSuspensionPerformed)
                        {
                            detailResult.ActionExecuted = ACTION_CODE_SUSPEND_REVERSED_SDD;
                        }
                    }
                }
                catch (Exception ex)
                {
                    detailResult.Errors = ex.ToString();
                }

                if (!string.IsNullOrWhiteSpace(detailResult.ActionExecuted) || !string.IsNullOrWhiteSpace(detailResult.Errors))
                {
                    Result.Details.Add(detailResult);
                }
            }

            if (Result.NumErrors > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_EXPIRYPROCESSINGINCOMPLETE);
            }
        }

        private bool RequestRevertedSddSuspension(int serviceId, int orderId)
        {
            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(orderId);
            if (!orderInfo.IsPaid)
            {
                deliveryModelInterface.SetFiberServiceAutoSuspensionRequest(serviceId, isRequested: true, suspensionReason: DTO.Enums.FiberServiceSuspensionReason.RevertedSddPayment);
            }

            return !orderInfo.IsPaid;
        }

        private FiberRenewalNotification GetCustomerNotificationInfo(string code, ReadModel.FiberService service, ReadModel.FiberToAutoRenew fiberToRenew, ReadModel.FiberOrderInfo pendingRenewOrderInfo)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;

            bool isOrderPending = pendingRenewOrderInfo != null && !pendingRenewOrderInfo.IsPaid && !pendingRenewOrderInfo.IsSddPaymentInProgress;

            ReadModel.FiberAutoRenewInfo fiberAutorenewInfo;
            bool isSddAutoPaymentEnabled;

            switch (code)
            {
                case "Avviso_Pagamento_Automatico":
                    {
                        fiberAutorenewInfo = technoServReadModelInterface.GetFiberInfoAutoRenew(service.ServiceID);
                        isSddAutoPaymentEnabled = fiberAutorenewInfo != null && fiberAutorenewInfo.Enabled && fiberAutorenewInfo.DeviceType == DeviceType.Sdd;

                        if (!isSddAutoPaymentEnabled)
                        {
                            var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                            return new FiberRenewalNotification
                            {
                                Type = NTF.NotificationTypes.Avviso_Pagamento_Automatico,
                                Parameters = new List<NTF.Parameter>
                            {
                                new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                                new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                                new NTF.Parameter("COGNOME", customer.CognomeRs),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE", fiberToRenew.ExpireDate),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE41", fiberToRenew.ExpireDate.AddDays(daysFromExpirationSuspension).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE51", fiberToRenew.ExpireDate.AddDays(daysFromExpirationDeactivation).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("LOGIN", service.Login),
                                new NTF.Parameter("NOME", customer.Nome),
                                new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                            },
                                SendEmailToCustomer = true,
                                SendSmsToCustomer = true
                            };
                        }
                        else
                        {
                            return null;
                        }
                    }

                case "SDD_Avviso_Pagamento_Automatico":
                    fiberAutorenewInfo = technoServReadModelInterface.GetFiberInfoAutoRenew(service.ServiceID);
                    isSddAutoPaymentEnabled = fiberAutorenewInfo != null && fiberAutorenewInfo.Enabled && fiberAutorenewInfo.DeviceType == DeviceType.Sdd;

                    if (isSddAutoPaymentEnabled)
                    {
                        var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                        return new FiberRenewalNotification
                        {
                            Type = NTF.NotificationTypes.SDD_Avviso_Pagamento_Automatico,
                            Parameters = new List<NTF.Parameter>
                            {
                                new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                                new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                                new NTF.Parameter("COGNOME", customer.CognomeRs),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE", fiberToRenew.ExpireDate),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE41", fiberToRenew.ExpireDate.AddDays(daysFromExpirationSuspension).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE51", fiberToRenew.ExpireDate.AddDays(daysFromExpirationDeactivation).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("LOGIN", service.Login),
                                new NTF.Parameter("NOME", customer.Nome),
                                new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                            },
                            SendEmailToCustomer = true,
                            SendSmsToCustomer = true
                        };
                    }
                    else
                    {
                        return null;
                    }

                case "AutoPagKO_1":
                    {
                        if (isOrderPending)
                        {
                            var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);
                            int orderId = fiberToRenew.PendingRenewOrderId.Value;
                            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(orderId.ToString());

                            return new FiberRenewalNotification
                            {
                                Type = NTF.NotificationTypes.AutoPagKO_1,
                                Parameters = new List<NTF.Parameter>
                            {
                                new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                                new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                                new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                                new NTF.Parameter("COGNOME", customer.CognomeRs),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE", fiberToRenew.ExpireDate),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE41", fiberToRenew.ExpireDate.AddDays(daysFromExpirationSuspension).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE51", fiberToRenew.ExpireDate.AddDays(daysFromExpirationDeactivation).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("IDORDINE", orderId),
                                new NTF.Parameter("LOGIN", service.Login),
                                new NTF.Parameter("NOME", customer.Nome),
                                new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                            },
                                SendEmailToCustomer = true,
                                SendSmsToCustomer = true
                            };
                        }
                        else
                        {
                            return null;
                        }
                    }

                case "AutoPagKO_2":
                    if (isOrderPending)
                    {
                        var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);
                        int orderId = fiberToRenew.PendingRenewOrderId.Value;
                        ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(orderId.ToString());

                        return new FiberRenewalNotification
                        {
                            Type = NTF.NotificationTypes.AutoPagKO_2,
                            Parameters = new List<NTF.Parameter>
                            {
                                new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                                new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                                new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                                new NTF.Parameter("COGNOME", customer.CognomeRs),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE", fiberToRenew.ExpireDate),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE41", fiberToRenew.ExpireDate.AddDays(daysFromExpirationSuspension).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE51", fiberToRenew.ExpireDate.AddDays(daysFromExpirationDeactivation).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("IDORDINE", orderId),
                                new NTF.Parameter("LOGIN", service.Login),
                                new NTF.Parameter("NOME", customer.Nome),
                                new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                            },
                            SendEmailToCustomer = true,
                            SendSmsToCustomer = true
                        };
                    }
                    else
                    {
                        return null;
                    }

                case "AutoPagKO_3":
                    if (isOrderPending)
                    {
                        var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);
                        int orderId = fiberToRenew.PendingRenewOrderId.Value;
                        ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(orderId.ToString());

                        return new FiberRenewalNotification
                        {
                            Type = NTF.NotificationTypes.AutoPagKO_3,
                            Parameters = new List<NTF.Parameter>
                            {
                                new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                                new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                                new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                                new NTF.Parameter("COGNOME", customer.CognomeRs),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE", fiberToRenew.ExpireDate),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE41", fiberToRenew.ExpireDate.AddDays(daysFromExpirationSuspension).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE51", fiberToRenew.ExpireDate.AddDays(daysFromExpirationDeactivation).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                                new NTF.Parameter("DATA_SOSPENSIONE_LINEA", fiberToRenew.ExpireDate.AddDays(daysFromExpirationSuspension)),
                                new NTF.Parameter("IDORDINE", orderId),
                                new NTF.Parameter("LOGIN", service.Login),
                                new NTF.Parameter("NOME", customer.Nome),
                                new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                            },
                            SendEmailToCustomer = true,
                            SendSmsToCustomer = true
                        };
                    }
                    else
                    {
                        return null;
                    }

                case "SospensioneLinea_1":
                    if (isOrderPending && service.IsAutoSuspensionEnabled)
                    {
                        int orderId = fiberToRenew.PendingRenewOrderId.Value;
                        ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(orderId.ToString());
                        var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                        return new FiberRenewalNotification
                        {
                            Type = NTF.NotificationTypes.SospensioneLinea_1,
                            Parameters = new List<NTF.Parameter>
                            {
                                new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                                new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                                new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                                new NTF.Parameter("COGNOME", customer.CognomeRs),
                                new NTF.Parameter("DATA_DISMISSIONE_LINEA", fiberToRenew.ExpireDate.AddDays(daysFromExpirationDeactivation)),
                                new NTF.Parameter("DATA_SCADENZA_ORDINE", fiberToRenew.ExpireDate),
                                new NTF.Parameter("IDORDINE", orderId),
                                new NTF.Parameter("LOGIN", service.Login),
                                new NTF.Parameter("NOME", customer.Nome),
                                new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                            },
                            SendEmailToCustomer = true,
                            SendSmsToCustomer = true
                        };
                    }
                    else
                    {
                        return null;
                    }

                default:
                    throw new Exception(string.Format("NotificationType '{0}' not managed", code));
            }
        }

        private string GetCustomerNotificationContextCode(DTO.SchedulerConnectivityAutoRenewAlertsAndActionsDetail notificationConfiguration, DateTime serviceExpirationDate)
        {
            switch (notificationConfiguration.CustomerNotificationCode)
            {
                case "AutoPagKO_2":
                case "AutoPagKO_3":
                    return $"Exp{serviceExpirationDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}+{notificationConfiguration.DaysFromExpire}";

                default:
                    return $"ExpirationDate_{serviceExpirationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
            }
        }

        private List<ReadModel.FiberServiceRevertedSddToSuspend> GetRevertedSddToSuspend()
        {
            if (!IsRevertedSddAutomaticSuspensionEnabled) return new List<ReadModel.FiberServiceRevertedSddToSuspend>();

            return deliveryReadModelInterface.GetFiberServiceRevertedSddToSuspend(suspensionThresholdDate: DateTime.Today);
        }

        public override void Reverse()
        {

        }

        class FiberRenewalNotification
        {
            public NTF.NotificationTypes Type { get; set; }
            public List<NTF.Parameter> Parameters { get; set; }
            public bool SendEmailToCustomer { get; set; }
            public bool SendSmsToCustomer { get; set; }
        }
    }
}