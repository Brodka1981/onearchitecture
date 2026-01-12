using Aruba.Workflow.ArubaWF.CustomerDocument;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Common
{    
    public static class ProcessingErrorUtility
    {
        internal static string GetDescription(MessageCode errorCode, Exception exception)
        {
            if (errorCode == null) return null;

            return exception != null
                ? $"[{errorCode.Code}] {errorCode.Message} [{exception.ToString()}]"
                : $"[{errorCode.Code}] {errorCode.Message}";
        }

        internal static string GetDescription(MessageCode errorCode, DocFlyResult result)
        {
            if (errorCode == null) return null;

            return result != null
                ? $"[{errorCode.Code}] {errorCode.Message} [{result.ErrorMessage}] {result.RawContent}"
                : $"[{errorCode.Code}] {errorCode.Message}";
        }
    }
}
