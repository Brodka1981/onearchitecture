using System.Configuration;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    public static class OpenFiberProvisioningConstants
    {
        public static readonly string OperatorCode = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.OperatorCode") ?? "ARU";
        public static readonly string WholesaleOperatorCode = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.WholesaleOperatorCode") ?? "OF";

        public static readonly int ProvisioningLockTimeoutSec = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.ProvisioningLockTimeoutSec").ToInt(180);

        public static readonly string SuspendedServiceRadiusProfile = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.SuspendedServiceRadiusProfile") ?? "ARU_03";
        public static readonly string StopGoRadiusProfile = ConfigurationManager.AppSettings.Get("Fiber.StopGoRadiusProfile") ?? "ARU_04";

        public const string CustomInstallationOFServiceName = "1";
    }
}