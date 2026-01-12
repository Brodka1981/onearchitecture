using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;
using Aruba.Business.ReadModel;

namespace Aruba.Interfaces.ReadModel
{
    public class CONF_ReadModelInterface : ModelInterfaceBase
    {
        
        ArubaConfigReadDAL dalConfig = new ArubaConfigReadDAL();

        public CONF_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public List<CacheManager> GetCacheManager(string cacheName, string companyCode, string brandCode)
        {
            var cacheConfigs = new List<CacheManager>();
            var cacheConfigsAll = dalConfig.Context.GetCacheManager(cacheName, companyCode, brandCode).Select(c => new CacheManager() {             
                BrandCode = c.BrandCode,
                CacheDate = c.CacheDate,
                CacheName = c.CacheName,
                CompanyCode = c.CompanyCode
            }).ToList();

            //Get CacheConfigs in priority             
            foreach (var cacheNameConfig in cacheConfigsAll.GroupBy(c => c.CacheName).Select(c => c.First().CacheName))
            {
                var cacheToGet = cacheConfigsAll
                    .Where(c => c.CacheName == cacheNameConfig
                        && (c.CompanyCode == companyCode || c.CompanyCode == null)
                        && (c.BrandCode == brandCode || c.BrandCode == null))
                    .OrderByDescending(c => c.CompanyCode)
                    .ThenByDescending(c => c.BrandCode)
                    .First();

                if (cacheToGet != null)
                {
                    cacheConfigs.Add(cacheToGet);
                }
            }            

            return cacheConfigs;
        }
        

    }
}