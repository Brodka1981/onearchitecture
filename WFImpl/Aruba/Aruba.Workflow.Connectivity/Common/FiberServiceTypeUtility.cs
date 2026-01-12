using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Connectivity.Common
{
    public static class FiberServiceTypeUtility
    {
        public static bool IsMise(this FiberServiceType fiberServiceType) => fiberServiceType == FiberServiceType.ProMiseAll;

        public static bool HasFixedStaticIpv4(this FiberServiceType fiberServiceType) => fiberServiceType == FiberServiceType.ProMiseAll || fiberServiceType == FiberServiceType.Pro || fiberServiceType == FiberServiceType.FttcPro;
    }
}