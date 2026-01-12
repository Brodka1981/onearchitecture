using System.Configuration;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    public static class OpenFiberRequestHelper
    {
        private static readonly string PhonePrefixToIgnore = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.PhonePrefixToIgnore")?.Trim();

        public static string TrimPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber) || string.IsNullOrWhiteSpace(PhonePrefixToIgnore))
            {
                return phoneNumber;
            }

            return Regex.Replace(phoneNumber.Trim(), $"^{Regex.Escape(PhonePrefixToIgnore)}", string.Empty);
        }
    }
}