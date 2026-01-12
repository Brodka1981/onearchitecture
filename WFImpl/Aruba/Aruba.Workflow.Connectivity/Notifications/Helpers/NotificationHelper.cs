using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using NV2 = Aruba.WebApi.Client.Notifications;
using NV3 = Aruba.Interfaces.Helpers.NV3;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Notifications.Helpers
{
    class NotificationHelper
    {
        private readonly CUST_ReadModelInterface custReadModelInterface;
        private readonly NV3.NotificationApiClient nv3Client = CreateNv3Client();

        public NotificationHelper(CUST_ReadModelInterface custReadModelInterface)
        {
            this.custReadModelInterface = custReadModelInterface;
        }

        [Obsolete("Use SendNotification method instead")]
        public static void SendCustomerNotification(FiberCustomerNotification notification, List<NV2.Recipient> recipients, int? serviceId, int? orderId, int? customerId)
        {
            notification.Recipients = recipients;
            notification.Context = new FiberNotification.ContextData
            {
                CustomerId = customerId,
                OrderId = orderId,
                ServiceId = serviceId
            };

            SendNotification(notification);
        }

        public static void SendNotification(FiberNotification notification)
        {
            if (notification.Recipients == null || notification.Recipients.Count == 0) return;

            NV3.NotificationApiClient nv3Client = CreateNv3Client();

            if (notification.SendOnce && IsNotificationSent(notification, nv3Client)) return;

            SendNotification(notification, nv3Client);
        }

        public void SendCustomerNotification(ReadModel.FiberService service, int? orderId, FiberCustomerNotification notification)
        {
            if (service.FiberServiceOrderCustomerTypeId == ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra || service.ConnectionType == ReadModel.Enums.FiberServiceConnectionType.OpenFiberPacPal)
            {
                // in this case customer is pianeta fibra, so we don't want to send any emails and SMS to them as they won't read them anyway
                notification.SendEmailToCustomer = false;
                notification.SendSmsToCustomer = false;

                if (service.ConnectionType == ReadModel.Enums.FiberServiceConnectionType.OpenFiberPacPal)
                {
                    notification.SendSmsToContactPerson = false;
                }
            }

            if (!notification.SendEmailToCustomer && !notification.SendSmsToCustomer && !notification.SendSmsToContactPerson) return;

            notification.ServiceType = service.FiberServiceOrderCustomerTypeId.GetNotificationServiceType();
            notification.Recipients = new List<NV2.Recipient>();
            notification.Context = new FiberNotification.ContextData
            {
                CustomerId = service.CustomerID,
                OrderId = orderId,
                ServiceId = service.ServiceID
            };

            if (notification.SendOnce && IsCustomerNotificationSent(notification)) return;

            ReadModel.Anagrafica customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

            if (notification.SendEmailToCustomer && !string.IsNullOrWhiteSpace(customer?.Email))
            {
                notification.Recipients.Add(new NV2.Recipient(customer.Email, NV2.AddressTypes.Mail));
            }

            if (notification.SendSmsToCustomer && !string.IsNullOrWhiteSpace(customer?.Cell))
            {
                notification.Recipients.Add(new NV2.Recipient(customer.Cell, NV2.AddressTypes.Phone));
            }

            if (notification.SendSmsToContactPerson)
            {
                string phoneNumber = service.ContactPhoneNumber.ToString();

                notification.Recipients.Add(new NV2.Recipient(phoneNumber, NV2.AddressTypes.Phone));
            }

            if (notification.Recipients.Count == 0) return;

            SendNotification(notification, nv3Client);
        }

        public bool IsCustomerNotificationSent(FiberCustomerNotification notification) => IsNotificationSent(notification, nv3Client);

        public static bool IsNotificationSent(FiberNotification notification) => IsNotificationSent(notification, nv3Client: CreateNv3Client());

        private static bool IsNotificationSent(FiberNotification notification, NV3.NotificationApiClient nv3Client)
        {
            try
            {
                NV3.ApiResult<bool> response = nv3Client.IsNotificationSent(new NV3.IsNotificationSentRequest
                {
                    ServiceTypeCode = notification.ServiceType?.ServiceTypeCode ?? NV2.ServiceTypes.Fibra.ServiceTypeCode,
                    NotificationTypeCode = notification.Type?.NotificationTypeCode,
                    ServiceId = notification.Context?.ServiceId,
                    OrderId = notification.Context?.OrderId?.ToString(),
                    UniqueContextCode = notification.ContextCode
                });

                response.EnsureSuccess();

                return response.ResultData;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_APIFAILURE.AddPar("IsNotificationSent"), ex);
            }
        }

        private static void SendNotification(FiberNotification notification, NV3.NotificationApiClient nv3Client)
        {
            List<NV3.Recipient> emailRecipients = notification.Recipients
                .Where(recipient => recipient.AddressType == nameof(NV2.AddressTypes.Mail))
                .Select(recipient => new NV3.Recipient(recipient.Address, NV3.Recipient.AddressTypes.Mail))
                .ToList();

            List<NV3.Recipient> smsRecipients = notification.Recipients
                .Where(recipient => recipient.AddressType == nameof(NV2.AddressTypes.Phone))
                .Select(recipient => new NV3.Recipient(recipient.Address, NV3.Recipient.AddressTypes.Phone))
                .ToList();

            List<NV3.Parameter> parameters = notification.Parameters?
                .Select(parameter => new NV3.Parameter(parameter.ParameterName, parameter.ParameterValue))
                .ToList();

            var genericRequest = new NV3.SendNotificationRequest
            {
                ServiceTypeCode = notification.ServiceType?.ServiceTypeCode ?? NV2.ServiceTypes.Fibra.ServiceTypeCode,
                NotificationTypeCode = notification.Type?.NotificationTypeCode,
                Recipients = new List<NV3.Recipient>(),
                Parameters = parameters ?? new List<NV3.Parameter>(),
                LanguageIsoCode = "it",
                AdditionalInfo = new NV3.AdditionalInfo
                {
                    CompanyID = 1,
                    CustomerID = notification.Context?.CustomerId,
                    OrderID = notification.Context?.OrderId?.ToString(),
                    ServiceID = notification.Context?.ServiceId,
                    UniqueContextCode = notification.ContextCode
                }
            };

            if (emailRecipients.Count > 0)
            {
                try
                {
                    NV3.ApiResult<NV3.SendNotificationResponse> response = nv3Client.SendNotification(new NV3.SendNotificationRequest(genericRequest, isObfuscate: false)
                    {
                        Recipients = emailRecipients
                    });

                    response.EnsureSuccess();
                }
                catch (WorkflowOperationException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_APIFAILURE.AddPar("SendNotificationLite [EMAIL channel]"), ex);
                }
            }

            if (smsRecipients.Count > 0)
            {
                try
                {
                    NV3.ApiResult<NV3.SendNotificationResponse> response = nv3Client.SendNotification(new NV3.SendNotificationRequest(genericRequest, isObfuscate: false)
                    {
                        Recipients = smsRecipients
                    });

                    response.EnsureSuccess();
                }
                catch (WorkflowOperationException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_APIFAILURE.AddPar("SendNotificationLite [SMS channel]"), ex);
                }
            }
        }

        private static NV3.NotificationApiClient CreateNv3Client()
        {
            // we will pass OneArch server IP as a client IP
            // it's done this way in the NV2 client, so for NV3 it should also be ok, especially since most of the notifications are sent by automatic processes, so there's no point in passing the end customer's IP
            // additionally, it seems that NV3 requires client IP only for requesting access token (since it's required by Cerbero), all the other requests don't need it

            string clientIp = null;
            try
            {
                System.Net.IPAddress serverIpAddress = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName())
                    .AddressList.FirstOrDefault(address => address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);

                clientIp = serverIpAddress?.ToString();
            }
            catch
            {
                // we will use a dummy IP in this case (see below)
            }

            if (string.IsNullOrWhiteSpace(clientIp))
            {
                clientIp = "127.0.0.1"; // Cerbero requires the passed IP address to be valid, so let's pass this instead of an empty string in case of any problems
            }

            return new NV3.NotificationApiClient(clientIp);
        }
    }

    class FiberNotification
    {
        public NV2.NotificationTypes Type { get; set; }
        public NV2.ServiceTypes ServiceType { get; set; }
        public List<NV2.Recipient> Recipients { get; set; }
        public List<NV2.Parameter> Parameters { get; set; }
        public ContextData Context { get; set; }
        public string ContextCode { get; set; }
        public bool SendOnce { get; set; }

        public class ContextData
        {
            public int? CustomerId { get; set; }
            public int? OrderId { get; set; }
            public int? ServiceId { get; set; }
        }
    }

    class FiberCustomerNotification : FiberNotification
    {
        public bool SendEmailToCustomer { get; set; }
        public bool SendSmsToCustomer { get; set; }
        public bool SendSmsToContactPerson { get; set; }
    }

    public static class NotificationServiceTypesProvider
    {
        public static NV2.ServiceTypes GetNotificationServiceType(this ReadModel.Enums.FiberServiceOrderCustomerType orderCustomerType)
        {
            switch (orderCustomerType)
            {
                case ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra:
                    return NV2.ServiceTypes.PianetaFibra;

                default:
                    return NV2.ServiceTypes.Fibra;
            }
        }
    }
}