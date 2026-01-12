using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Connectivity.Controllers.FiberYolo.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Configuration;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using Egon = Aruba.Interfaces.Connectivity.Egon;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberYolo
{
    public class FiberYoloController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberYoloNormalizedAddressResult> GetNormalizedAddress(string address)
        {
            var response = new ApiResponse<ReadModel.FiberYoloNormalizedAddressResult>();

            try
            {
                var egonClient = new Egon.ApiClient();

                Egon.ApiResult<Egon.NormalizedAddressResponse> normalizedAddressResult = egonClient.GetNormalizedAddress(new Egon.NormalizedAddressRequest
                {
                    CountryCode = "ITA",
                    AddressName = address
                });
                normalizedAddressResult.EnsureSuccess();

                var returnCodes = normalizedAddressResult.ResultData.Results[0].NormalizationResult.Result?.ReturnCodes;
                var normalizedAddress = normalizedAddressResult.ResultData.Results[0].NormalizedData;

                bool isValid = returnCodes?.Count > 0 && !returnCodes.Any(returnCode => returnCode.IsError)
                    && normalizedAddress.AddressNumber?.EgonAddressId?.Value > 0
                    && !string.IsNullOrWhiteSpace(normalizedAddress.City?.CityName)
                    && !string.IsNullOrWhiteSpace(normalizedAddress.Address?.AddressName?.CompleteName)
                    && normalizedAddress.AddressNumber?.Number?.Value > 0
                    && !string.IsNullOrWhiteSpace(normalizedAddress.ZipCode?.Replace("0", " ")) // EGON returns "00000" if no zip code present
                    && !string.IsNullOrWhiteSpace(normalizedAddress.City?.ProvinceCode);

                if (isValid)
                {
                    response.Body = new ReadModel.FiberYoloNormalizedAddressResult
                    {
                        EgonAddressId = normalizedAddress.AddressNumber.EgonAddressId.Value,
                        ProvinceCode = normalizedAddress.City.ProvinceCode,
                        ZipCode = normalizedAddress.ZipCode,
                        CityName = normalizedAddress.City.CityName,
                        AddressName = normalizedAddress.Address.AddressName.CompleteName,
                        AddressNumber = normalizedAddress.AddressNumber.Number.Value.ToString(),
                        AddressNumberExtension = normalizedAddress.AddressNumber.NumberExtension
                    };
                }

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLO_GETNORMALIZEDADDRESS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberYoloCurrentServicesResult> GetCurrentServices(int fiberServiceId)
        {
            var response = new ApiResponse<ReadModel.FiberYoloCurrentServicesResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                if (IsCustomer)
                {
                    ReadModel.FiberServiceOwnership serviceOwnership = deliveryReadModelInterface.GetFiberServiceOwnership(fiberServiceId);
                    if (serviceOwnership == null || UserContext.UserName != serviceOwnership.Login) return response;
                }

                int gracePeriodDays = ConfigurationManager.AppSettings["Fiber.Yolo.HomeAssistance.GracePeriodDays"].ToInt(30);

                ReadModel.FiberYoloCyberSecurityService cyberSecurityService = deliveryReadModelInterface.GetFiberYoloCyberSecurityService(fiberServiceId: fiberServiceId);
                ReadModel.FiberYoloHomeAssistanceService homeAssistanceService = deliveryReadModelInterface.GetFiberYoloHomeAssistanceService(fiberServiceId: fiberServiceId);

                response.Body = new ReadModel.FiberYoloCurrentServicesResult
                {
                    CyberSecurityStatus = cyberSecurityService?.ServiceStatus ?? ReadModel.Enums.ServiceStatuses.NotActive,
                    CyberSecurityDetails = cyberSecurityService,
                    HomeAssistanceStatus = homeAssistanceService?.ServiceStatus ?? ReadModel.Enums.ServiceStatuses.NotActive,
                    HomeAssistanceEffectiveDate = homeAssistanceService?.ActivationDate?.AddDays(gracePeriodDays),
                    HomeAssistanceDetails = homeAssistanceService
                };
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLO_GETCURRENTSERVICES_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberYoloServiceRequestResult> RequestCyberSecurityActivation([FromBody] DTO.FiberYoloCyberSecurityActivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberYoloCyberSecurityActivationRequest, ReadModel.FiberYoloServiceRequestResult>(request, new RequestCyberSecurityActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberYoloServiceRequestResult> RequestCyberSecurityDeactivation([FromBody] DTO.FiberYoloCyberSecurityDeactivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberYoloCyberSecurityDeactivationRequest, ReadModel.FiberYoloServiceRequestResult>(request, new RequestCyberSecurityDeactivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberYoloServiceRequestResult> RequestHomeAssistanceActivation([FromBody] DTO.FiberYoloHomeAssistanceActivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberYoloHomeAssistanceActivationRequest, ReadModel.FiberYoloServiceRequestResult>(request, new RequestHomeAssistanceActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberYoloServiceRequestResult> RequestHomeAssistanceDeactivation([FromBody] DTO.FiberYoloHomeAssistanceDeactivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberYoloHomeAssistanceDeactivationRequest, ReadModel.FiberYoloServiceRequestResult>(request, new RequestHomeAssistanceDeactivationValidator(this));
        }
    }
}