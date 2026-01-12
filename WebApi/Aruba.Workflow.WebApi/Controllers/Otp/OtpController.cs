using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.PrivacyService;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Common.Controllers.Validators;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Helpers;
using Aruba.Interfaces.Helpers.KeyCloak;

namespace Aruba.Workflow.WebApi.Controllers.Contract
{
    public class OtpController : ApiControllerBase
    {
        public ApiResponse<ReadModel.SendOtpResponse> PostSendOtp([FromBody]DTO.SendOtpRequest value)
        {
            var response = new ApiResponse<ReadModel.SendOtpResponse>() { Success = false };            

            try
            {
                var otpInterface = GetOtpInterface();                
                response.Body = otpInterface.SendOtp(value);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.SendOtpResponse>(MessageCodesOtp.ERR_SEND_OTP_FAILED.AddPar(ex.Message))
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;            
        }

        public ApiResponse<ReadModel.CheckOtpResponse> PostCheckOtp([FromBody]DTO.CheckOtpRequest value)
        {
            var response = new ApiResponse<ReadModel.CheckOtpResponse>() { Success = false };
            try
            {
                var otpInterface = GetOtpInterface();                
                response.Body = otpInterface.CheckOtp(value);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.CheckOtpResponse>(MessageCodesOtp.ERR_CHECK_OTP_FAILED.AddPar(ex.Message))
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            
        }

        private OtpInterface GetOtpInterface()
        {
            string keyCloakApiUrlBase = ConfigurationManager.AppSettings.Get("OtpService.KeyCloak.ApiBaseUrl");
            string keyCloakClientId = ConfigurationManager.AppSettings.Get("OtpService.KeyCloak.ClientId");
            string keyCloakClientSecret = ConfigurationManager.AppSettings.Get("OtpService.KeyCloak.ClientSecret");
            string otpApiUrlBase = ConfigurationManager.AppSettings.Get("OtpService.ApiBaseUrl");
            string otpAppId = ConfigurationManager.AppSettings.Get("OtpService.AppId");
            string otpOperationType = ConfigurationManager.AppSettings.Get("OtpService.OperationType");

            var keyCloackInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);
            var accessToken = keyCloackInterface.GetAccessToken();
            var otpInterface = new OtpInterface(otpApiUrlBase, accessToken, otpAppId, otpOperationType);
            return otpInterface;
        }

    }
}