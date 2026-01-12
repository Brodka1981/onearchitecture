using Aruba.ServiceReferences;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Aruba.Interfaces.ReadModel
{
    
    public static class InternalCacheManager
    {
        private static readonly bool Enabled = ConfigurationManager.AppSettings.Get("InternalCacheManager_Enabled").ToBool(true);
        private static readonly int PollingSec = ConfigurationManager.AppSettings.Get("InternalCacheManager_PollingSec").ToInt(180);
        private static Thread ThreadAutoRefreshCacheWorker;
        private static ManualResetEvent ManualResetEvent = new ManualResetEvent(false);
        private static bool StopRequest = false;

        public const string CacheName_Sys_RolesAndOperations = "Sys_RolesAndOperations";
        public const string CacheName_Sys_MessageBrokerConfigs = "Sys_MessageBrokerProducerConfigs";
        public const string CacheName_Sys_WsAdminCompanyAdministrators = "Sys_WsAdminCompanyAdministrators";
        public const string CacheName_GetCountries = "GetCountries";

        private static readonly object objLock = new object();
        private static Dictionary<string, DateTime?> CacheDates = new Dictionary<string, DateTime?>();
        
        public static void Start()
        {
            if (!Enabled)
                return;

            StopRequest = false;
            if (ThreadAutoRefreshCacheWorker == null || !ThreadAutoRefreshCacheWorker.IsAlive)
            {
                ThreadAutoRefreshCacheWorker = new Thread(AutoRefreshCacheWorker);
                ThreadAutoRefreshCacheWorker.IsBackground = true;
                ThreadAutoRefreshCacheWorker.Start();
            }
        }

        public static void Stop()
        {
            StopRequest = true;
            ManualResetEvent.Set();
        }

        private static void AutoRefreshCacheWorker()
        {
            while (!StopRequest)
            {
                try
                {
                    var confReadInterface = new CONF_ReadModelInterface(null);
                    var cacheManagers = confReadInterface.GetCacheManager(null, "ARUBA", "ARUBA");

                    foreach (var cacheManager in cacheManagers)
                    {

                        if (IsCacheUpdated(cacheManager, true))
                            continue;
                        
                        switch (cacheManager.CacheName)
                        {
                            case CacheName_Sys_RolesAndOperations:
                                try
                                {   
                                    ReloadCache_Sys_RolesAndOperations(cacheManager);
                                }
                                catch
                                { }
                                break;

                            case CacheName_Sys_MessageBrokerConfigs:
                                try
                                {   
                                    ReloadCache_Sys_MessageBrokerConfigs(cacheManager);
                                }
                                catch
                                { }
                                break;

                            case CacheName_Sys_WsAdminCompanyAdministrators:
                                try
                                {
                                    ReloadCache_Sys_WsAdminCompanyAdministrators(cacheManager);
                                }
                                catch
                                { }
                                break;

                            case CacheName_GetCountries:
                                try
                                {
                                    ReloadCache_GetCountries();
                                }
                                catch
                                { }
                                break;
                            default:
                                break;
                        }

                        UpdateCacheDate(cacheManager);
                    }
                }
                catch
                { }
                ManualResetEvent.WaitOne(PollingSec * 1000);
            }
        }

        public static bool IsCacheUpdated(Business.ReadModel.CacheManager cacheManager, bool addIfNotExist = false)
        {
            if (cacheManager == null)
                return true;
            
            DateTime? currentCacheDate;
            if (!CacheDates.TryGetValue(cacheManager.CacheName, out currentCacheDate))
            {
                if (addIfNotExist)
                    UpdateCacheDate(cacheManager);
                return true;
            }

            if (currentCacheDate.GetValueOrDefault() == cacheManager.CacheDate)
                return true;

            return false;
        }

        private static void UpdateCacheDate(Business.ReadModel.CacheManager cacheManager)
        {
            if (cacheManager == null)
                return;

            lock (objLock)
            {
                CacheDates[cacheManager.CacheName] = cacheManager.CacheDate;
            }
        }

        public static bool ReloadCache_Sys_RolesAndOperations(Business.ReadModel.CacheManager cacheManager = null, bool force = false)
        {
            if (force || !IsCacheUpdated(cacheManager))
            {
                AUTH_ReadModelInterface.ReloadChache();

                UpdateCacheDate(cacheManager);
                return true;
            }

            return false;
        }

        public static bool ReloadCache_Sys_MessageBrokerConfigs(Business.ReadModel.CacheManager cacheManager = null, bool force = false)
        {
            if (force || !IsCacheUpdated(cacheManager))
            {
                MessageBrokerSystem.DAL.ArubaMessageBrokerDal.ReloadConfigCache(true);

                UpdateCacheDate(cacheManager);
                return true;
            }

            return false;
        }

        public static bool ReloadCache_Sys_WsAdminCompanyAdministrators(Business.ReadModel.CacheManager cacheManager = null, bool force = false)
        {
            if (force || !IsCacheUpdated(cacheManager))
            {
                ServiceManager.LoadWsAdminCompanyAdministratorsUsers(true);
                ServiceManager.LoadWsAdminCompanyAdministratorsPasswords(true);

                UpdateCacheDate(cacheManager);
                return true;
            }

            return false;
        }

        public static bool ReloadCache_GetCountries(Business.ReadModel.CacheManager cacheManager = null, bool force = false)
        {
            if (force || !IsCacheUpdated(cacheManager))
            {
                CUST_ReadModelInterface.ReloadCacheCountries();
                return true;
            }

            return false;
        }

        public static List<string> GetConfigCacheInfo()
        {   
            var listRet = new List<string>();

            if (!Enabled)
            {
                listRet.Add("Disabled");
                return listRet;
            }

            var confReadInterface = new CONF_ReadModelInterface(null);
            var cacheManagers = confReadInterface.GetCacheManager(null, "ARUBA", "ARUBA");

            foreach (var cacheManager in cacheManagers)
            {
                var isCacheUpdated = InternalCacheManager.IsCacheUpdated(cacheManager);
                var s = string.Format("{0}: {1}", cacheManager.CacheName, isCacheUpdated);
                listRet.Add(s);
            }

            return listRet;
        }
    }
}
