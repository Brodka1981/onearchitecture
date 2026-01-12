using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Cache
{
    public class ConnectivityServiceCacheInput
    {
        public int LoginId { get; set; }
        public string ConnectivityStatusIds { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
        public OrderCacheAction CacheAction { get; set; } = OrderCacheAction.None;
              
    }
}