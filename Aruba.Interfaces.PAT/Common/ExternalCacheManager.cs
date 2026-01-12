using Enyim.Caching;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.PAT.Common
{
    public static class ExternalCacheManager
    {

        private static MemcachedClient MemCachedClient;

        static ExternalCacheManager()
        {
            try
            {
                MemCachedClient = new MemcachedClient();
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Message: Cannot create and initialize type {ExternalCacheManager} -> MemcachedClient InnerMessage: {0}", ex.Message));
            }
        }



        public static T GetCache<T>(string key) where T : class
        {
            try
            {

                if (!string.IsNullOrEmpty(key))
                {
                    var strObj = MemCachedClient.Get<string>(key);
                    var obj = JsonConvert.DeserializeObject<T>(strObj);
                    return obj;
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }

        public static bool SetCache<T>(string key, T obj, TimeSpan? tsExpireTime = null) where T : class
        {
            bool bStored = false;
            try
            {

                if (!string.IsNullOrEmpty(key))
                {
                    if (tsExpireTime.HasValue)
                    {
                        bStored = MemCachedClient.Store(Enyim.Caching.Memcached.StoreMode.Set, key, JsonConvert.SerializeObject(obj), tsExpireTime.Value);
                    }
                    else
                    {
                        bStored = MemCachedClient.Store(Enyim.Caching.Memcached.StoreMode.Set, key, JsonConvert.SerializeObject(obj));
                    }
                }
            }
            catch
            { }
            return bStored;
        }

        public static bool InvalidateCache(string key)
        {
            return MemCachedClient.Remove(key);
        }
    }
}
