using System;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    public static class ProcessingErrorUtility
    {
        public static string GetDescription(MessageCode errorCode, Exception exception = null)
        {
            if (errorCode == null) return null;

            return exception != null
                ? $"[{errorCode.Code}] {errorCode.Message} [{exception.ToString()}]"
                : $"[{errorCode.Code}] {errorCode.Message}";
        }
    }
}