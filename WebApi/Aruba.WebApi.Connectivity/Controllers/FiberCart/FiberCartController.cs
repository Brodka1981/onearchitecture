using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberCart
{
    public class FiberCartController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberServicePurchaseContext> GetPurchaseContext([FromUri] DTO.FiberServicePurchaseContextRequest request)
        {
            var response = new ApiResponse<ReadModel.FiberServicePurchaseContext>();
            int customerId = UserContext.IDAnagraficaTechnorail.Value;

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var antiFraudValidator = new FiberNewPurchaseAntiFraudValidator(deliveryReadModelInterface, custReadModelInterface);

                List<ReadModel.Enums.FiberServiceCustomerFlag> customerFlags = deliveryReadModelInterface.GetFiberServiceCustomerFlags(customerId);
                FiberNewPurchaseAntiFraudValidator.ValidationResult antiFraudValidationResult = antiFraudValidator.Validate(new FiberNewPurchaseAntiFraudValidator.ValidationRequest
                {
                    CustomerId = customerId,
                    Provider = request.Provider,
                    ActivationBuildingId = request.ActivationBuildingId,
                    ActivationEgonAddressNumberId = request.ActivationEgonAddressNumberId
                });

                response.Body = new ReadModel.FiberServicePurchaseContext
                {
                    IsPianetaFibraAccount = customerFlags.Any(flag => flag == ReadModel.Enums.FiberServiceCustomerFlag.PianetaFibraPurchaseAccount),
                    IsSameAddressReactivationAttempt = antiFraudValidationResult == FiberNewPurchaseAntiFraudValidator.ValidationResult.SameAddressGracePeriodViolated
                };
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_CART_GETPURCHASECONTEXT_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberCartSavedOfferConfiguration> GetSavedOfferConfiguration(string configurationCode)
        {
            if (string.IsNullOrWhiteSpace(configurationCode)) return new ApiResponse<ReadModel.FiberCartSavedOfferConfiguration> { Body = null, Success = true };

            TimeSpan configurationValidityPeriod;
            if (!TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.SavedOfferConfiguration.ValidityPeriod"), CultureInfo.InvariantCulture, out configurationValidityPeriod))
            {
                configurationValidityPeriod = TimeSpan.Zero;
            }

            var response = new ApiResponse<ReadModel.FiberCartSavedOfferConfiguration>();
            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberCartSavedOfferConfiguration configuration = deliveryReadModelInterface.GetFiberCartSavedOfferConfiguration(configurationCode);
                if (configuration?.SavedOnUtc.Add(configurationValidityPeriod) < DateTime.UtcNow)
                {
                    configuration = null;
                }

                response.Body = configuration;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_CARTSAVEDOFFER_GETCONFIG_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberCartOfferConfigurationSaveResponse> SaveOfferConfiguration([FromBody] DTO.FiberCartOfferConfigurationSaveRequest request)
        {
            return ExecuteWorkflow<DTO.FiberCartOfferConfigurationSaveRequest, ReadModel.FiberCartOfferConfigurationSaveResponse>(request);
        }
    }
}
