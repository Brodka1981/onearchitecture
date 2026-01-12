using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportCompanyConsole.Helpers
{
    public static class ConfigurationHelpers
    {
        public static T GetValue<T>(string key)
        {
            return (T)Convert.ChangeType(ConfigurationManager.AppSettings[key], typeof(T));
        }
    }

    public class Configurations
    {
        public static string LogPath { get { return ConfigurationHelpers.GetValue<string>("LogPath"); } }

        #region Excel File Parameters

        public static string ExcelFile { get { return ConfigurationHelpers.GetValue<string>("ExcelFile"); } }
        
        public static int? StartRow
        {
            get
            {
                if (ConfigurationManager.AppSettings["StartRow"] == String.Empty)
                {
                    return null;
                }

                return ConfigurationHelpers.GetValue<int>("StartRow");
            }
        }

        public static int? EndRow
        {
            get
            {
                if (ConfigurationManager.AppSettings["EndRow"] == String.Empty)
                {
                    return null;
                }

                return ConfigurationHelpers.GetValue<int>("EndRow");
            }
        }

        #endregion

        #region Login Parameters

        public static string ClientIP { get { return ConfigurationHelpers.GetValue<string>("ClientIP"); } }
        public static string AppName { get { return ConfigurationHelpers.GetValue<string>("AppName"); } }
        public static string Version { get { return ConfigurationHelpers.GetValue<string>("Version"); } }
        public static string Login { get { return ConfigurationHelpers.GetValue<string>("Login"); } }
        public static string Password { get { return ConfigurationHelpers.GetValue<string>("Password"); } }
        public static string ContextUserName { get { return ConfigurationHelpers.GetValue<string>("ContextUserName"); } }
        public static int RequiredRole { get { return ConfigurationHelpers.GetValue<int>("RequiredRole"); } }
        public static int CompanyID { get { return ConfigurationHelpers.GetValue<int>("CompanyID"); } }
        public static int BrandID { get { return ConfigurationHelpers.GetValue<int>("BrandID"); } }

        #endregion
    }    
}
