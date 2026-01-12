using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Common.ServiceOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPChangeFiberBillingRate : OperationBase<DTO.ChangeFiberBillingRateRequest, ReadModel.ChangeFiberBillingRateResult, NullWorkflowOperationValidator<DTO.ChangeFiberBillingRateRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPChangeFiberBillingRate(DTO.ChangeFiberBillingRateRequest parameter) : base(parameter) { }

        private COMM_ReadModelInterface commReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private CatalogResolver catalogResolver;

        private int serviceId;
        private ReadModel.FiberService service;
        private ReadModel.FiberServiceBillingRate currentBillingRate;
        private List<ApplicableBillingRate> applicableBillingRates;

        public override void Run()
        {
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            catalogResolver = new CatalogResolver(commReadModelInterface);

            serviceId = Parameter.ServiceId;

            try
            {
                service = deliveryReadModelInterface.GetFiberService(serviceId);
                currentBillingRate = deliveryReadModelInterface.GetFiberServiceBillingRates(serviceId).Single();
                applicableBillingRates = GetApplicableBillingRates();

                if (!Parameter.IsSimulated)
                {
                    EnsureChangePossible();
                    ApplyNewRate();
                }

                Result = new ReadModel.ChangeFiberBillingRateResult
                {
                    IsChangeAllowed = applicableBillingRates != null,
                    CurrentBillingRate = currentBillingRate,
                    ApplicableBillingRates = applicableBillingRates != null
                        ? applicableBillingRates.Select(rate => rate.BillingRate).ToList()
                        : new List<ReadModel.FiberServiceBillingRate> { currentBillingRate }
                };
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CHANGEBILLINGRATE_OPERATIONFAILURE, ex);
            }
        }

        private List<ApplicableBillingRate> GetApplicableBillingRates()
        {
            if (service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Deactivated || service.IsMise || service.FiberServiceOrderCustomerTypeId != ReadModel.Enums.FiberServiceOrderCustomerType.Customer) return null;

            DateTime currentBillingDate = service.ActivatedOnUtc.HasValue
                ? service.GetNextRenewOrderBillingCycleDate()
                : service.CreatedOnUtc.Date;

            List<ReadModel.FiberServiceAdditionalService> additionalServices = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId);
            List<ReadModel.FiberServiceAppliedExtraCost> extraCosts = deliveryReadModelInterface.GetFiberServiceAppliedExtraCosts(serviceId).Where(extraCost => extraCost.IsCurrent).ToList();

            List<ReadModel.FiberServiceAdditionalService> billableAdditionalServices = FiberServiceBillingCycleUtility.GetLikelyBillableAdditionalServices(additionalServices, currentBillingDate);
            List<ReadModel.FiberServiceAppliedExtraCost> billableExtraCosts = FiberServiceBillingCycleUtility.GetBillableExtraCosts(extraCosts);

            ServiceOrderContents serviceOrderContents = ServiceOrderContents.FromService(service, billableAdditionalServices, billableExtraCosts);

            List<ReadModel.FiberServiceBillingRate> billingRates = deliveryReadModelInterface.GetFiberServiceBillingRates();
            List<ReadModel.Discount> billingRateDiscounts = GetBillingRateDiscounts(billingRates, serviceOrderContents);
            List<ReadModel.FiberServiceDiscountType> discountTypes = deliveryReadModelInterface.GetFiberServiceDiscountTypes();

            return billingRates
                .Select(rate => new ApplicableBillingRate
                {
                    BillingRate = rate,
                    RateDiscounts = discountTypes.Where(discountType => !string.IsNullOrWhiteSpace(rate.DiscountContext)
                        && billingRateDiscounts.Any(rateDiscount => rateDiscount.Context == rate.DiscountContext && rateDiscount.DiscountCode == discountType.DiscountCode)).ToList()
                })
                .Where(rate => rate.BillingRate.IsStandard || rate.BillingRate.RateId == currentBillingRate.RateId || string.IsNullOrWhiteSpace(rate.BillingRate.DiscountContext) || rate.RateDiscounts.Count > 0)
                .ToList();
        }

        private List<ReadModel.Discount> GetBillingRateDiscounts(List<ReadModel.FiberServiceBillingRate> billingRates, ServiceOrderContents serviceOrderContents)
        {
            if (billingRates.Count == 0) return new List<ReadModel.Discount>();

            List<string> discountContexts = billingRates
                .Where(rate => !string.IsNullOrWhiteSpace(rate.DiscountContext))
                .Select(rate => rate.DiscountContext)
                .Distinct()
                .ToList();

            var matchedDiscounts = new List<ReadModel.Discount>();
            foreach (ServiceOrderContents.ContentProduct product in serviceOrderContents.ToContainedProductList())
            {
                ReadModel.Catalog catalog = catalogResolver.GetCatalog(product.PriceListCode);

                List<string> matchedDiscountCodes = commReadModelInterface.GetItemsDiscountByContexts(
                    discounts: catalog.ActiveDiscounts,
                    contexts: discountContexts,
                    productCode: product.ProductCode,
                    productCategoryCode: null,
                    pricingTypeId: (int)ReadModel.Enums.PricingType.Renew,
                    duration: service.Duration,
                    quantity: 1,
                    unitPrice: 0,
                    provisioningParameters: null
                ).Select(discountItem => discountItem.AppliedDiscountCode).ToList();

                matchedDiscounts.AddRange(catalog.ActiveDiscounts.Where(discount => matchedDiscountCodes.Contains(discount.DiscountCode)));
            }

            return matchedDiscounts;
        }

        private void ApplyNewRate()
        {
            ApplicableBillingRate newRate = applicableBillingRates.Single(rate => rate.BillingRate.Code == Parameter.BillingRateCode);

            List<ReadModel.FiberServiceAppliedDiscount> currentPromoDiscounts = deliveryReadModelInterface.GetFiberServiceAppliedDiscounts(serviceId)
                .Where(discount => discount.IsPromo && discount.IsCurrent).ToList();

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceBillingRate(serviceId, newRate.BillingRate.RateId);

                // disable current promo discounts
                foreach (ReadModel.FiberServiceAppliedDiscount appliedDiscount in currentPromoDiscounts)
                {
                    DateTime? discountStartDate = null, discountEndDate = null;
                    if (service.ActivatedOnUtc.HasValue)
                    {
                        DateTime newRateStartDate = service.GetNextRenewOrderBillingCycleDate();
                        discountStartDate = appliedDiscount.StartDate;
                        discountEndDate = appliedDiscount.EndDate.HasValue && appliedDiscount.EndDate.Value.Date < newRateStartDate ? appliedDiscount.EndDate.Value : newRateStartDate;
                    }

                    deliveryModelInterface.SetFiberServiceAppliedDiscount(serviceId, appliedDiscount.DiscountCode, appliedDiscount.AppliedDuration, isCurrent: false, startDate: discountStartDate, endDate: discountEndDate);
                }

                // enable billing rate discounts
                foreach (ReadModel.FiberServiceDiscountType billingRateDiscount in newRate.RateDiscounts)
                {
                    DateTime? discountStartDate = null, discountEndDate = null;
                    if (service.ActivatedOnUtc.HasValue)
                    {
                        discountStartDate = service.GetNextRenewOrderBillingCycleDate();
                        discountEndDate = FiberServiceBillingCycleUtility.GetAppliedDiscountEndDate(discountStartDate.Value, billingRateDiscount.ApplyDuration, service.Duration);
                    }

                    deliveryModelInterface.AddFiberServiceAppliedDiscount(serviceId, billingRateDiscount.DiscountCode, appliedDuration: null, isCurrent: true, startDate: discountStartDate, endDate: discountEndDate);
                }

                if (!string.IsNullOrWhiteSpace(Parameter.Note))
                {
                    deliveryModelInterface.InsertServiceNote(serviceId, Parameter.Note, Parameter.Operator);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            currentBillingRate = newRate.BillingRate;
        }

        private void EnsureChangePossible()
        {
            if (applicableBillingRates == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGEBILLINGRATE_CHANGENOTALLOWED);
            }

            if (string.IsNullOrWhiteSpace(Parameter.BillingRateCode) || !applicableBillingRates.Any(rate => rate.BillingRate.Code == Parameter.BillingRateCode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGEBILLINGRATE_RATENOTVALID);
            }

            if (Parameter.BillingRateCode == currentBillingRate.Code)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGEBILLINGRATE_RATEALREADYSET);
            }
        }

        public override void Reverse()
        {
        }

        class ApplicableBillingRate
        {
            public ReadModel.FiberServiceBillingRate BillingRate { get; set; }
            public List<ReadModel.FiberServiceDiscountType> RateDiscounts { get; set; }
        }
    }
}
