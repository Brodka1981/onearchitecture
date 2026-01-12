using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using System.Configuration;
using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.ServiceReferences.WsAdminService;
using RM = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Cloud
{
    public class InactiveUsersManager
    {
        #region Classi di supporto

        private class OperationResult
        {
            public bool Success { get; }
            public string ErrorMessage { get; }
            public OperationResult(bool success, string errorMessage = null)
            {
                Success = success;
                ErrorMessage = errorMessage;
            }
        }

        private class ErrorsInfo
        {
            public string NotificationError { get; set; }
            public string OperationError { get; set; }
        }

        private class EventConfigParameters
        {
            public class EventConditionData
            {
                public bool? RemainingExtraCredit { get; set; }
                public bool? NotSpentExtraCredit { get; set; }
            }
            public class NotificationData
            {
                public string ServiceTypeCode { get; set; }
                public string NotificationTypeCode { get; set; }
                public NotificationDataParameter[] Parameters { get; set; }
            }
            public class NotificationDataParameter
            {
                public string ParameterName { get; set; }
                public string ParameterValue { get; set; }
            }

            public EventConditionData EventCondition { get; set; }
            public NotificationData Notification { get; set; }
        }

        public class WsAdminCloudUser
        {
            public WsAdminCloudUser(UserActivityBase ua)
            {
                LastRechargeDate = ua.LastRechargeDate;
                LastDebitDate = ua.LastDebitTransactionDate;
                UserName = ua.Username;
                UserID = ua.UserID;
                AvailableBalance = ua.AvailableBalance;
                Email = ua.Email;
                CurrencyCode = ua.CurrencyCode;
            }

            public WsAdminCloudUser(UserUnresettedCredit u)
            {
                LastRechargeDate = u.LastRechargeDate;
                LastDebitDate = u.LastDebitTransactionDate;
                UserName = u.Username;
                UserID = u.UserID;
                AvailableBalance = u.AvailableBalance;
                Email = u.Email;
                CurrencyCode = u.CurrencyCode;
            }

            public WsAdminCloudUser(SuspendedUser su)
            {
                LastRechargeDate = su.LastRechargeDate;
                LastDebitDate = su.LastDebitTransactionDate;
                UserName = su.Username;
                UserID = su.UserID;
                AvailableBalance = su.AvailableBalance;
                Email = su.Email;
                CurrencyCode = su.CurrencyCode;
                IsAdminMaster = su.IsAdminMaster;
            }

            public WsAdminCloudUser(UserActivityBase ua, DateTime? lastEnabledOrDisabledDate)
            {
                LastRechargeDate = ua.LastRechargeDate;
                LastDebitDate = ua.LastDebitTransactionDate;
                UserName = ua.Username;
                UserID = ua.UserID;
                AvailableBalance = ua.AvailableBalance;
                Email = ua.Email;
                CurrencyCode = ua.CurrencyCode;
                LastEnabledOrDisabledDate = lastEnabledOrDisabledDate;
            }

            public DateTime? LastRechargeDate { get; }
            public DateTime? LastDebitDate { get; }
            public string UserName { get; }
            public int UserID { get; }
            public decimal AvailableBalance { get; private set; }
            public string Email { get; }
            public string CurrencyCode { get; }
            public bool? IsAdminMaster { get; }
            public DateTime? LastEnabledOrDisabledDate { get; }
            public DateTime? LastEventLogDate { get; set; }

            public void UpdateAvailableBalance(decimal newAvailableBalance)
            {
                AvailableBalance = newAvailableBalance;
            }
        }

        #endregion

        public delegate IReadOnlyCollection<WsAdminCloudUser> GetCloudUsersDelegate(CloudStateManager cloudStateManager, WsAdminClient wsAdminClient,
            string[] companies, RM.ConfigEvento[] eventsConfigs, int pageSize);

        public delegate DateTime CalcInactivityDaysDelegate(WsAdminCloudUser user);

        private string DeactivateCloudServiceNoteMessage => $"Utente cancellato da procedura automatica {_flowType}";

        private const string OperatorUserName = "Cloud Administrator";
        private const string EventKind_ResetExtraCredit = "ResetExtraCredit";
        private const string EventKind_SuspendUser = "SuspendUser";
        private const string EventKind_DeleteUser = "DeleteUser";
        private const string EventKind_Reminder = "Reminder";
        private const int ResetExtraCreditError_AvailableBalanceIsLessOrEqualCreditToPreserve = 138;
        
        private readonly UserContext _userContext;
        private readonly string _stateKey;
        private readonly string _flowType;
        private readonly int? _wfMessageId;
        private readonly GetCloudUsersDelegate _getCloudUsersDelegate;
        private readonly CalcInactivityDaysDelegate _calcInactivityDaysDelegate;
        private TECHNO_CLOUD_ReadModelInterface _technoCloudRMI;
        private TECHNO_CLOUD_ModelInterface _technoCloudMI;
        private TECHNO_CUST_ReadModelInterface _technoCustRMI;
        private CUST_ReadModelInterface _custRMI;
        private bool _allowInvertedOrderConfigLog;

        public InactiveUsersManager(UserContext userContext, string stateKey, string flowType, int? wfMessageId,
            GetCloudUsersDelegate getCloudUsersDelegate, CalcInactivityDaysDelegate calcInactivityDaysDelegate,
            bool allowInvertedOrderConfigLog = false)
        {
            _userContext = userContext;
            _stateKey = stateKey;
            _flowType = flowType;
            _wfMessageId = wfMessageId;
            _getCloudUsersDelegate = getCloudUsersDelegate;
            _calcInactivityDaysDelegate = calcInactivityDaysDelegate;
            _allowInvertedOrderConfigLog = allowInvertedOrderConfigLog;
        }

        public RM.InactiveUserManagementResult Run()
        {
            var result = new RM.InactiveUserManagementResult();

            _technoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(_userContext);
            _technoCloudMI = new TECHNO_CLOUD_ModelInterface(_userContext);
            _technoCustRMI = new TECHNO_CUST_ReadModelInterface(_userContext);
            _custRMI = new CUST_ReadModelInterface(_userContext);

            var csvCompanies = ConfigurationManager.AppSettings["InactiveUserManagement.Companies"];
            var companies = csvCompanies.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToArray();

            var pageSize = int.Parse(ConfigurationManager.AppSettings["InactiveUserManagement.PageSize"]);

            var serviceManager = new ServiceManager();

            using (var csm = CloudStateManager.BeginWork(_stateKey, _wfMessageId))
            using (var wsAdminClient = serviceManager.GetWsAdminService())
            {
                try
                {
                    var allEventsConfigs = GetAllEventsConfigurations();

                    var eventsConfigs = allEventsConfigs.Where(ec => ec.TipoFlusso == _flowType).ToArray();

                    var inactiveUsers = _getCloudUsersDelegate.Invoke(csm, wsAdminClient, companies, eventsConfigs, pageSize);

                    var batchSize = int.Parse(ConfigurationManager.AppSettings["InactiveUserManagement.ProcessBatchSize"]);

                    var progress = 0;
                    var totalUsersCount = inactiveUsers.Count;
                    foreach (var usersBatch in inactiveUsers.Batch(batchSize))
                    {
                        var batchUsersId = usersBatch.Select(u => u.UserID).ToArray();

                        int retryCounter = 0;
                        int retryNumber = string.IsNullOrEmpty(ConfigurationManager.AppSettings["InactiveUserManagement.GetLogEventiRetryNumber"]) ? 0 : 
                                int.Parse(ConfigurationManager.AppSettings["InactiveUserManagement.GetLogEventiRetryNumber"]);
                        IReadOnlyCollection<RM.LogEvento> eventsLog = null;
                        while (retryCounter <= retryNumber)
                        {
                            try
                            {
                                eventsLog = GetLogEventi(_flowType, batchUsersId);
                                break;
                            }
                            catch(Exception ex) 
                            {
                                retryCounter++;
                                if (retryCounter >= retryNumber)
                                    throw ex;
                            }
                        }


                        foreach (var user in usersBatch)
                        {
                            progress++;
                            csm.SetInfoMessage($"[{progress} / {totalUsersCount}] Processing User {user.UserName}");

                            //controlo i dati ottenuti dalla USP_Cloud_GetLogEventi
                            var eventLog = eventsLog.FirstOrDefault(l => l.UserID == user.UserID);

                            if (eventLog == null)
                            {
                                result.AddLog(user.UserID, "LogEvento non trovato");
                                continue;
                            }
                            else
                                user.LastEventLogDate = eventLog.DataEvento;

                            if (eventLog.DataEvasione == null)
                            {
                                result.AddLog(user.UserID, $"Ordine {eventLog.IDOrdine} non ancora evaso");
                                continue;
                            }

                            var latestDateToConsider = _calcInactivityDaysDelegate(user);
                            var inactivityDays = (DateTime.Today - latestDateToConsider.Date).TotalDays;

                            var tipoUtente = eventLog.TipoUtente;

                            //verifica qual'è l'ultimo Evento da considerare in base al numero di giorni di inattività calcolati ed il tipo utente
                            eventsConfigs = eventsConfigs.Where(e => e.TipoUtente == tipoUtente && e.GiorniScadenza < inactivityDays).ToArray();
                            //il seguente meccanismo (la condizione con _invertedOrderConfigLog....etc..) è pensato per mandare a posteriori
                            //(tipo se si introduce un nuovo reminder per situazioni già esistenti, come se fosse una bonifica)
                            var eventConfig = _allowInvertedOrderConfigLog && (eventLog.DataEvento == null || eventLog.DataEvento < latestDateToConsider) ?
                                eventsConfigs.OrderBy(e => e.GiorniScadenza).FirstOrDefault()
                                : eventsConfigs.OrderByDescending(e => e.GiorniScadenza).FirstOrDefault();

                            if (eventConfig == null)
                            {
                                result.AddLog(user.UserID, $"ConfigEvento non trovato: TipoUtente={tipoUtente}, GiorniInattività={inactivityDays}");
                                continue;
                            }

                            EventConfigParameters eventConfigParameters = null; 
                            if (!string.IsNullOrWhiteSpace(eventConfig.Parametri))
                            {
                                eventConfigParameters = JsonConvert.DeserializeObject<EventConfigParameters>(eventConfig.Parametri);
                            }
                            
                            if (!ShouldProceedToProcessEvent(eventConfigParameters?.EventCondition, user, eventLog))
                            {
                                result.AddLog(user.UserID, "EventConditions non soddisfatte");
                                continue;
                            }

                            var cc = _technoCloudRMI.GetCloudComputingByServiceID(eventLog.IDCloudComputing);

                            OperationResult sendNotificationResult = null;
                            OperationResult operationResult = null;
                            var shouldProcessEventLog = (eventLog.NomeEvento != eventConfig.NomeEvento) || (latestDateToConsider > eventLog.DataEvento);

                            if (shouldProcessEventLog || !eventLog.SuccessoOperazione.GetValueOrDefault())
                            {
                                switch (eventConfig.TipoEvento)
                                {
                                    case EventKind_ResetExtraCredit:
                                        operationResult = ResetUserExtraCredit(wsAdminClient, user, eventLog, OperatorUserName, result);
                                        break;

                                    case EventKind_SuspendUser:
                                        operationResult = SuspendUser(wsAdminClient, user.UserID, OperatorUserName);
                                        break;

                                    case EventKind_DeleteUser:
                                        operationResult = DeleteUser(wsAdminClient, user, cc);
                                        break;
                                }
                            }

                            if (eventConfigParameters?.Notification != null)
                            {
                                if ((shouldProcessEventLog || !eventLog.SuccessoNotifica.GetValueOrDefault()) &&
                                    (operationResult == null || operationResult.Success))
                                {
                                    var userKindEventsConfigs = allEventsConfigs.Where(ec => ec.TipoUtente == tipoUtente).ToArray();
                                    sendNotificationResult = SendNotification(userKindEventsConfigs, eventConfigParameters, eventLog,
                                        user, cc);

                                    if (eventConfig.TipoEvento == EventKind_Reminder)
                                    {
                                        operationResult = new OperationResult(sendNotificationResult.Success);
                                    }
                                }
                            }

                            if (operationResult != null || sendNotificationResult != null)
                            {
                                LogEvent(user.UserID, eventLog.IDCloudComputing, tipoUtente, eventConfig.TipoEvento, eventConfig.NomeEvento,
                                        operationResult, sendNotificationResult);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    csm.SetError(ex);
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_INACTIVE_USERS_GENERIC.AddPar(ex.Message), ex);
                }
            }

            return result;
        }

        private bool ShouldProceedToProcessEvent(EventConfigParameters.EventConditionData eventCondition, WsAdminCloudUser user, RM.LogEvento eventLog)
        {
            if (eventCondition == null)
                return true;

            if (eventCondition.NotSpentExtraCredit == null && eventCondition.RemainingExtraCredit == null)
                return true;

            bool? extraCreditRemaining = null, notSpentExtraCredit = null;
            if (eventCondition.RemainingExtraCredit != null)
            {
                var extraCredit = user.AvailableBalance - eventLog.CostoArticolo.GetValueOrDefault();
                extraCreditRemaining = extraCredit > 0;
            }
            if (eventCondition.NotSpentExtraCredit != null)
            {
                notSpentExtraCredit = user.AvailableBalance == (eventLog.CreditoExtra.GetValueOrDefault() + eventLog.CostoArticolo.GetValueOrDefault());
            }

            return (extraCreditRemaining == null || extraCreditRemaining == eventCondition.RemainingExtraCredit) &&
                    (notSpentExtraCredit == null || notSpentExtraCredit == eventCondition.NotSpentExtraCredit);
        }

        private RM.ConfigEvento[] GetAllEventsConfigurations()
        {
            return _technoCloudRMI.GetConfigEventi(tipoFlusso: null);
        }

        private IReadOnlyCollection<RM.LogEvento> GetLogEventi(string flowType, int[] usersIds)
        {

            return _technoCloudRMI.GetLogEventi(flowType, usersIds);
        }

        private OperationResult ResetUserExtraCredit(WsAdminClient wsAdminClient, WsAdminCloudUser user, RM.LogEvento eventLog, string operatorUserName, RM.InactiveUserManagementResult result)
        {
            var extraCredit = eventLog.CreditoExtra.GetValueOrDefault();
            var creditToPreserve = eventLog.CostoArticolo.GetValueOrDefault();
            var resetCreditResult = wsAdminClient.ResetExtraCredit(new ResetExtraCreditRequest
            {
                UserID = user.UserID,
                OperatorUserName = operatorUserName,
                ExtraCredit = extraCredit,
                CreditToPreserve = creditToPreserve
            });
            if (resetCreditResult.Success)
            {
                user.UpdateAvailableBalance(resetCreditResult.Value.AvailableBalance);
                result.AddLog(user.UserID, $"ResetExtraCredit: ExtraCredit = {extraCredit}, CreditToPreserve = {creditToPreserve}, BilledAmount = {resetCreditResult.Value.BilledAmount}");
                return new OperationResult(true);
            }
            else
            {
                if (resetCreditResult.ResultCode == ResetExtraCreditError_AvailableBalanceIsLessOrEqualCreditToPreserve)
                {
                    result.AddLog(user.UserID, "ResetExtraCredit: Available Balance Was <= Than CreditToPreserve");
                    return new OperationResult(true);
                }
                else
                {
                    return new OperationResult(resetCreditResult.Success, resetCreditResult.ResultMessage);
                }
            }
        }

        private OperationResult SuspendUser(WsAdminClient wsAdminClient, int userID, string operatorUserName)
        {
            var disableUserResult = wsAdminClient.DisableCloudUser(new DisableCloudUserRequest
            {
                UserId = userID,
                OperatorUserName = operatorUserName,
                NotifyUser = false
            });
            return new OperationResult(disableUserResult.Success, disableUserResult.ResultMessage);
        }

        private OperationResult DeleteUser(WsAdminClient wsAdminClient, WsAdminCloudUser user, RM.CloudComputing cc)
        {
            bool success;
            string msg;

            if (user.IsAdminMaster == true)
            {
                if (cc.CompanyID == null)
                    return new OperationResult(false, "CompanyID non valorizzata");

                var deleteCompanyResult = wsAdminClient.DeleteCompany(new[] { cc.CompanyID.Value });
                success = deleteCompanyResult.Success;
                msg = deleteCompanyResult.ResultMessage;
            }
            else
            {
                var deleteUserResult = wsAdminClient.DeleteUser(user.UserID);
                success = deleteUserResult.Success;
                msg = deleteUserResult.ResultMessage;
            }

            if (success)
            {
                _technoCloudMI.DeactivateCloudService(cc.IDCloudComputing, DeactivateCloudServiceNoteMessage, nameof(WFInactiveUserManagement));
            }
            return new OperationResult(success, msg);
        }

        private void LogEvent(int userID, int cloudComputingID, string tipoUtente, string tipoEvento, string nomeEvento,
            OperationResult operationResult, OperationResult sendNotificationResult)
        {
            ErrorsInfo errors = null;
            if (sendNotificationResult?.Success == false || operationResult?.Success == false)
            {
                errors = new ErrorsInfo { NotificationError = sendNotificationResult?.ErrorMessage, OperationError = operationResult?.ErrorMessage };
            }

            var errorsJson = errors == null ? null : JsonConvert.SerializeObject(errors);

            _technoCloudMI.InsertLogEventi(userID, cloudComputingID, tipoUtente, _flowType, tipoEvento, nomeEvento,
                operationResult?.Success == true, sendNotificationResult?.Success == true, errorsJson);
        }

        private OperationResult SendNotification(RM.ConfigEvento[] eventsConfigs, EventConfigParameters eventConfigParameters,
                                                    RM.LogEvento eventLog, WsAdminCloudUser user, RM.CloudComputing cc)
        {
            try
            {

                List<Parameter> parameters;

                parameters = new List<Parameter>();

                double? extraCreditExpiryDays = null, userSuspensionDays = null, userDeletionDays = null;
                DateTime? extraCreditExpiryDate = null, userSuspensionDate = null, userDeletionDate = null;

                var resetExtraCredit = eventsConfigs.FirstOrDefault(ec => ec.TipoEvento == EventKind_ResetExtraCredit);
                if (resetExtraCredit != null && user.LastRechargeDate != null) 
                {
                    extraCreditExpiryDate = user.LastRechargeDate.Value.AddDays(resetExtraCredit.GiorniScadenza);
                    extraCreditExpiryDays = Math.Max(0, (extraCreditExpiryDate.Value - DateTime.Now).TotalDays);
                }

                var latestUserDate = new[] { user.LastRechargeDate, user.LastDebitDate }.Max() ?? DateTime.MinValue;
                var suspendUser = eventsConfigs.FirstOrDefault(ec => ec.TipoEvento == EventKind_SuspendUser);
                if (suspendUser != null && user.LastRechargeDate != null)
                {
                    userSuspensionDate = latestUserDate.AddDays(suspendUser.GiorniScadenza);
                    userSuspensionDays = Math.Max(0, (userSuspensionDate.Value - DateTime.Now).TotalDays);
                }

                var deleteUser = eventsConfigs.FirstOrDefault(ec => ec.TipoEvento == EventKind_DeleteUser);
                if (deleteUser != null && user.LastRechargeDate != null)
                {
                    userDeletionDate = latestUserDate.AddDays(deleteUser.GiorniScadenza);
                    userDeletionDays = Math.Max(0, (userDeletionDate.Value - DateTime.Now).TotalDays);
                }

                decimal? remainingExtraCredit = null;
                if (eventLog.CreditoExtra != null && eventLog.CostoArticolo != null)
                {
                    remainingExtraCredit = 
                        eventLog.CreditoExtra.Value - (user.AvailableBalance - eventLog.CostoArticolo.Value);
                        
                }
                else if (eventLog.CostoArticolo != null)
                {
                    remainingExtraCredit = eventLog.CostoArticolo.Value - user.AvailableBalance;
                }

                
                RM.CloudCompanySettings cloudCompanySettings = null;
                var companyID = cc.ParentCompanyId ?? cc.CompanyID;
                if (companyID != null)
                {
                    cloudCompanySettings = _technoCloudRMI.GetCloudCompanySettings(companyID.Value);
                }

                var anagraficaLite = _technoCustRMI.GetAnagraficaByLoginId(cc.IDLogin);
                var anagraficaExtended = _custRMI.GetAnagraficaExtendedByIDAnagrafica(anagraficaLite.IDAnagrafica);

                foreach (var par in eventConfigParameters.Notification.Parameters)
                {
                    var parValue = par.ParameterValue;
                    parValue =
                        parValue.Replace("{UserID}", user.UserID.ToString())
                        .Replace("{ExtraCreditExpiryDays}", JsonConvert.SerializeObject(extraCreditExpiryDays))
                        .Replace("{Username}", user.UserName)
                        .Replace("{ExtraCredit}", JsonConvert.SerializeObject(eventLog.CreditoExtra))
                        .Replace("{RemainingExtraCredit}", JsonConvert.SerializeObject(remainingExtraCredit))
                        .Replace("{ExtraCreditExpiryDate}", JsonConvert.SerializeObject(extraCreditExpiryDate)?.Trim('"'))
                        .Replace("{UserSuspensionDate}", JsonConvert.SerializeObject(userSuspensionDate)?.Trim('"'))
                        .Replace("{UserSuspensionDays}", JsonConvert.SerializeObject(userSuspensionDays))
                        .Replace("{UserDeletionDate}", JsonConvert.SerializeObject(userDeletionDate)?.Trim('"'))
                        .Replace("{UserDeletionDays}", JsonConvert.SerializeObject(userDeletionDays))
                        .Replace("{UserAvailableBalance}", JsonConvert.SerializeObject(user.AvailableBalance))
                        .Replace("{Anagrafica.Nome}", anagraficaExtended?.Anagrafica?.Nome)
                        .Replace("{Anagrafica.CognomeRs}", anagraficaExtended?.Anagrafica?.CognomeRs)
                        //company settings
                        .Replace("{CompanyCartUrl}", cloudCompanySettings?.CompanyCartUrl)
                        .Replace("{CompanyCustomerAreaUrl}", cloudCompanySettings?.CompanyCustomerAreaUrl)
                        .Replace("{CompanyTechpanelUrl}", cloudCompanySettings?.CompanyTechpanelUrl)
                        .Replace("{CompanyEmailSignature}", cloudCompanySettings?.CompanyEmailSignature)
                        .Replace("{CompanyMainWebSite}", cloudCompanySettings?.CompanyMainWebSite);

                    parameters.Add(new Parameter(par.ParameterName, parValue));
                }
                
               
                var emailAddress = user.Email;
                if (string.IsNullOrWhiteSpace(emailAddress))
                {
                    emailAddress = anagraficaLite.Email;
                }

                string languageIsoCode = anagraficaExtended.DatiAggiuntivi != null ?
                    anagraficaExtended.DatiAggiuntivi.CommLanguage : string.Empty;

                var recipients = new List<Recipient>
                {
                    new Recipient(emailAddress, AddressTypes.Mail)
                };

                NotificationsCaller.SendNotification(
                    serviceType: eventConfigParameters.Notification.ServiceTypeCode,
                    notificationType: eventConfigParameters.Notification.NotificationTypeCode,
                    languageIsoCode: languageIsoCode,
                    recipients: recipients,
                    parameters: parameters
                );

                return new OperationResult(true);

            }
            catch (Exception ex)
            {
                return new OperationResult(false, ex.Message);
            }
        }
    }
}
