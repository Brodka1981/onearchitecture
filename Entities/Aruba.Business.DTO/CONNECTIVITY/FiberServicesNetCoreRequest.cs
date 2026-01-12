using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FiberServicesNetCoreRequest
    {
        public string OFServiceId { get; set; }
        public string OFResourceId { get; set; }
        public ConnectivityServiceStatus? ConnectivityStatus { get; set; }
        public string ConnectionTypeCode { get; set; }
        public string ProviderCode { get; set; }
        public int? Svlan { get; set; }
        public int? Cvlan { get; set; }
        public string Kit { get; set; }
        public string RadiusProfile { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}
