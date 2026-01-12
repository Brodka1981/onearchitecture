using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Aruba.Workflow.WebApi.Common.Controllers
{
    public class SystemController : ApiController
    {
        public List<string> GetConfigCacheInfo(string authKey)
        {
            if (authKey != ConfigurationManager.AppSettings["SystemCtrlAuthKey"])
                return null;

            return InternalCacheManager.GetConfigCacheInfo();
        }

        public bool ReloadConfigCache(string authKey, bool force)
        {
            if (authKey != ConfigurationManager.AppSettings["SystemCtrlAuthKey"])
                return false;

            Business.ReadModel.CacheManager cacheManager_Sys_RolesAndOperations = null;
            Business.ReadModel.CacheManager cacheManager_Sys_MessageBrokerConfigs = null;

            if (!force)
            {
                var confReadInterface = new CONF_ReadModelInterface(null);
                var cacheManagers = confReadInterface.GetCacheManager(null, "ARUBA", "ARUBA");
                cacheManager_Sys_RolesAndOperations = cacheManagers.Where(x => x.CacheName.Equals(InternalCacheManager.CacheName_Sys_RolesAndOperations, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                cacheManager_Sys_MessageBrokerConfigs = cacheManagers.Where(x => x.CacheName.Equals(InternalCacheManager.CacheName_Sys_MessageBrokerConfigs, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
            }
            
            bool ret1 = InternalCacheManager.ReloadCache_Sys_RolesAndOperations(cacheManager_Sys_RolesAndOperations, force);
            bool ret2 = InternalCacheManager.ReloadCache_Sys_MessageBrokerConfigs(cacheManager_Sys_MessageBrokerConfigs, force);
            return ret1 && ret2;
        }

        public bool ReloadCatalogCache(string authKey, bool force)
        {
            if (authKey != ConfigurationManager.AppSettings["SystemCtrlAuthKey"])
                return false;

            COMM_ReadModelInterface.RefreshCatalogCache();
            return true;
        }

        public bool ReloadValidationCache(string authKey)
        {
            if (authKey != ConfigurationManager.AppSettings["SystemCtrlAuthKey"])
                return false;

            Aruba.Workflow.WebApi.Common.Controllers.Base.ApiControllerValidatorBase.LoadValidationRules(true);
            return true;
        }
    }
}
