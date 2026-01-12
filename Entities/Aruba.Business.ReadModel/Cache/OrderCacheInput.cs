using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Cache
{
    public class OrderCacheInput
    {
        public List<ServiceTypes> ServiceTypes { get; set; }
        public int? ServiceId { get; set; }
        public string Login { get; set; }
        public string OrderId { get; set; }
        public int? StatusId { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
        public OrderCacheAction CacheAction { get; set; }
      
    }
}