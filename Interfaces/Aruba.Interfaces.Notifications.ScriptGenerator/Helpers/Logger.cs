using Aruba.Interfaces.Notifications.ScriptGenerator.Entities;
using System;

namespace NotificationsV2.ScriptGenerator.Helpers
{
    /// <summary>
    /// A logger that writes to a CreateScriptsResult object
    /// </summary>
    public class ResultObjectLogger : ILogger
    {
        private readonly CreateScriptsResult _resObj;

        public ResultObjectLogger(CreateScriptsResult resObj)
        {
            _resObj = resObj;
        }

        public void Info(string message, params object[] arg)
        {
            _resObj.AddInfo(FormatMessage(message, arg));
        }

        public void Error(string message, params object[] arg)
        {
            _resObj.AddError(FormatMessage(message, arg));
        }

        private static string FormatMessage(string message, params object[] arg)
        {
            return string.Format("{0:dd/MM/yyyy hh:mm:ss.ms}: {1}",
                DateTime.Now,
                string.Format(message, arg));
        }
    }
}
