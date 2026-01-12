using System;

namespace Aruba.Workflow.ArubaWF.DcServices.Common
{
    public static class WFUtils
    {
        static public string GetAllExcMessage(Exception exc)
        {
            return $"{exc.Message}{(exc.InnerException != null ? $" - Inner exc details: {GetAllExcMessage(exc.InnerException)}" : "")}";
        }
    }
}
