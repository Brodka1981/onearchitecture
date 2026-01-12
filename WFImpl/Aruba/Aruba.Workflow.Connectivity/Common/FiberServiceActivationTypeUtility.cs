using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Connectivity.Common
{
    public static class FiberServiceActivationTypeUtility
    {
        public static bool IsMigration(this FiberServiceActivationType activationType) => activationType == FiberServiceActivationType.Migration;
    }
}