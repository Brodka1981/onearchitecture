using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Cloud.WFCloudPleskAutomation.PleskAPI
{
    sealed class PleskLicenseManager
    {
        WebApiCaller CommonApiCaller { get; } = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common);
        WebApiCaller PleskApiCaller { get; } = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices);

        string AppName { get; } = "PleskLicenseManager";
        string ClientIp { get; } = "127.0.0.1";
        string UserName { get; }
        string Password { get; }
        string CompanyCode { get; } = "ARUBA";
        string SsoToken { get; set; }

        public PleskLicenseManager(string userName, string password)
        {
            UserName = userName;
            Password = password;
        }

        void Auth()
        {
            var authRes = CommonApiCaller.Authenticate(new ApiRequest<Business.DTO.UserAuthData>
            {
                AppName = AppName,
                ClientIP = ClientIp,
                Body = new Business.DTO.UserAuthData
                {
                    Login = UserName,
                    Password = Password,
                    CompanyCode = CompanyCode
                }
            });

            if (authRes.Success)
            {
                SsoToken = authRes.Body.SsoToken;
            }
            else
            {
                throw new Exception($"PostAuthorize Failed: Code = {authRes.ResultCode} - Msg = {authRes.ResultMessage}");
            }
        }

        public ApiResponse<ResponseCreateKey> CreateKeyPlesk(RequestCreateKey request)
        {
            return Authenticated(() =>
            {
                var apiReq = CreateApiRequest(request);
                return PleskApiCaller.CallWebApiPost<RequestCreateKey, ResponseCreateKey>(apiReq, "LicensePlesk", "PostCreateLicensePlesk");
            });
        }

        public ApiResponse<ResponseTerminateKey> TerminateKeyPlesk(RequestTerminateKey request)
        {
            return Authenticated(() =>
            {
                var apiReq = CreateApiRequest(request);
                return PleskApiCaller.CallWebApiPost<RequestTerminateKey, ResponseTerminateKey>(apiReq, "LicensePlesk", "PostTerminateLicensePlesk");
            });
        }

        public ApiResponse<ResponseGetKeyPleskProcess> GetKeyPleskProcess(int idCreatePleskLicense)
        {
            return Authenticated(() =>
            {
                var apiReq = CreateApiRequest();
                return PleskApiCaller.CallWebApiGet<ResponseGetKeyPleskProcess>(apiReq, "LicensePlesk", "GetKeyPleskProcess", $"IdCreatePleskLicense={idCreatePleskLicense}");
            });
        }

        private ApiRequest CreateApiRequest()
        {
            return new ApiRequest
            {
                AppName = AppName,
                ClientIP = ClientIp,
                AuthToken = SsoToken
            };
        }

        private ApiRequest<T> CreateApiRequest<T>(T body)
        {
            return new ApiRequest<T>
            {
                AppName = AppName,
                ClientIP = ClientIp,
                AuthToken = SsoToken,
                Body = body
            };
        }

        private ApiResponse<T> Authenticated<T>(Func<ApiResponse<T>> func)
        {
            if (string.IsNullOrEmpty(SsoToken))
                Auth();

            var ret = func.Invoke();

            //Manage token expired
            if (!ret.Success && ret.ResultCode != null &&
                (
                ret.ResultCode.Equals(MessageCodeAuth.AUTH_TOKEN_KO.Code, StringComparison.InvariantCultureIgnoreCase) ||
                ret.ResultCode.Equals(MessageCodeAuth.AUTH_LOGIN_KO.Code, StringComparison.InvariantCultureIgnoreCase))
                )
            {
                //If expired generate another token and retry
                Auth();
                ret = func.Invoke();
            }

            return ret;
        }
    }
}
