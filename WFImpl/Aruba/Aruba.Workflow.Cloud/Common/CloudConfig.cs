using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Cloud.Common
{
    public static class CloudConfig
    {
        internal static bool UseClassicAtivationWorkflow
        {
            get
            {
                var key = "UseClassicAcitvationWorkflow";

                bool useClassicAcitvationWorkflow;

                if (ConfigurationManager.AppSettings[key] != null &&
                    bool.TryParse(ConfigurationManager.AppSettings[key], out useClassicAcitvationWorkflow))
                {
                    return useClassicAcitvationWorkflow;
                }

                return false;
            }
        }

        internal static int ArubaCompanyId
        {
            get
            {
                var key = "CloudCompanyIdAruba";

                int cloudCompanyIdAruba;

                if (ConfigurationManager.AppSettings[key] != null &&
                    int.TryParse(ConfigurationManager.AppSettings[key], out cloudCompanyIdAruba))
                {
                    return cloudCompanyIdAruba;
                }

                return 1;
            }
        }

        internal static string GetCustomerProviderEndPoint(string companyPrefixCode)
        {
            var key = companyPrefixCode + "_CustomerProviderEndPoint";
            return ConfigurationManager.AppSettings[key];
        }

        internal static string CustomerCareEmailAddresses
        {
            get
            {
                var key = "CustomerCareEmailAddresses";
                
                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings[key]))
                {
                    return ConfigurationManager.AppSettings[key];
                }

                return null;
            }
        }

        internal static string ViesReportCustomerCare
        {
            get
            {
                var key = "CloudVIESReportCustomerCare";

                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings[key]))
                {
                    return ConfigurationManager.AppSettings[key];
                }

                return null;
            }
        }

        internal static string ViesReportSenderName
        {
            get
            {
                var key = "CloudVIESReportSenderName";

                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings[key]))
                {
                    return ConfigurationManager.AppSettings[key];
                }

                return null;
            }
        }

        private static Credentials _notificationUser;
        private static object _lockNotificationCredentials = new object();
        public static Credentials NotificationUser
        {
            get
            {                
                lock (_lockNotificationCredentials)
                {
                    if(_notificationUser == null)
                    {
                        _notificationUser = new Credentials();

                        var usernameKey = "Notifications.UserName";
                        var pwdKey = "Notifications.Password";

                        if (!string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings[usernameKey]))
                            _notificationUser.Username = ConfigurationManager.AppSettings[usernameKey];

                        if (!string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings[pwdKey]))
                            _notificationUser.Password = ConfigurationManager.AppSettings[pwdKey];
                    }

                    return _notificationUser;
                }                
            }
        }

        internal static List<string> IgnoreAlreadyUsedCouponCodes
        {
            get
            {
                var key = "IgnoreAlreadyUsedCouponCodes";

                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings[key]))
                {
                    return ConfigurationManager.AppSettings[key]
                                                    .Split(new char[] { ',', ';'}, StringSplitOptions.RemoveEmptyEntries)
                                                    .Select(c => c.Trim())
                                                    .ToList();
                }

                return new List<string>();
            }
        }
    }
}
