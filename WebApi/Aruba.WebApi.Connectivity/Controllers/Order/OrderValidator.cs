using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers
{
    public class InitialOrderValidator : Workflow.WebApi.Common.Validators.PostOrderValidator
    {
        private readonly OrderHelper orderHelper;

        public InitialOrderValidator(ApiControllerBase controller, OrderHelper orderHelper) : base(controller)
        {
            this.orderHelper = orderHelper;
        }

        public override void Validate(DTO.OrderInternal order)
        {
            if (order == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_BODY_NULL);
            }

            base.Validate(order); // validate catalog rules for fiber

            List<DTO.OrderElementInternal> rootElements = order.OrderElements.Where(element => element.ParentElementNumber == null).ToList();
            if (rootElements.Count != 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_ROOTPRODUCTREQUIRED);
            }

            ReadModel.BaseCatalogProduct rootProduct = orderHelper.GetCatalogProduct(rootElements.Single().ProductCode);
            if (rootProduct == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_ROOTPRODUCTREQUIRED);
            }

            var orderItems = order.OrderElements
                .Where(orderElement => orderElement.ParentElementNumber != null)
                .Select(orderElement => new
                {
                    OrderElement = orderElement,
                    CatalogProduct = orderHelper.GetCatalogProduct(orderElement.ProductCode)
                })
                .Where(orderProduct => orderProduct.CatalogProduct != null)
                .ToList();

            foreach (ReadModel.CatalogRuleInfo rule in orderHelper.GetRequiredAddonRules(rootProduct))
            {
                if (!orderItems.Any(element => (element.CatalogProduct.ProductCode == rule.ProductACode || string.IsNullOrWhiteSpace(rule.ProductACode) && element.CatalogProduct.CategoryCode == rule.CategoryACode) && element.OrderElement.Quantity > 0))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PRODUCTMISSING.AddPar(rule.ProductACode ?? rule.CategoryACode));
                }
            }
        }
    }

    public class OrderValidator : ApiControllerValidatorBase<DTO.ConnectivityOrder>
    {
        private readonly OrderHelper orderHelper;

        public OrderValidator(ApiControllerBase controller, OrderHelper orderHelper) : base(controller)
        {
            this.orderHelper = orderHelper;
        }

        public override void Validate(DTO.ConnectivityOrder body)
        {
            if (body.ServiceId.HasValue) return; // this should not happen as there is no way to renew manually from cart, but let's leave it for legacy reasons...

            var custReadModelInterface = new CUST_ReadModelInterface(Controller.UserContext);
            var connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(Controller.UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            DTO.ConnectivityContactData contactData = body.ContactData;
            DTO.ConnectivityActivationInfo activationInfo = body.ActivationInfo;

            if (string.IsNullOrWhiteSpace(body.PurchaseSessionId) || body.PurchaseSessionId.Length > 50)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PURCHASESESSIONNOTVALID);
            }

            if (body.IdentityDocumentSelfVerificationId?.Length > 255)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_IDENTITY_DOCUMENTNOTVERIFIED);
            }

            if (body.Technology == DTO.Enums.FiberServiceTechnology.Unknown)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_TECHNOLOGYUNKNOWN);
            }

            if (body.Provider == DTO.Enums.FiberServiceProvider.Unknown)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PROVIDERUNKNOWN);
            }

            if (body.ConnectionType == DTO.Enums.FiberServiceConnectionType.Unknown)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_CONNECTIONTYPEUNKNOWN);
            }

            if (body.Provider == DTO.Enums.FiberServiceProvider.Fastweb && !activationInfo.ActivationEgonAddressNumberId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_EGONADDRESSNUMBERREQUIRED);
            }

            if (string.IsNullOrWhiteSpace(contactData.FirstName) || string.IsNullOrWhiteSpace(contactData.LastName)
                || string.IsNullOrWhiteSpace(contactData.PhoneNumber) || string.IsNullOrWhiteSpace(contactData.PhoneCountryCode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_CONTACTDATA_CONTACT_NULL);
            }

            if (custReadModelInterface.GetCountries(contactData.PhoneCountryCode, false).Count == 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_CONTACTDATA_CONTACT_NULL);
            }

            if (!string.IsNullOrWhiteSpace(contactData.PhoneNumber) && !PhoneNumberHelper.IsValid(contactData.PhoneNumber))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PHONENUMBERNOTVALID);
            }

            if (activationInfo.VoiceActivationType == DTO.Enums.FiberServiceVoiceActivationType.Migration
                && (string.IsNullOrWhiteSpace(activationInfo.VoiceMigrationPhoneNumber) || string.IsNullOrWhiteSpace(activationInfo.VoiceMigrationCode)))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_VOICEPHONENUMBERREQUIRED);
            }

            if (string.IsNullOrWhiteSpace(activationInfo.ActivationBuildingId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_BUILDINGID_NOTPROVIDED);
            }

            ReadModel.ConnectivityAddressCoverageData installationAddressData = connectivityReadModelInterface.GetAddressCoverageData((ReadModel.Enums.FiberServiceConnectionType)body.ConnectionType, activationInfo.ActivationEgonAddressNumberId, activationInfo.ActivationBuildingId);
            if (installationAddressData == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_BUILDINGID_NOTEXISTS.AddPar(activationInfo.ActivationBuildingId, body.ConnectionType));
            }

            if (!installationAddressData.NumDaysSla.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_BUILDINGID_UNAVAILABLE.AddPar(activationInfo.ActivationBuildingId, body.ConnectionType));
            }

            if (body.ActivationMainProductCode != null)
            {
                // if given fiber requires separate activation product then this is enforced by catalog rules that are validated earlier
                // if activation product is present (required) then we have to validate if extra (CD area) validation product is needed:

                if (activationInfo.ActivationType != DTO.Enums.FiberServiceActivationType.Migration && installationAddressData.IsWhiteArea && body.ActivationExtraProductCode == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PRODUCTMISSING.AddPar("extra activation"));
                }

                ReadModel.FiberServiceActivationBillingType activationBillingType = deliveryReadModelInterface.GetFiberServiceActivationBillingType(body.ActivationMainProductCode, body.ActivationExtraProductCode);
                if (activationBillingType == null || !installationAddressData.IsWhiteArea && activationBillingType.ExtraProductCode != null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_ACTIVATIONBILLINGINVALID);
                }
            }

            List<string> productCodesInOrder = (new[] { body.ProductCode, body.ActivationMainProductCode, body.ActivationExtraProductCode, body.SupportProductCode, body.RouterProductCode })
                .Concat(body.AdditionalServiceProductCodes)
                .Concat(body.OneTimeExtraCostProductCodes)
                .Concat(body.RecurringExtraCostProductCodes)
                .Where(productCode => !string.IsNullOrWhiteSpace(productCode)).ToList();

            foreach (string productCode in productCodesInOrder)
            {
                ReadModel.BaseCatalogProduct catalogProduct = orderHelper.GetCatalogProduct(productCode);

                if (catalogProduct == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PRODUCTINVALID.AddPar(productCode));
                }

                if (OrderHelper.IsProductCharacteristicPresent(catalogProduct, "INTERNAL_PRODUCT") && !body.IsInternal)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PRODUCTINVALID.AddPar(catalogProduct.ProductCode));
                }

                if (!OrderHelper.IsProductAvailableForTechnology(catalogProduct, body.Technology))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PRODUCTTECHNOLOGYUNAVAILABLE.AddPar(catalogProduct.ProductCode, body.Technology));
                }

                if (!OrderHelper.IsProductAvailableForProvider(catalogProduct, body.Provider))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PRODUCTPROVIDERUNAVAILABLE.AddPar(catalogProduct.ProductCode, body.Provider));
                }

                if (!OrderHelper.IsProductAvailableForCoverage(catalogProduct, installationAddressData))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PRODUCTCOVERAGEUNAVAILABLE.AddPar(catalogProduct.ProductCode));
                }
            }

            if (body.RouterProductCode != null)
            {
                ReadModel.BaseCatalogProduct routerProduct = orderHelper.GetCatalogProduct(body.RouterProductCode);
                List<ReadModel.FiberServiceAdditionalServiceTypeInfo> additionalServiceTypes = deliveryReadModelInterface.GetFiberServiceAdditionalServiceTypes();

                bool isExtraBandwidthOrdered = additionalServiceTypes.Any(type => type.IsExtraBandwidth && body.AdditionalServiceProductCodes.Contains(type.ProductCode));

                if (!isExtraBandwidthOrdered && OrderHelper.IsProductCharacteristicPresent(routerProduct, "BASE_BANDWIDTH_INCOMPATIBLE"))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PRODUCTNOTCOMPATIBLE.AddPar(routerProduct.ProductCode));
                }
            }

            if (body.YoloHomeAssistance != null)
            {
                if (body.YoloHomeAssistance.EgonAddressId <= 0 || string.IsNullOrWhiteSpace(body.YoloHomeAssistance.AddressName) || string.IsNullOrWhiteSpace(body.YoloHomeAssistance.AddressNumber) || string.IsNullOrWhiteSpace(body.YoloHomeAssistance.CityName) || string.IsNullOrWhiteSpace(body.YoloHomeAssistance.ProvinceCode) || string.IsNullOrWhiteSpace(body.YoloHomeAssistance.ZipCode))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_YOLO_HOMEASSISTANCE_ADDRESSINCOMPLETE);
                }

                ReadModel.CustomerInfo customerInfo = custReadModelInterface.GetCustomer(customerCode: body.CustomerId.ToString(), login: null);
                bool isBusinessCustomer = customerInfo.ContactData != null && customerInfo.ContactData.SubjectLegalTypeID != (int)ReadModel.Enums.SubjectLegalType.Individual;

                if (isBusinessCustomer)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_YOLO_HOMEASSISTANCE_BUSINESSNOTALLOWED);
                }
            }

            if (body.YoloCyberSecurity != null && string.IsNullOrWhiteSpace(body.YoloCyberSecurity.SerialNumber1))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_YOLO_CYBERSECURITY_SERIALNUMBERREQIURED);
            }

            var antiFraudValidationResult = FiberNewPurchaseAntiFraudValidator.ValidationResult.Ok;
            if (body.OrderSource == DTO.Enums.FiberServiceOrderSource.ArubaCart)
            {
                var antiFraudValidator = new FiberNewPurchaseAntiFraudValidator(deliveryReadModelInterface, custReadModelInterface);
                antiFraudValidationResult = antiFraudValidator.Validate(new FiberNewPurchaseAntiFraudValidator.ValidationRequest
                {
                    CustomerId = body.CustomerId,
                    Provider = body.Provider,
                    ActivationBuildingId = activationInfo.ActivationBuildingId,
                    ActivationEgonAddressNumberId = activationInfo.ActivationEgonAddressNumberId
                });
            }

            if (antiFraudValidationResult == FiberNewPurchaseAntiFraudValidator.ValidationResult.SameAddressGracePeriodViolated && !body.IsServiceReactivationAttempt)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_REACTIVATIONDETECTED);
            }

            if (antiFraudValidationResult == FiberNewPurchaseAntiFraudValidator.ValidationResult.Ok && body.IsServiceReactivationAttempt)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_REACTIVATIONOUTDATED);
            }

            if (antiFraudValidationResult != FiberNewPurchaseAntiFraudValidator.ValidationResult.SameAddressGracePeriodViolated && antiFraudValidationResult != FiberNewPurchaseAntiFraudValidator.ValidationResult.Ok)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_FRAUDDETECTED.AddPar(antiFraudValidationResult.ToString()));
            }
        }
    }
}