
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;

namespace Aruba.Voucher.Infrastructure
{
    public class RepositoryBase  
    {
        public static ConnectionStringSettings CBA_Slave_ConnectionString_Settings
        {
            get
            {
                var cba_ConnectionString_Settings = ConfigurationManager.ConnectionStrings[Consts.CBA_Slave_ConnectionString_SettingName];
                if (cba_ConnectionString_Settings == null)
                {
                    throw new ConfigurationErrorsException("ConnectionStringSettings '" + Consts.CBA_Slave_ConnectionString_SettingName + "' is required");
                }
                return cba_ConnectionString_Settings;
            }
        }


        public static ConnectionStringSettings CBA_Master_ConnectionString_Settings
        {
            get
            {
                var cba_ConnectionString_Settings = ConfigurationManager.ConnectionStrings[Consts.CBA_Master_ConnectionString_SettingName];
                if (cba_ConnectionString_Settings == null)
                {
                    throw new ConfigurationErrorsException("ConnectionStringSettings '" + Consts.CBA_Master_ConnectionString_SettingName + "' is required");
                }
                return cba_ConnectionString_Settings;
            }
        }
        

    }
}
