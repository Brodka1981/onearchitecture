using System.Collections.Generic;

namespace Aruba.Common.Extensions.DTO
{
    public class ServerDetail
    {
        public ServerDetail()
        {
            ServerDetailItems = new List<ServerDetailItem>();
        }

        /// <summary>
        /// Lis of ordered products.
        /// </summary>
        public List<ServerDetailItem> ServerDetailItems { get; set; }
      
    }
}