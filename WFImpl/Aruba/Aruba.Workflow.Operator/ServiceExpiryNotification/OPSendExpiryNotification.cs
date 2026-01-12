using Aruba.Business.Infrastructure.Model.Enums;
using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client.Notifications;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using RM = Aruba.Business.ReadModel.DELIVERY.ServiceExpiryNotification;


namespace Aruba.Workflow.Operator
{
    public class OPSendExpiryNotification : OperationBase<DTO.SendExpiryServiceNotificationRequest, RM.SendExpiryServiceNotificationResult, NullWorkflowOperationValidator<DTO.SendExpiryServiceNotificationRequest>>
    {
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private readonly SERVICEEXPIRY_ReadModelInterface _serviceExpiryReadModelInterface;

        public OPSendExpiryNotification(DTO.SendExpiryServiceNotificationRequest parameter) : base(parameter)
        {
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            _serviceExpiryReadModelInterface = new SERVICEEXPIRY_ReadModelInterface(UserContext);
        }


        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Run()
        {
            bool isDebug = false;
            int maxNotificationToSend = 0;
            bool.TryParse(ConfigurationManager.AppSettings["ServiceExpiry_Debug"], out isDebug);
            if (isDebug)
            {
                int.TryParse(ConfigurationManager.AppSettings["ServiceExpiry_DebugMaxNotificationToSend"], out maxNotificationToSend);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(null);
            NTF.AddressTypes addressType = Parameter.ChannelType == "MAIL" ? NTF.AddressTypes.Mail : NTF.AddressTypes.Phone;

            RM.SendExpiryServiceNotificationResult result = new RM.SendExpiryServiceNotificationResult();

            try
            {
                NTF.NotificationsCaller.UserName = ConfigurationManager.AppSettings["Notifications.ServiceExpiry.UserName"];
                NTF.NotificationsCaller.Password = ConfigurationManager.AppSettings["Notifications.ServiceExpiry.Password"];
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_SENDNOTIFICATION_CREDENTIALS, e);
            }

            int? windowHistoryId = null;
            int? windowHistoryExecutionId = null;
            try
            {
                //it's time to set lastexecutiondate to today for this window
                windowHistoryId = deliveryReadModelInterface.UpdateServiceExpiryWindowExecutionDate(Parameter.ProductCode, Parameter.ChannelType, Parameter.WindowId);
                //Insert a record in ServiceExpiryNotificationHistoryExecutionDetail, with HasErrors set to false. 
                //I need to id for historydetail. I will update the historyexecution if errors appear.
                windowHistoryExecutionId = deliveryReadModelInterface.InsertServiceExpiryHistoryExecution(windowHistoryId.Value, false);
            }
            catch (Exception e)
            {
                result.HasErrors = true;
                result.ErrorMessage = MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_SENDNOTIFICATION_HISTORY.Message;
                throw new WorkflowOperationException(MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_SENDNOTIFICATION_HISTORY, e);
            }

            var channelDetail = _serviceExpiryReadModelInterface.GetChannelDetails(Parameter.ChannelType, Parameter.ProductCode);

            int notificationSended = 0;
            foreach (var notification in Parameter.NotificationsToSend)
            {
                if (isDebug && maxNotificationToSend > 0 && notificationSended >= maxNotificationToSend)
                {
                    continue;
                }

                //I insert another check in HistoryDetail to see if this notification has already been sent
                if (windowHistoryId.HasValue && windowHistoryId.Value != -1)
                {
                    // 2. Given the history Id, I can now query ServiceExpiryNotificationHistoryDetail and apply the filter
                    // If no notificationHistoryId is found (windows has never been executed), no filtering is done
                    try
                    {
                        notification.Services = _deliveryReadModelInterface.FilterAlreadySentNotifications(windowHistoryId.Value, notification.Services);
                    }
                    catch (Exception e)
                    {
                        throw new WorkflowOperationException(MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_GET_SERVICESHISTORY, e);
                    }

                    //If i already sent notifications for all the services, I can skip this
                    if (notification.Services.Count == 0)
                    {
                        continue;
                    }
                }

                List<NTF.Recipient> recipients = new List<NTF.Recipient>()
                    {
                        new NTF.Recipient(notification.Destination, addressType)
                    };

                var isSingleService = notification.Services.Count == 1;
                List<Parameter> parameters = SetNotificationParameters(notification, isSingleService);

                //I add all the triplets of Service Id - Window Id - Service Expire Date
                string triplets = string.Format("ExpiringServices;{0};", Parameter.ProductCode);
                foreach (var service in notification.Services)
                {
                    triplets += string.Format("{0}_{1}_{2}_{3};", service.ServiceID, service.ServiceName, Parameter.WindowId, service.ExpireDate);
                }

                string serviceIds = string.Join<int>(";", notification.Services.Select(x => x.ServiceID));

                try
                {
                    NTF.NotificationsCaller.SendNotification(
                        channelDetail.AN2ServiceType, //NTF.ServiceTypes.ExpiringServices,
                        isSingleService ? channelDetail.AN2NotificationTypeSingle : channelDetail.AN2NotificationTypeMultiple, //NTF.NotificationTypes.ExpiringServices + "_" + Parameter.ProductCode,
                        recipients,
                        parameters,
                        languageIsoCode: Parameter.LanguageCode,
                        additionalInfo: new NTF.AdditionalInfo
                        {
                            CompanyID = 1,
                            UniqueContextCode = triplets,
                            CustomerID = notification.IdAnagrafica
                        },
                        customInfo: new
                        {
                            Destination = notification.Destination,
                            ProductCode = Parameter.ProductCode,
                            ProductType = Parameter.ProductTypeTag
                        }
                    );

                    result.NotificationsSent.Add(new RM.NotificationSent
                    {
                        Address = notification.Destination,
                        ServicesIds = serviceIds,
                        Success = true
                    });

                    //Insert/Update log in HistoryDetail for every single service
                    if (windowHistoryId.HasValue)
                    {
                        notification.Services.ForEach((service) => {
                            deliveryReadModelInterface.UpdateServiceExpiryExecutionDate(windowHistoryId.Value, windowHistoryExecutionId.Value, service.ServiceID, service.ServiceType, service.ExpireDate, true, notification.Destination);
                        });
                    }

                    notificationSended++;
                }
                catch (Exception e)
                {
                    result.HasErrors = true;
                    string errorMessage = string.Concat(MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_SENDNOTIFICATION.Message, " | ", e.Message);

                    result.NotificationsSent.Add(new RM.NotificationSent
                    {
                        Address = notification.Destination,
                        Success = false,
                        ServicesIds = serviceIds,
                        ErrorMessage = errorMessage
                    });
                }
            }

            if (result.HasErrors)
            {
                try
                {
                    //I need to update the historyexecution record setting HasError to true
                    deliveryReadModelInterface.UpdateServiceExpiryHistoryExecution(windowHistoryExecutionId.Value, true);
                }
                catch (Exception e)
                {
                    result.ErrorMessage = string.Concat(result.ErrorMessage, " | ", MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_SENDNOTIFICATION_HISTORY.Message, " | ", e.Message);
                }
            }

            Result = result;
        }

