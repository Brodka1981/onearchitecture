using System.Configuration;

namespace Aruba.Business.ReadModel.Cache
{
    public static class OrderCacheConfig
    {
        public static string RefreshCacheKeyFormat
        {
            get
            {
                return "{0}_ordersRefresh";
            }
        }

        public static string OrdersKeyFormat
        {
            get
            {
                return "{0}_orders";
            }
        }        
    }
}