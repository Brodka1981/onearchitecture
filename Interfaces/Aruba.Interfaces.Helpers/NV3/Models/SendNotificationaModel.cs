using Aruba.Business.DTO.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aruba.Interfaces.Helpers.NV3
{
    public class SendNotificationRequest
    {
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public string LanguageIsoCode { get; set; }
        public AdditionalInfo AdditionalInfo { get; set; }

        public List<Recipient> Recipients { get; set; }
            = new List<Recipient>();

        public List<Parameter> Parameters { get; set; }
            = new List<Parameter>();

        public object CustomInfo { get; set; }

        public SendNotificationRequest() { }

        public SendNotificationRequest(NV3ServiceType serviceType, NV3NotificationType notificationType, string languageIsoCode)
        {
            ServiceTypeCode = serviceType.ToName();
            NotificationTypeCode = notificationType.ToName();
            LanguageIsoCode = languageIsoCode;
        }

        public SendNotificationRequest(SendNotificationRequest sendNotificationRequest, bool isObfuscate)
        {
            ServiceTypeCode = sendNotificationRequest.ServiceTypeCode;
            NotificationTypeCode = sendNotificationRequest.NotificationTypeCode;
            LanguageIsoCode = sendNotificationRequest.LanguageIsoCode;
            Recipients = sendNotificationRequest.Recipients.Select(recipient => new Recipient(recipient)).ToList();
            Parameters = sendNotificationRequest.Parameters.Select(parameter => new Parameter(parameter, isObfuscate)).ToList();
            AdditionalInfo = sendNotificationRequest.AdditionalInfo != null ? new AdditionalInfo(sendNotificationRequest.AdditionalInfo) : null;
        }

        public void AddRecipent(string address, Recipient.AddressTypes addressType) => Recipients.Add(new Recipient(address, addressType));

        public void AddParameter(string parameterName, string parameterValue, bool hideForLogger = false) => Parameters.Add(new Parameter(parameterName, parameterValue, hideForLogger));

        public void AddAdditionalParams(int? customerId, int? companyId, string uniqueContextCode, object custominfo)
        {
            if (customerId != null || companyId != null || !string.IsNullOrEmpty(uniqueContextCode))
            {
                AdditionalInfo = new AdditionalInfo(customerId, companyId, uniqueContextCode);
            }
            CustomInfo = custominfo;
        }

        private string Serialize(bool hideValueForSerialization)
        {
            SendNotificationRequest snr = new SendNotificationRequest(this, hideValueForSerialization);
            return JsonConvert.SerializeObject(snr);
        }

        public string SerializeToRequest() => Serialize(false);

        public string SerializeToLog() => Serialize(true);
    }

    public class Recipient
    {
        public enum AddressTypes
        {
            Mail,
            Phone,
            PushTo_User
        }

        public string AddressType { get; private set; }
        public string Address { get; private set; }

        public Recipient(string address, AddressTypes addressType)
        {
            Address = address;

            switch (addressType)
            {
                case AddressTypes.Mail: AddressType = "Mail"; break;
                case AddressTypes.Phone: AddressType = "Phone"; break;
                case AddressTypes.PushTo_User: AddressType = "PushTo-User"; break;
                default: throw new NotSupportedException("Specified AddressType is not supported");
            }
        }

        public Recipient(Recipient recipient)
        {
            Address = recipient.Address;
            AddressType = recipient.AddressType;
        }
    }

    public class Parameter
    {
        public string ParameterName { get; private set; }
        public string ParameterValue { get; private set; }

        [JsonIgnore]
        public bool IsHiddenValueForSerialization { get; set; }

        public Parameter(string parameterName, string parameterValue, bool hideValueForSerialization = false)
        {
            ParameterName = parameterName;
            ParameterValue = parameterValue;
            IsHiddenValueForSerialization = hideValueForSerialization;
        }

        public Parameter(Parameter parameter, bool isObfuscate)
        {
            ParameterName = parameter.ParameterName;
            IsHiddenValueForSerialization = parameter.IsHiddenValueForSerialization;
            ParameterValue = isObfuscate && IsHiddenValueForSerialization ? "<hidden>" : parameter.ParameterValue;
        }
    }

    public class AdditionalInfo
    {
        public int? CompanyID { get; set; }
        public int? CustomerID { get; set; }
        public string UniqueContextCode { get; set; }
        public string OrderID { get; set; }
        public int? ServiceID { get; set; }

        public AdditionalInfo() { }

        public AdditionalInfo(int? customerId, int? companyId, string uniqueContextCode)
        {
            CustomerID = customerId;
            CompanyID = companyId;
            UniqueContextCode = uniqueContextCode;
        }

        public AdditionalInfo(AdditionalInfo additionalInfo)
        {
            CustomerID = additionalInfo.CustomerID;
            CompanyID = additionalInfo.CompanyID;
            UniqueContextCode = additionalInfo.UniqueContextCode;
            OrderID = additionalInfo.OrderID;
            ServiceID = additionalInfo.ServiceID;
        }
    }

    public class SendNotificationResponse
    {
    }

    public class IsNotificationSentRequest
    {
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public string OrderId { get; set; }
        public int? ServiceId { get; set; }
        public string ContractCode { get; set; }
        public string UniqueContextCode { get; set; }

        public string ToQueryString()
        {
            var parameters = new Dictionary<string, string>
            {
                { "serviceTypeCode", ServiceTypeCode },
                { "notificationTypeCode", NotificationTypeCode },
                { "orderId", OrderId },
                { "serviceId", ServiceId?.ToString() },
                { "contractCode", ContractCode },
                { "uniqueContextCode", UniqueContextCode }
            };

            return string.Join("&", parameters.Where(param => !string.IsNullOrWhiteSpace(param.Value)).Select(param => $"{param.Key}={HttpUtility.UrlEncode(param.Value)}"));
        }
    }
}