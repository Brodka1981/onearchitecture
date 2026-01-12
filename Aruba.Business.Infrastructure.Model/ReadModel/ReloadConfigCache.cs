using System;

namespace Aruba.Business.Infrastructure.Model.ReadModel
{
    public class ReloadConfigCache
    {
        public int ReloadConfigCacheID { get; set; }
        public string ReloadCacheKey { get; set; }
        public DateTime? LastReloadDate { get; set; }
    }
}
