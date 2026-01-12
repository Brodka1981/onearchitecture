using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CancelExpiredDcServicesOrdersResponse
    {
        public CancelExpiredDcServicesOrdersResponse()
        {
            Details = new List<CancelExpiredDcServicesOrdersDetail>();
        }

        public List<CancelExpiredDcServicesOrdersDetail> Details { get; set; }

        public int NumOrdersCancelled
        {
            get
            {
                return Details.Where(d => string.IsNullOrWhiteSpace(d.Error)).Count();
            }
        }

        public int NumOrdersFound
        {
            get
            {
                return Details.Count();
            }
        }

        public int NumErrors
        {
            get
            {
                return Details.Where(d => !string.IsNullOrWhiteSpace(d.Error)).Count();
            }
        }
    }

    public class CancelExpiredDcServicesOrdersDetail
    {
        public string OrderId { get; set; }
        public DateTime? OrderDate { get; set; }
        public string Error { get; set; }
    }

}
