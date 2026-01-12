using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Connectivity.Common
{
    public static class FiberServiceBillingCycleUtility
    {
        public static DateTime GetNextBillingCycleDate(this FiberService service, int additionalCyclesToInclude = 0)
        {
            DateTime nextBillingCycleDate = service.ExpiresOnUtc.Value.Date;
            int cyclesFound = 0;

            // if service is expired (or renew is already generated but waiting for payment/processing) or we need to include more billing cycles in the result
            while (nextBillingCycleDate <= DateTime.Today || cyclesFound < additionalCyclesToInclude)
            {
                if (nextBillingCycleDate > DateTime.Today)
                {
                    cyclesFound++;
                }

                // then we look for the next billing cycle
                nextBillingCycleDate = nextBillingCycleDate.AddMonths(service.Duration);
            }

            return nextBillingCycleDate;
        }

        public static int GetFullBillingMonths(DateTime checkedDate, DateTime expirationDate)
        {
            int months = 0;
            DateTime billingMonthThreshold = expirationDate.Date.AddMonths(-1);

            while (billingMonthThreshold >= checkedDate.Date)
            {
                months++;
                billingMonthThreshold = expirationDate.Date.AddMonths(-months - 1);
            }

            return months;
        }

        public static DateTime GetCurrentlyBilledCycleStartDate(this FiberService service) => service.ExpiresOnUtc.Value.ToLocalTime().Date;

        public static DateTime GetNextRenewOrderBillingCycleDate(this FiberService service)
        {
            DateTime nextBillingCycleDate = service.ExpiresOnUtc.Value.ToLocalTime().Date;

            if (service.PendingRenewOrderId.HasValue)
            {
                nextBillingCycleDate = nextBillingCycleDate.AddMonths(service.Duration);
            }

            return nextBillingCycleDate;
        }

        public static List<FiberServiceAppliedExtraCost> GetBillableExtraCosts(List<FiberServiceAppliedExtraCost> extraCosts) => extraCosts.Where(extraCost => !extraCost.ApplyDuration.HasValue || (extraCost.AppliedDuration ?? 0) < extraCost.ApplyDuration.Value).ToList();

        public static List<FiberServiceAdditionalService> GetBillableAdditionalServices(List<FiberServiceAdditionalService> additionalServices, DateTime currentlyBilledCycleStartDate)
        {
            var billableServices = new List<FiberServiceAdditionalService>();

            List<FiberServiceAdditionalService> activeBillableServices = additionalServices.Where(srv => srv.ProductCode != null && !srv.AlwaysBillFromDate.HasValue
                && srv.ActivatedOnUtc.HasValue && srv.ActivatedOnUtc.Value.ToLocalTime().Date < currentlyBilledCycleStartDate // was activated before the currently billed cycle
                && srv.FirstBilledOnUtc.HasValue && srv.FirstBilledOnUtc.Value.ToLocalTime().Date <= currentlyBilledCycleStartDate // can be billed in the current cycle
                && (!srv.DeactivatedOnUtc.HasValue && !srv.DeactivationScheduledOnUtc.HasValue || (srv.DeactivationScheduledOnUtc ?? srv.DeactivatedOnUtc).Value.ToLocalTime().Date > currentlyBilledCycleStartDate) // is still active OR is scheduled for deactivation (at the end of the currently billed cycle) OR was deactivated in the currently billed cycle (can happen when the renew order was not generated in time)
            ).ToList();

            List<FiberServiceAdditionalService> alwaysBillableServices = additionalServices.Where(srv => srv.ProductCode != null
                && srv.AlwaysBillFromDate.HasValue && srv.AlwaysBillFromDate.Value.Date <= currentlyBilledCycleStartDate.Date
                && (!srv.AlwaysBillToDate.HasValue || srv.AlwaysBillToDate.Value.Date > currentlyBilledCycleStartDate.Date)
            ).ToList();

            billableServices.AddRange(activeBillableServices);
            billableServices.AddRange(alwaysBillableServices);

            return billableServices
                .Where(srv => !srv.LinkedAdditionalServiceId.HasValue || billableServices.Any(linkedService => linkedService.AdditionalServiceId == srv.LinkedAdditionalServiceId))
                .ToList();
        }

        public static List<FiberServiceAdditionalService> GetLikelyBillableAdditionalServices(List<FiberServiceAdditionalService> additionalServices, DateTime billedCycleStartDate)
        {
            // returns additional services that for sure will be or it's possible that will be (because are not yet active) billed in the specified billing cycle

            var billableServices = new List<FiberServiceAdditionalService>();

            List<FiberServiceAdditionalService> activeBillableServices = additionalServices.Where(srv => srv.ProductCode != null && !srv.AlwaysBillFromDate.HasValue
                && (!srv.DeactivatedOnUtc.HasValue && !srv.DeactivationScheduledOnUtc.HasValue || (srv.DeactivationScheduledOnUtc ?? srv.DeactivatedOnUtc).Value.ToLocalTime().Date > billedCycleStartDate)
            ).ToList();

            List<FiberServiceAdditionalService> alwaysBillableServices = additionalServices.Where(srv => srv.ProductCode != null && srv.AlwaysBillFromDate.HasValue
                && (!srv.AlwaysBillToDate.HasValue || srv.AlwaysBillToDate.Value.Date > billedCycleStartDate.Date)
            ).ToList();

            billableServices.AddRange(activeBillableServices);
            billableServices.AddRange(alwaysBillableServices);

            return billableServices
                .Where(srv => !srv.LinkedAdditionalServiceId.HasValue || billableServices.Any(linkedService => linkedService.AdditionalServiceId == srv.LinkedAdditionalServiceId))
                .ToList();
        }

        public static DateTime? GetAppliedDiscountEndDate(DateTime startDate, int? applyDuration, int billingCycleDuration)
        {
            if (!applyDuration.HasValue) return null;

            DateTime endDate = startDate;
            int remainingApplyDuration = applyDuration.Value;

            while (remainingApplyDuration > 0)
            {
                endDate = endDate.AddMonths(Math.Min(remainingApplyDuration, billingCycleDuration));
                remainingApplyDuration = remainingApplyDuration - billingCycleDuration;
            }

            return endDate;
        }
    }
}