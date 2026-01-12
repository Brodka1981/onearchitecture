using System;

namespace Aruba.Workflow.Office365.Order
{
    public static class Utils
    {
        public static int GetMissingMonthsToExpirationDate(DateTime expirationDate, DateTime upgradeDate, int renewalTheresold = 1)
        {
            int missingMonths = 0;

            var dayToExpiring = (int)expirationDate.Subtract(upgradeDate).TotalDays;
            if (dayToExpiring > 0)
            {
                if (dayToExpiring > renewalTheresold)
                {
                    missingMonths = (int)Math.Floor(Convert.ToDouble(dayToExpiring / 30));
                    if (Math.Abs((dayToExpiring % 30)) > renewalTheresold)
                        missingMonths++;
                }
            }

            return missingMonths;
        }
    }
}