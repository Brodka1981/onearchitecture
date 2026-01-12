using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Net;

namespace Aruba.Interfaces.Connectivity.Acs
{
    public class ApiResult
    {
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }
        public bool? IsValidDataResult { get; set; }

        public bool IsSuccess { get; set; }
        public string FaultMessage { get; set; }

        public void EnsureSuccess()
        {
            if (IsValidDataResult == false)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_ACSRESPONSENOTVALID.AddPar((int)ResponseStatus, ResponseContent ?? "null"));
            }

            if (!IsSuccess)
            {
                string errorDetails = string.IsNullOrWhiteSpace(FaultMessage) ? $"{ResponseStatus} ({(int)ResponseStatus})" : FaultMessage;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_ACSREQUESTREJECTED.AddPar(errorDetails));
            }
        }
    }

    public class ApiResult<TData> : ApiResult
    {
        public TData ResultData { get; set; }
    }

    public class ConfigurationResult
    {
        [JsonProperty(Required = Required.AllowNull, NullValueHandling = NullValueHandling.Ignore)]
        public ConfigurationProperties Properties { get; set; } = new ConfigurationProperties();

        [JsonProperty(Required = Required.AllowNull)]
        public string MatchedDeviceId { get; set; }

        public class ConfigurationProperties
        {
            [JsonProperty("customerInfo_voipURI")]
            public string VoipUri { get; set; }
            
            [JsonProperty("customerInfo_voipRegistrar")]
            public string VoipRegistrar { get; set; }

            [JsonProperty("customerInfo_voipDN")]
            public string VoipDN { get; set; }

            [JsonProperty("customerInfo_voipUsername")]
            public string VoipUsername { get; set; }

            [JsonProperty("customerInfo_ArubaCPE")]
            public string ArubaCpe { get; set; }
        }
    }

    public class DeviceInfoResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DeviceProperties Properties { get; set; } = new DeviceProperties();

        public DateTime? LastSessionTime { get; set; }

        public DateTime? LastRebootTime { get; set; }

        public DateTime? CreationTime { get; set; }

        public string IpAddress { get; set; }

        public string SerialNumber { get; set; }

        public string ModelName { get; set; }

        public string SoftwareVersion { get; set; }

        public string Manufacturer { get; set; }

        public class DeviceProperties
        {
            public string Mac { get; set; }
        }
    }

    public class ServiceStatusResult
    {
        public bool IsDevicePresent { get; set; }
        public string DeviceId { get; set; }
    }
}
