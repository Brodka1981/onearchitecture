using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WebApi.Common.Controllers.Base
{
    public class AuthCache
    {
        public string Key { get; set; }
        public DateTime? DateIns { get; set; }
        public int? ExpiryMinutes { get; set; }
        public bool IsExpired
        {
            get
            {
                if (DateIns.HasValue && ExpiryMinutes.HasValue)
                {
                    var expireDate = DateIns.Value.Add(TimeSpan.FromMinutes(ExpiryMinutes.Value));
                    return (expireDate.CompareTo(DateTime.Now) < 0);
                }
                return false;
            }
        }
        public UserContext UserContext { get; set; }
        public List<Business.ReadModel.AUTH.UserRole> UserRoles { get; set; }
    }

    public static class ExternalCacheManager
    {
        private const string PREFIX_AuthCache = "AuthCache_";

        private static Enyim.Caching.MemcachedClient MemCachedClient;

        private static bool? _useExternalCache;
        private static bool UseExternalCache
        {
            get
            {
                if (!_useExternalCache.HasValue)
                    _useExternalCache = ConfigurationManager.AppSettings.Get("UseExternalCache").ToBool();
                return _useExternalCache.GetValueOrDefault();
            }
        }

        private static int? _tokenExpiryMinutes;
        public static int TokenExpiryMinutes
        {
            get
            {
                if (!_tokenExpiryMinutes.HasValue)
                    _tokenExpiryMinutes = ConfigurationManager.AppSettings.Get(Consts.TOKEN_EXPIRY).ToInt(30);
                return _tokenExpiryMinutes.GetValueOrDefault(30);
            }
        }

        static ExternalCacheManager()
        {
            try
            {
                if (UseExternalCache)
                    MemCachedClient = new Enyim.Caching.MemcachedClient();
            }
            catch
            {
                _useExternalCache = false;
            }
        }

        public static AuthCache GetAuthCache(UserAuthSsoToken userAuthSsoToken)
        {
            try
            {
                if (!UseExternalCache)
                    return null;

                if (userAuthSsoToken != null && !string.IsNullOrEmpty(userAuthSsoToken.CerberoToken))
                {
                    string key = string.Format("{0}_{1}", PREFIX_AuthCache, userAuthSsoToken.CerberoToken);

                    var strObj = MemCachedClient.Get<string>(key);
                    var authCache = JsonSerializer.StringToObject<AuthCache>(strObj);
                    return authCache;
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

        public static void SetAuthCache(AuthCache authCache)
        {
            try
            {
                if (!UseExternalCache)
                    return;

                if (authCache != null && !string.IsNullOrEmpty(authCache.Key))
                {
                    authCache.DateIns = DateTime.Now;
                    authCache.ExpiryMinutes = TokenExpiryMinutes;

                    bool bStored = MemCachedClient.Store(Enyim.Caching.Memcached.StoreMode.Set, authCache.Key, JsonSerializer.ObjectToString(authCache), TimeSpan.FromMinutes(TokenExpiryMinutes));
                }
            }
            catch
            { }
        }

        public static void SetAuthCache(UserAuthSsoToken userAuthSsoToken, UserContext userContext, List<Business.ReadModel.AUTH.UserRole> userRoles)
        {
            try
            {
                if (!UseExternalCache)
                    return;

                if (userAuthSsoToken == null || string.IsNullOrEmpty(userAuthSsoToken.CerberoToken))
                    return;

                string key = string.Format("{0}_{1}", PREFIX_AuthCache, userAuthSsoToken.CerberoToken);

                AuthCache authCache = new AuthCache();
                authCache.Key = key;
                authCache.UserContext = userContext;
                authCache.UserRoles = userRoles;
                SetAuthCache(authCache);
            }
            catch
            { }
        }

        public static void ClearAuthCache(UserAuthSsoToken userAuthSsoToken)
        {
            try
            {
                if (!UseExternalCache)
                    return;

                if (userAuthSsoToken == null || string.IsNullOrEmpty(userAuthSsoToken.CerberoToken))
                    return;

                string key = string.Format("{0}_{1}", PREFIX_AuthCache, userAuthSsoToken.CerberoToken);

                bool bRemoved = MemCachedClient.Remove(key);
            }
            catch
            { }
        }


        public static T GetCache<T>(string key) where T : class
        {
            try
            {
                if (!UseExternalCache)
                    return null;

                if (!string.IsNullOrEmpty(key))
                {
                    var strObj = MemCachedClient.Get<string>(key);
                    var obj = JsonSerializer.StringToObject<T>(strObj);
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

        public static void SetCache<T>(string key, T obj, TimeSpan? tsExpireTime = null) where T : class
        {
            try
            {
                if (!UseExternalCache)
                    return;

                if (!string.IsNullOrEmpty(key))
                {
                    bool bStored;
                    if (tsExpireTime.HasValue)
                    {
                        bStored = MemCachedClient.Store(Enyim.Caching.Memcached.StoreMode.Set, key, JsonSerializer.ObjectToString(obj), tsExpireTime.Value);
                    }
                    else
                    {
                        bStored = MemCachedClient.Store(Enyim.Caching.Memcached.StoreMode.Set, key, JsonSerializer.ObjectToString(obj));
                    }
                }
            }
            catch
            { }
        }

        public static void ClearCache(string key)
        {
            try
            {
                if (!UseExternalCache)
                    return;

                if (!string.IsNullOrEmpty(key))
                {
                    bool bRemoved = MemCachedClient.Remove(key);
                }
            }
            catch
            { }
        }

    }
}
