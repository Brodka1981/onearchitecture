using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CustomerConnectivityServiceParameters
    {
        public string ConnectivityStatusIds { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }        
    }
}
