using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsReverseDnsRequest
    {
        public int ServiceId { get; set; }
        public Enums.CloudDcsServiceType ServiceType { get; set; }
        public string SearchString {  get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }

        public int? PageSize { get; set; }
        public int? Offset { get; set; }

        public CloudDcsReverseDnsRequest() 
        {
            SortMode = "DESC";
            SortBy = null;
            PageSize = 20;
            SearchString = string.Empty;
            ServiceType = Enums.CloudDcsServiceType.Server;
        }

        public CloudDcsReverseDnsRequest(Enums.CloudDcsServiceType serviceType) : base()
        {
            ServiceType = serviceType;
        }
    }
}
