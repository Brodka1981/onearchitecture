using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WebApi.Common
{
    public static class Config
    {
        static bool GetBooleanValue(string key, bool defaultValue)
        {
            var s = ConfigurationManager.AppSettings.Get(key);
            if (!string.IsNullOrEmpty(s))
            {
                bool b;
                if (bool.TryParse(s, out b))
                {
                    return b;
                }
            }
            return defaultValue;
        }

        public static string PrivacyContractCode
        {
            get
            {
                var s = ConfigurationManager.AppSettings.Get("PrivacyContractCode");
                return s;
            }
        }

        public static int GetDefaultLanguageID()
        {
            int defaultCommunicationLanguageID = 1;

            var defaultCommunicationLanguageIDEntry = ConfigurationManager.AppSettings["DefaultCommunicationLanguageID"];
            if (!String.IsNullOrWhiteSpace(defaultCommunicationLanguageIDEntry))
            {
                Int32.TryParse(defaultCommunicationLanguageIDEntry, out defaultCommunicationLanguageID);
            }

            return defaultCommunicationLanguageID;
        }
    }
}
