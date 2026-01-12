using System;
using System.Configuration;

namespace Aruba.Workflow.Connectivity.Common
{
    public static class FiberOrderUnpaidExpirationUtility
    {
        private static readonly int MonthsToWaitForPayment = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Order.MonthsToWaitForPayment").ToInt(3);

        public static DateTime GetExpirationDate(DateTime orderDate) => orderDate.Date.AddMonths(MonthsToWaitForPayment);
    }
}