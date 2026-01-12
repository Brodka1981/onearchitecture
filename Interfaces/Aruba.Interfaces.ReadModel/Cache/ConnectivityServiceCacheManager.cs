using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Cache;
using Aruba.Business.ReadModel.Enums;
using Aruba.Managment.DAL.FullDAL;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.CONNECTIVITY;

namespace Aruba.Interfaces.ReadModel.Cache
{
    public class ConnectivityServiceCacheManager
    {
        private ConnectivityServiceCacheInput inputParams;
        private ConcurrentDictionary<string, CustomerConnectivityService> connectivityDataset;

        public ConnectivityServiceCacheManager(ConnectivityServiceCacheInput parameters)
        {
            inputParams = parameters;
            connectivityDataset = new ConcurrentDictionary<string, CustomerConnectivityService>();
        }

        public CustomerConnectivityServiceResult GetConnectivityServices(Func<int, string, List<CustomerConnectivityService>> fiberMethod)
        {
            Init();

            if (inputParams.CacheAction != OrderCacheAction.None)
            {
                UpdateOrderDataSet(fiberMethod.Invoke(inputParams.LoginId, inputParams.ConnectivityStatusIds));                
            }

            var query = connectivityDataset.Values.AsQueryable();

            var totalCount = query.Count();
            if (inputParams.SortBy != null && inputParams.SortMode != null)
                query = query.OrderBy(inputParams.SortBy, inputParams.SortMode);

            if (inputParams.CurrentPage != null && inputParams.PageSize != null)
                query = query.Skip((inputParams.CurrentPage.Value - 1) * inputParams.PageSize.Value)
                             .Take(inputParams.PageSize.Value);

            var internalResult = new CustomerConnectivityServiceResult
            {
                CurrentPage = inputParams.CurrentPage,
                TotRec = totalCount,
                CustomerConnectivityServiceList = query.ToList()
            };

            return internalResult;
        }

        private void Init()
        {
            inputParams.CacheAction = OrderCacheAction.FullRefresh;
        }        

        private void UpdateOrderDataSet(List<CustomerConnectivityService> services)
        {
            services.ForEach((service) =>
            {
                CustomerConnectivityService item = null;
                var key = string.Format("{0}_{1}", service.ServiceId, service.ServiceType);
                if (connectivityDataset.ContainsKey(key))
                {
                    if (!connectivityDataset.TryRemove(key, out item))
                        throw new InvalidOperationException(string.Format("Couldn't remove service {0}", key));
                }
                connectivityDataset.TryAdd(key, service);
            });
        }
    }
}