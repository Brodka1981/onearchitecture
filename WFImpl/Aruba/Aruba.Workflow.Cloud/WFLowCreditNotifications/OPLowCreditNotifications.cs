using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Aruba.WebApi.Client.Notifications;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPLowCreditNotifications :
        OperationBase<DTO.LowCreditNotificationsSettings, RM.LowCreditNotificationsResult, NullWorkflowOperationValidator<DTO.LowCreditNotificationsSettings>>
    {
        private const int Days_1 = 1;
        private const int Days_2 = -2;
        private const int Days_5 = -5;
        private const int MaxDaysBefore = -30;

        private TECHNO_CLOUD_ReadModelInterface _technoCloudRMI;
        private TECHNO_CLOUD_ModelInterface _technoCloudMI;
        private TECHNO_CUST_ReadModelInterface _technoCustRMI;

        public OPLowCreditNotifications(DTO.LowCreditNotificationsSettings parameter) : base(parameter)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override void Run()
        {
            var stateKey = $"LOWCREDITUSERSNOTIFICATIONS_{Math.Abs(Parameter.DaysNumber)}D";

            Result = new RM.LowCreditNotificationsResult();
            _technoCustRMI = new TECHNO_CUST_ReadModelInterface(UserContext);
            _technoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            _technoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext);

            using (var cloudState = CloudStateManager.BeginWork(stateKey, ParentWorkflow?.Message?.MessageId, forceRun: false))
            {
                try
                {
                    cloudState.SetInfoMessage("Getting templates from company settings..");

                    var templatesJson = _technoCloudRMI.GetCloudCompanySetting(0, Parameter.NewsTemplates, (int)DTO.Enums.CloudCompanySettingsStatus.Active);
                    var autorechargeNotEnabledTemplates = JsonSerializer.StringToObject<List<TemplateData>>(templatesJson);

                    templatesJson = _technoCloudRMI.GetCloudCompanySetting(0, Parameter.NewsTemplatesForAutorecharge, (int)DTO.Enums.CloudCompanySettingsStatus.Active);
                    var autorechargeEnabledTemplates = JsonSerializer.StringToObject<List<TemplateData>>(templatesJson);

                    cloudState.SetInfoMessage("Got templates..");

                    var serviceManager = new ServiceManager();

                    using (var wsAdminMasterClient = serviceManager.GetWsAdminMasterClient())
                    using (var wsAdminClient = serviceManager.GetWsAdminService())
                    {
                        var lowCreditUsers = LoadCreditExhaustionUsers(wsAdminClient, cloudState);
                        int currentUserNr = 0;
                        foreach (var lcu in lowCreditUsers)
                        {
                            try
                            {
                                currentUserNr++;

                                cloudState.SetInfoMessage($"Processing[{currentUserNr}/{lowCreditUsers.Count}] UserID {lcu.UserID}");

                                //recupera l'IDCloudComputing relativo all'utente e i dettagli del CloudComputing
                                var cloudComputingRecord = GetCloudComputingRecordByUserId(lcu.UserID);
                                if (cloudComputingRecord == null)
                                {
                                    Result.ProcessedUsers[lcu.UserID] = "Error GetCloudComputingRecordByUserId: not found";
                                    continue;
                                }

                                var anagraficaId = _technoCustRMI.GetAnagraficaIDByLoginId(cloudComputingRecord.IDLogin);
                                if (anagraficaId == null)
                                {
                                    Result.ProcessedUsers[lcu.UserID] = "Error GetAnagraficaIDByLoginId: not found";
                                    continue;
                                }

                                var anagraficaRecord = _technoCustRMI.GetAnagraficaDetails(anagraficaId.Value);
                                if (anagraficaRecord == null)
                                {
                                    Result.ProcessedUsers[lcu.UserID] = "Error GetAnagraficaDetails: not found";
                                    continue;
                                }

                                //recupera il record dalla tabella Technorail::CloudComputing_NotificheCredito filtrando per IDCloudComputing
                                var creditNotificationRecord = _technoCloudRMI.GetNotificheCreditoByIDCloudComputing(cloudComputingRecord.IDCloudComputing);
                                if (creditNotificationRecord != null && !CheckNotificheCreditoFlag(creditNotificationRecord, Parameter.DaysNumber))
                                {
                                    Result.ProcessedUsers[lcu.UserID] = "OK - Skipped";
                                    continue;
                                }


                                //recupera i dettagli dello User tramite i metodi del Cloud
                                var getUserByIdResult = wsAdminClient.GetUserById(lcu.UserID);
                                if (!getUserByIdResult.Success)
                                {
                                    Result.ProcessedUsers[lcu.UserID] = "Error GetUserById: " + getUserByIdResult.ResultMessage;
                                    continue;
                                }
                                var getUserContactsResult = wsAdminClient.GetUserContacts(lcu.UserID);
                                if (!getUserContactsResult.Success)
                                {
                                    Result.ProcessedUsers[lcu.UserID] = "Error GetUserContacts: " + getUserContactsResult.ResultMessage;
                                    continue;
                                }

                                var cloudUser = getUserByIdResult.Value;
                                var cloudUserContacts = getUserContactsResult.Value;
                                var autoRechargeEnabled = cloudComputingRecord.CreditToAutoRecharge != null;

                                cloudState.SetInfoMessage($"Processing[{currentUserNr}/{lowCreditUsers.Count}] UserID {lcu.UserID} - Sending Email Notifications");

                                CallSendNotification(cloudUser, cloudUserContacts, anagraficaRecord, autoRechargeEnabled, lcu);

                                cloudState.SetInfoMessage($"Processing[{currentUserNr}/{lowCreditUsers.Count}] UserID {lcu.UserID} - Sending Panel/App Notifications");

                                SendAppAndPanelNotification(wsAdminMasterClient, lcu.UserID, lcu, cloudUser, autoRechargeEnabled ? autorechargeEnabledTemplates : autorechargeNotEnabledTemplates);

                                UpsertCloudComputingNotificheCredito(cloudComputingRecord.IDCloudComputing, Parameter.DaysNumber);

                                Result.ProcessedUsers[lcu.UserID] = "OK";
                            }
                            catch (Exception ex)
                            {
                                Result.ProcessedUsers[lcu.UserID] = "Error: " + ex.Message;
                                continue;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    cloudState.SetError(ex);
                    throw;
                }
            }
        }

        private void UpsertCloudComputingNotificheCredito(int cloudComputingId, int daysNumber)
        {
            switch (daysNumber)
            {
                case Days_1:
                    _technoCloudMI.UpsertCloudComputingNotificheCredito(cloudComputingId, true, null, null);
                    break;

                case Days_2:
                    _technoCloudMI.UpsertCloudComputingNotificheCredito(cloudComputingId, null, true, null);
                    break;

                case Days_5:
                    _technoCloudMI.UpsertCloudComputingNotificheCredito(cloudComputingId, null, null, true);
                    break;

                default:
                    throw new Exception("Invalid DaysNumber");
            }
        }

        private static bool CheckNotificheCreditoFlag(Business.ReadModel.NotificheCredito creditNotificationRecord, int daysNumber)
        {
            switch (daysNumber)
            {
                case Days_1:
                    return !creditNotificationRecord.FlagNotificationOneDay;

                case Days_2:
                    return !creditNotificationRecord.FlagNotificationTwoDays;

                case Days_5:
                    return !creditNotificationRecord.FlagNotificationFiveDays;

                default:
                    throw new Exception("Invalid DaysNumber");
            }
        }

        private void CallSendNotification(Aruba.ServiceReferences.WsAdminService.User cloudUser,
            ServiceReferences.WsAdminService.UserContact[] cloudUserContacts,
            Business.ReadModel.CustomerInfoContactData anagrafica,
            bool autoRechargeEnabled,
            ServiceReferences.WsAdminService.CreditProjectionUser lcu)
        {
            var recipients = cloudUserContacts
                .Where(c => c.ContactType == ServiceReferences.WsAdminService.AdminContactType.Email)
                .Select(c => new Recipient(c.Value, AddressTypes.Mail))
                .ToList();

            if (!recipients.Any())
                return;

            string langIsoCode = "EN";
            if (cloudUser.Language != null)
            {
                switch (cloudUser.Language)
                {
                    case ServiceReferences.WsAdminService.Language.it:
                        langIsoCode = "IT";
                        break;

                    case ServiceReferences.WsAdminService.Language.es:
                        langIsoCode = "ES";
                        break;

                    case ServiceReferences.WsAdminService.Language.fr:
                        langIsoCode = "FR";
                        break;

                }
            }

            List<Parameter> parameters;

            if (Parameter.NotificationType == NotificationTypes.CreditExhaustion.NotificationTypeCode) //1Day
            {
                parameters = new List<Parameter>
                {
                    new Parameter("NOME", anagrafica.FirstName),
                    new Parameter("COGNOMEORAGIONESOCIALE", anagrafica.LastName),
                    new Parameter("USERNAME", cloudUser.Username),
                    new Parameter("AUTORECHARGE_ENABLED", autoRechargeEnabled.ToString().ToLowerInvariant())
                };
            }
            else if (Parameter.NotificationType == NotificationTypes.CreditRechargeReminder.NotificationTypeCode) //2Days 5Days
            {
                parameters = new List<Parameter>
                {
                    new Parameter("NOME", anagrafica.FirstName),
                    new Parameter("COGNOMEORAGIONESOCIALE", anagrafica.LastName),
                    new Parameter("USERNAME", cloudUser.Username),
                    new Parameter("AUTORECHARGE_ENABLED", autoRechargeEnabled.ToString().ToLowerInvariant()),
                    new Parameter("DATA", lcu.ExpirationDate)
                };
            }
            else
            {
                throw new NotImplementedException("tipo di notifica non ancora implementato");
            }


            NotificationsCaller.SendNotification(
                serviceType: ServiceTypes.CLOUD,
                notificationType: Parameter.NotificationType,
                languageIsoCode: langIsoCode,
                recipients: recipients,
                parameters: parameters
            );
        }

        private void SendAppAndPanelNotification(ServiceReferences.WsAdminMaster.WsAdminMasterClient wsAdminMasterClient, int userId, ServiceReferences.WsAdminService.CreditProjectionUser lcu,
            Aruba.ServiceReferences.WsAdminService.User cloudUser, List<TemplateData> templates)
        {
            var messages = templates.Select(t => new ServiceReferences.WsAdminMaster.AdminPlatformNewsMessage
            {
                Language = t.Language,
                Text = t.Template
                            .Replace("@USERNAME@", cloudUser.Username)
                            .Replace("@DATA@", lcu.ExpirationDate.ToString("d", new System.Globalization.CultureInfo(t.Language)))
            }).ToArray();

            wsAdminMasterClient.InsertPlatformNewsAndPush(endDate: null,
                                      priority: ServiceReferences.WsAdminMaster.AdminPlatformNewsPriority.Medium,
                                      category: ServiceReferences.WsAdminMaster.AdminPlatformNewsCategory.Alert,
                                      messages: messages,
                                      datacenterID: null,
                                      recipientUserID: userId,
                                      recipientCompanyID: null);
        }

        private IReadOnlyCollection<ServiceReferences.WsAdminService.CreditProjectionUser> LoadCreditExhaustionUsers(ServiceReferences.WsAdminService.WsAdminClient wsAdminClient, CloudStateManager cloudState)
        {
            var creditExhaustionUsers = new List<ServiceReferences.WsAdminService.CreditProjectionUser>();

            var now = DateTime.Now;
            var startDate = Parameter.DaysNumber > 0 ? now : now.AddDays(MaxDaysBefore); //al massimo vado indietro di 30 gg
            var endDate = now.AddDays(Parameter.DaysNumber);

            for (int pageNumber = 0; ; pageNumber++)
            {
                var getCreditExhaustionUsersResponse = wsAdminClient.GetCreditExhaustionUsers(new ServiceReferences.WsAdminService.GetCreditExhaustionUsersRequest
                {
                    Pagination = new ServiceReferences.WsAdminService.Pagination
                    {
                        Skip = pageNumber * Parameter.PageSize,
                        Take = Parameter.PageSize
                    },
                    StartDate = startDate,
                    EndDate = endDate
                });
                if (!getCreditExhaustionUsersResponse.Success)
                {
                    throw new Exception("GetCreditExhaustionUsers Error: " + getCreditExhaustionUsersResponse.ResultMessage);
                }

                var items = getCreditExhaustionUsersResponse.Value.Items;
                if (!items.Any())
                    break;

                creditExhaustionUsers.AddRange(items);
                cloudState.SetInfoMessage($"GetCreditExhaustionUsers[S={startDate};E={endDate}] => {creditExhaustionUsers.Count} / {getCreditExhaustionUsersResponse.Value.Total}");
            }

            return creditExhaustionUsers.Distinct(CreditProjectionUserComparer.Instance).ToList();
        }

        private Business.ReadModel.CloudComputing GetCloudComputingRecordByUserId(int userId)
        {
            var records = _technoCloudRMI.GetAllCloudComputingByUserID(userId);
            return records.SingleOrDefault(r => r.ServiceState == Business.ReadModel.Enums.CloudServiceState.Active);
        }

        public override void Reverse()
        {
        }

        private sealed class CreditProjectionUserComparer : IEqualityComparer<ServiceReferences.WsAdminService.CreditProjectionUser>
        {
            public static readonly CreditProjectionUserComparer Instance = new CreditProjectionUserComparer();


            private CreditProjectionUserComparer()
            {

            }

            public bool Equals(ServiceReferences.WsAdminService.CreditProjectionUser x, ServiceReferences.WsAdminService.CreditProjectionUser y)
            {
                return x.UserID == y.UserID;
            }

            public int GetHashCode(ServiceReferences.WsAdminService.CreditProjectionUser obj)
            {
                return obj.UserID.GetHashCode();
            }
        }

        class TemplateData
        {
            public string Language { get; set; }
            public string Template { get; set; }
        }
    }
}
