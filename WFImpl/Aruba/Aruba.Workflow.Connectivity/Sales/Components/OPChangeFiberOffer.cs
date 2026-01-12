using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Common.ServiceOrder;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPChangeFiberOffer : OperationBase<DTO.ChangeFiberOfferRequest, ReadModel.ChangeFiberOfferResult, NullWorkflowOperationValidator<DTO.ChangeFiberOfferRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPChangeFiberOffer(DTO.ChangeFiberOfferRequest parameter) : base(parameter) { }

        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("Fiber.Sales.ChangeOffer.NoteContent") ?? "WFChangeFiberOffer";

        private COMM_ReadModelInterface commReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private CatalogResolver catalogResolver;

        private int serviceId;
        private ReadModel.Catalog catalog;
        private ReadModel.FiberService service;
        private List<ReadModel.FiberServiceAdditionalService> additionalServices;
        private List<ReadModel.FiberServiceAppliedDiscount> currentPromoDiscounts;
        private ReadModel.FiberServiceBillingRate currentBillingRate;

        public override void Run()
        {
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            catalogResolver = new CatalogResolver(commReadModelInterface);

            serviceId = Parameter.ServiceId;

            try
            {
                catalog = catalogResolver.GetCatalog();
                service = deliveryReadModelInterface.GetFiberService(serviceId);
                additionalServices = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId);
                currentPromoDiscounts = deliveryReadModelInterface.GetFiberServiceAppliedDiscounts(serviceId).Where(discount => discount.IsPromo && discount.IsCurrent).ToList();
                currentBillingRate = deliveryReadModelInterface.GetFiberServiceBillingRates(serviceId).Single();

                NewOfferInfo newOfferInfo = GetNewOfferInfo();
                Result = newOfferInfo.ToResult(service, currentBillingRate);

                if (!Parameter.IsSimulated)
                {
                    EnsureOfferChangePossible(newOfferInfo);
                    ChangeOffer(newOfferInfo);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CHANGEOFFER_OPERATIONFAILURE, ex);
            }
        }

        private NewOfferInfo GetNewOfferInfo()
        {
            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active) return NewOfferInfo.NotAvailable;

            DateTime newOfferStartDate = service.GetNextRenewOrderBillingCycleDate();

            List<ReadModel.FiberServiceAppliedExtraCost> extraCosts = deliveryReadModelInterface.GetFiberServiceAppliedExtraCosts(serviceId).Where(extraCost => extraCost.IsCurrent).ToList();

            List<ReadModel.FiberServiceAdditionalService> billableAdditionalServices = FiberServiceBillingCycleUtility.GetLikelyBillableAdditionalServices(additionalServices, newOfferStartDate);
            List<ReadModel.FiberServiceAppliedExtraCost> billableExtraCosts = FiberServiceBillingCycleUtility.GetBillableExtraCosts(extraCosts);

            ServiceOrderContents serviceOrderContents = ServiceOrderContents.FromService(service, billableAdditionalServices, billableExtraCosts);
            serviceOrderContents.ChangePriceList(catalog.PriceList.PriceListCode); // evaluate service in the context of the new price list

            List<string> serviceProductCodes = serviceOrderContents.ToProductCodeList();
            List<string> fixedProductCodes = GetFixedProductCodes();

            bool isAvailable = serviceProductCodes.All(productCode => catalog.Products.Any(product => product.ProductCode == productCode
                && (fixedProductCodes.Contains(productCode) || product.ProductPricings.Any(pricing => pricing.PricingTypeID == (int)ReadModel.Enums.PricingType.FirstPurchase))
                && product.ProductPricings.Any(pricing => pricing.PricingTypeID == (int)ReadModel.Enums.PricingType.Renew)));

            List<ReadModel.FiberServiceApplicableDiscount> applicablePromoDiscounts = null;
            if (isAvailable)
            {
                List<string> legacyProductCodes = serviceProductCodes.Where(productCode => catalog.Products.Any(product => product.ProductCode == productCode
                    && !product.ProductPricings.Any(pricing => pricing.PricingTypeID == (int)ReadModel.Enums.PricingType.FirstPurchase))
                ).ToList();

                foreach (string productCode in legacyProductCodes)
                {
                    serviceOrderContents.Remove(productCode);
                }

                List<ServiceOrderItem> serviceOrderItems = serviceOrderContents.ToFirstPurchaseItems(catalogResolver.GetCatalog);

                List<string> applicableDiscountCodes = ServiceOrderDiscountMatchingContext.FromService(service, currentPromoDiscounts)
                    .GetMatcher(commReadModelInterface)
                    .GetFirstPurchaseDiscounts(serviceOrderItems)
                    .Select(discount => discount.DiscountCode)
                    .ToList();

                applicablePromoDiscounts = deliveryReadModelInterface.GetFiberServiceDiscountTypes()
                    .Where(discount => applicableDiscountCodes.Contains(discount.DiscountCode) && discount.IsPromo)
                    .Select(discount => new ReadModel.FiberServiceApplicableDiscount
                    {
                        DiscountCode = discount.DiscountCode,
                        IsPromo = true,
                        PromoName = discount.PromoName,
                        ApplyDuration = discount.ApplyDuration,
                        StartDate = newOfferStartDate,
                        EndDate = FiberServiceBillingCycleUtility.GetAppliedDiscountEndDate(newOfferStartDate, discount.ApplyDuration, service.Duration)
                    }).ToList();
            }

            return new NewOfferInfo
            {
                IsApplicable = isAvailable && (currentPromoDiscounts.Count != 0 || applicablePromoDiscounts.Count != 0 || service.PriceListCode != catalog.PriceList.PriceListCode) && currentBillingRate.IsStandard,
                IsDiscontinued = !isAvailable,
                PriceListCode = catalog.PriceList.PriceListCode,
                ApplicableDiscounts = applicablePromoDiscounts,
                StartDate = newOfferStartDate
            };
        }

        private List<string> GetFixedProductCodes()
        {
            // get products that cannot be added or removed after the initial fiber order is placed

            List<string> productCodes = additionalServices
                .Where(additionalService => additionalService.IsExtraBandwidth)
                .Select(additionalService => additionalService.ProductCode)
                .ToList();

            if (service.RouterTypeCode != null)
            {
                productCodes.Add(service.RouterTypeCode);
            }

            return productCodes;
        }

        private void ChangeOffer(NewOfferInfo newOfferInfo)
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServicePriceListCode(serviceId, newOfferInfo.PriceListCode);

                // disable current promo discounts
                foreach (ReadModel.FiberServiceAppliedDiscount appliedDiscount in currentPromoDiscounts)
                {
                    DateTime discountEndDate = appliedDiscount.EndDate.HasValue && appliedDiscount.EndDate.Value.Date < newOfferInfo.StartDate ? appliedDiscount.EndDate.Value : newOfferInfo.StartDate;
                    deliveryModelInterface.SetFiberServiceAppliedDiscount(serviceId, appliedDiscount.DiscountCode, appliedDiscount.AppliedDuration, false, appliedDiscount.StartDate, discountEndDate);
                }

                // enable new promo discounts
                foreach (ReadModel.FiberServiceApplicableDiscount applicableDiscount in newOfferInfo.ApplicableDiscounts)
                {
                    DateTime? discountEndDate = FiberServiceBillingCycleUtility.GetAppliedDiscountEndDate(newOfferInfo.StartDate, applicableDiscount.ApplyDuration, service.Duration);
                    deliveryModelInterface.AddFiberServiceAppliedDiscount(serviceId, applicableDiscount.DiscountCode, null, true, newOfferInfo.StartDate, discountEndDate);
                }

                List<ReadModel.FiberServiceAdditionalService> additionalServicesWithPriceListToReset = additionalServices.Where(additionalService => !string.IsNullOrWhiteSpace(additionalService.PriceListCode)).ToList();
                foreach (ReadModel.FiberServiceAdditionalService additionalService in additionalServicesWithPriceListToReset)
                {
                    deliveryModelInterface.SetFiberServiceAdditionalServicePriceListCode(additionalService.AdditionalServiceId, null);
                }

                AddOperationServiceNote();

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private void EnsureOfferChangePossible(NewOfferInfo newOfferInfo)
        {
            if (!newOfferInfo.IsApplicable)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGEOFFER_NOAPPLICABLEOFFER);
            }

            if (newOfferInfo.IsDiscontinued)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGEOFFER_PRODUCTNOTAVAILABLE);
            }

            if (newOfferInfo.PriceListCode != Parameter.PriceListCode)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGEOFFER_PRICELISTNOTVALID);
            }

            List<string> requestedDiscountCodes = Parameter.DiscountCodes ?? new List<string>();
            List<string> applicableDiscountCodes = newOfferInfo.ApplicableDiscounts.Select(discount => discount.DiscountCode).ToList();

            if (applicableDiscountCodes.Intersect(requestedDiscountCodes).Count() != applicableDiscountCodes.Count || requestedDiscountCodes.Intersect(applicableDiscountCodes).Count() != requestedDiscountCodes.Count)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGEOFFER_DISCOUNTSNOTVALID);
            }
        }

        private void AddOperationServiceNote()
        {
            string content = $"{OperationServiceNote}{(!string.IsNullOrWhiteSpace(Parameter.Note) ? "  " + Parameter.Note : string.Empty)}";

            deliveryModelInterface.InsertServiceNote(serviceId, content, Parameter.Operator);
        }

        public override void Reverse()
        {
        }

        class NewOfferInfo
        {
            public bool IsApplicable { get; set; }
            public bool IsDiscontinued { get; set; }
            public string PriceListCode { get; set; }
            public List<ReadModel.FiberServiceApplicableDiscount> ApplicableDiscounts { get;set; }
            public DateTime StartDate { get; set; }

            public ReadModel.ChangeFiberOfferResult ToResult(ReadModel.FiberService service, ReadModel.FiberServiceBillingRate currentBillingRate) => new ReadModel.ChangeFiberOfferResult
            {
                IsApplicable = IsApplicable,
                IsDiscontinued = IsDiscontinued,
                PriceListCode = PriceListCode,
                Discounts = ApplicableDiscounts,
                IsServiceActive = service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Active,
                IsStandardBillingRate = currentBillingRate.IsStandard
            };

            public static NewOfferInfo NotAvailable => new NewOfferInfo { IsApplicable = false };
        }
    }
}