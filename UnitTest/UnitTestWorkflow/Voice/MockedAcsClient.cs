using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using Aruba.Interfaces.Connectivity.Acs;
using System;

namespace UnitTestWorkflow.Voice
{
    internal class MockedAcsClient : IApiClient
    {
        public ApiResult AddToVoiceGroup(string deviceId)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult AddVoipConfiguration(string provisioningCode, string virtualNumber, string uri, string password)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult RemoveVoipConfiguration(string provisioningCode)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult<ServiceStatusResult> CheckServiceStatus(string provisioningCode)
        {

            var result = new ApiResult<ServiceStatusResult>
            {
                ResponseContent = "[\"boris\"]",
                IsSuccess = true,
            };

            return result;
        }

        public ApiResult CreateConfiguration(string provisioningCode, string profile, string pop, string kit, int svlan, int cvlan, bool isCpePresent, string tenant = null)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult DeleteConfiguration(string provisioningCode)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult DeviceReprovision(string deviceId)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult PatchConfiguration(string provisioningCode, string profile, string pop, string kit, int svlan, int cvlan)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult RemoveFromVoiceGroup(string deviceId)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult<DeviceInfoResult> GetDeviceInfo(string deviceId)
        {

            var result = new ApiResult<DeviceInfoResult>
            {
                IsSuccess = true,
            };

            return result;
        }

        public ApiResult ExecuteTemplate(string deviceId, string templateName, string taskName)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult Session(string deviceId)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult AddToVoiceGroup(string deviceId, string group)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult AddVoipConfiguration(string provisioningCode, string domain, string DN, string uri, string username, string password)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }

        public ApiResult SetArubaCpe(string provisioningCode, bool IsCpePresent)
        {
            return new ApiResult
            {
                IsSuccess = true
            };
        }
    }
}
