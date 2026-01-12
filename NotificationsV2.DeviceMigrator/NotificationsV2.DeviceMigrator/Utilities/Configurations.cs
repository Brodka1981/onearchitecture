using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.DeviceMigrator.Utilities
{
    public static class Configurations
    {
        public const string DEVICE_MIGRATOR_USERNAME = "NotificationsV2.DeviceMigrator";

        public static string ServiceTypeCode { get { return ConfigurationManager.AppSettings["ServiceTypeCode"]; } }
        public static string FCM_AuthToken { get { return ConfigurationManager.AppSettings["FCM_AuthToken"]; } }
        public static string FCM_ApplicationName { get { return ConfigurationManager.AppSettings["FCM_ApplicationName"]; } }
        public static bool OnlyNewDevice { get { return !string.IsNullOrEmpty(ConfigurationManager.AppSettings["OnlyNewDevice"]) && ConfigurationManager.AppSettings["OnlyNewDevice"].ToUpper() == "TRUE"; } }
        public static DateTime? LastMigrationDate
        {
            get
            {
                DateTime? result = null;
                try
                {
                    var date = ConfigurationManager.AppSettings["LastMigrationDate"];
                    if (!string.IsNullOrWhiteSpace(date))
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<DateTime?>($"\"{date}\"");
                }
                catch { }
                return result;
            }
        }


        private static string _logPath;
        public static string LogPath
        {
            get
            {
                if (string.IsNullOrEmpty(_logPath))
                {
                    _logPath = ConfigurationManager.AppSettings["LogPath"];
                    if (string.IsNullOrWhiteSpace(_logPath))
                        _logPath = System.IO.Directory.GetCurrentDirectory();
                }
                return _logPath;
            }
        }
    }
}