        private List<Parameter> SetNotificationParameters(Business.ReadModel.ServiceExpiryNotificationItem notification, bool isSingleService)
        {
            var parameters = new List<NTF.Parameter>();
            parameters.Add(new NTF.Parameter("ISSINGLESERVICE", isSingleService ? 1 : 0));

            switch (Parameter.ProductCode)
            {
                case ProductCodeType.Hosting:
                    parameters.AddRange(getHostingParameters(notification, isSingleService));
                    break;
                case ProductCodeType.FirmaDigitale:
                    parameters.AddRange(getHostingParametersFirma(notification, isSingleService));
                    break;
                case ProductCodeType.FirmaRemota:
                    parameters.AddRange(getHostingParametersFirma(notification, isSingleService));
                    break;
                default:
                    break;
            }

            return parameters;
        }

        private List<NTF.Parameter> getHostingParameters(Business.ReadModel.ServiceExpiryNotificationItem notification, bool isSingleService)
        {
            var hostingParameters = new List<NTF.Parameter>();
            if (isSingleService)
            {
                hostingParameters.Add(new NTF.Parameter("NOMEDOMINIO", notification.Services.First().ServiceName));
            }

            return hostingParameters;
        }

        private List<NTF.Parameter> getHostingParametersFirma(Business.ReadModel.ServiceExpiryNotificationItem notification, bool isSingleService)
        {
            var hostingParameters = new List<NTF.Parameter>();
            if (isSingleService)
            {
                hostingParameters.Add(new NTF.Parameter("DATA_SCADENZA", notification.Services.First().ExpireDate));
            }

            return hostingParameters;
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
