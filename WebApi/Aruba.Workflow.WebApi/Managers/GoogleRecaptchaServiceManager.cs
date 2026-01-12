using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Aruba.Workflow.WebApi.Managers
{
    public class GoogleRecaptchaServiceManager
    {
        public static T GetAndMapSettings<T>(string configName)
        {
            string settingsString = ConfigurationManager.AppSettings[configName];
            string settingsJson = "";
            var settingsJsonSplitted = settingsString.Split(';');
            settingsJson = settingsJson + "{";
            for (int i = 0; i < settingsJsonSplitted.Length; i++)
            {
                var singleVariable = settingsJsonSplitted[i].Split(',');
                settingsJson += $"\n\"{singleVariable[0]}\" : \"{singleVariable[1]}\"";
                if (i != settingsJsonSplitted.Length - 1)
                    settingsJson += " , ";
            }
            settingsJson = settingsJson + "\n}";
            return JsonSerializer.StringToObject<T>(settingsJson);
        }
    }
}