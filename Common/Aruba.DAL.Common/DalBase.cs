using System;
using System.Configuration;

namespace Aruba.DAL.Common
{
    public class DalBase
    {
        public string ConfigName { get; private set; }
        public string ConnectionString { get; private set; }
        public string ProviderName { get; private set; }

        public DalBase(string configName)
        {
            ConfigName = configName;
            var connectionStringSetting = ConfigurationManager.ConnectionStrings[configName];
            if (connectionStringSetting == null)
                throw new Exception(string.Format("Cannot find connection string: {0}", configName));

            ConnectionString = connectionStringSetting.ConnectionString;
            ProviderName = connectionStringSetting.ProviderName;
        }
    }
}
